using Microsoft.EntityFrameworkCore.Storage;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data.Context;
using TaskManager.Infrastructure.Data.Repositories;

namespace TaskManager.Infrastructure.Data.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly TaskContext _context;
    private IDbContextTransaction? _transaction;
    private ITaskRepository? _tasks;

    public UnitOfWork(TaskContext context)
    {
        _context = context;
    }

    public ITaskRepository Tasks => _tasks ??= new TaskRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        try
        {
            await _transaction!.CommitAsync();
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _context.Dispose();
        _transaction?.Dispose();
    }
}
