# Task Manager API

## Como Executar

### Pré-requisitos
- .NET 8 SDK
- Docker (opcional)

### Execução Local
1. Navegue até a pasta raiz do projeto.
2. Execute o comando:
   ```bash
   dotnet run --project src/TaskManager.Api/TaskManager.Api.csproj
   ```
3. Acesse o Swagger em: `https://localhost:7201/swagger`

### Execução via Docker
1. Execute o comando:
   ```bash
   docker-compose up --build
   ```
2. A API estará disponível em `http://localhost:5123` e o Swagger em `http://localhost:5123/swagger`.

### Como Executar os Testes
Para executar os testes unitários do projeto, utilize o comando abaixo na pasta raiz:
```bash
dotnet test
```
Este comando irá restaurar as dependências, compilar o projeto de testes e executar todos os cenários validados.
