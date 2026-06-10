# Order Management API

API REST para gerenciamento de pedidos de um e-commerce simples, desenvolvida com **.NET 10**, seguindo boas práticas de arquitetura, engenharia de software e qualidade de código.

A solução aplica:

- Clean Architecture
- CQRS
- MediatR
- Entity Framework Core
- SQLite
- JWT Authentication
- FluentValidation
- Serilog
- Docker
- xUnit
- SOLID
- Clean Code
- Domain Driven Design

---

## Sumário

- [Visão geral](#visão-geral)
- [Stack utilizada](#stack-utilizada)
- [Arquitetura](#arquitetura)
- [Estrutura da solução](#estrutura-da-solução)
- [Decisões arquiteturais](#decisões-arquiteturais)
- [Regras de negócio](#regras-de-negócio)
- [Autenticação](#autenticação)
- [Swagger](#swagger)
- [Endpoints](#endpoints)
- [Exemplos de uso](#exemplos-de-uso)
- [Validações](#validações)
- [Tratamento de erros](#tratamento-de-erros)
- [Banco de dados e migrations](#banco-de-dados-e-migrations)
- [Logging](#logging)
- [Testes](#testes)
- [Segurança de dependências](#segurança-de-dependências)
- [Execução local](#execução-local)
- [Execução via Docker](#execução-via-docker)
- [Troubleshooting](#troubleshooting)
- [Checklist final](#checklist-final)

---

## Visão geral

Este projeto implementa uma API REST para gerenciamento de pedidos.

Funcionalidades principais:

- Login com usuário fixo em memória.
- Geração de token JWT.
- Criação de pedidos.
- Listagem paginada de pedidos.
- Consulta de pedido por ID.
- Cancelamento de pedidos.
- Validação com FluentValidation.
- Persistência com EF Core e SQLite.
- Logging com Serilog.
- Testes unitários.
- Execução local e via Docker.

---

## Stack utilizada

- .NET 10
- ASP.NET Core Web API
- Controllers
- Clean Architecture
- CQRS
- MediatR
- Entity Framework Core
- SQLite
- JWT Bearer Authentication
- FluentValidation
- Serilog
- Swagger / Swashbuckle
- xUnit
- FluentAssertions
- Moq
- Docker
- Docker Compose

---

## Arquitetura

A solução segue os princípios de **Clean Architecture**, separando responsabilidades em camadas bem definidas.

```text
src/
├── OrderManagement.Api
├── OrderManagement.Application
├── OrderManagement.Domain
└── OrderManagement.Infrastructure

tests/
└── OrderManagement.UnitTests
```

A direção das dependências segue o princípio:

```text
Api -> Application -> Domain
Infrastructure -> Application / Domain
```

A camada `Domain` não depende de nenhuma outra camada.

---

## Estrutura da solução

```text
OrderManagement/
├── OrderManagement.sln
├── README.md
├── Dockerfile
├── docker-compose.yml
├── .dockerignore
├── .gitignore
│
├── src/
│   ├── OrderManagement.Api/
│   │   ├── Controllers/
│   │   ├── Contracts/
│   │   ├── Extensions/
│   │   ├── Middlewares/
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── Program.cs
│   │   └── OrderManagement.Api.csproj
│   │
│   ├── OrderManagement.Application/
│   │   ├── Abstractions/
│   │   ├── Behaviors/
│   │   ├── Common/
│   │   ├── Orders/
│   │   ├── DependencyInjection.cs
│   │   └── OrderManagement.Application.csproj
│   │
│   ├── OrderManagement.Domain/
│   │   ├── Common/
│   │   ├── Orders/
│   │   └── OrderManagement.Domain.csproj
│   │
│   └── OrderManagement.Infrastructure/
│       ├── Authentication/
│       ├── Persistence/
│       ├── Time/
│       ├── DependencyInjection.cs
│       └── OrderManagement.Infrastructure.csproj
│
└── tests/
    └── OrderManagement.UnitTests/
        ├── Application/
        ├── Domain/
        ├── GlobalUsings.cs
        └── OrderManagement.UnitTests.csproj
```

---

## Camadas

### Domain

Contém o núcleo da aplicação e as regras de negócio.

Responsabilidades:

- Entidades.
- Enums.
- Exceções de domínio.
- Guard clauses.
- Invariantes de negócio.
- Cálculo do valor total do pedido.
- Regra de cancelamento.

Principais classes:

```text
Order
OrderItem
OrderStatus
DomainException
Guard
```

---

### Application

Contém os casos de uso da aplicação.

Responsabilidades:

- Commands.
- Queries.
- Handlers.
- Validators.
- DTOs.
- Interfaces.
- Behaviors do MediatR.
- Mapeamentos de domínio para response.

Principais recursos:

```text
CreateOrderCommand
CancelOrderCommand
GetOrdersQuery
GetOrderByIdQuery
ValidationBehavior
LoggingBehavior
```

---

### Infrastructure

Contém detalhes técnicos e implementações externas.

Responsabilidades:

- EF Core.
- SQLite.
- DbContext.
- Mappings.
- Repository.
- Unit of Work.
- JWT Service.
- DateTime Provider.
- Migrations.

---

### Api

Contém a camada de entrada HTTP.

Responsabilidades:

- Controllers.
- Swagger.
- JWT Authentication.
- Authorization Policies.
- Middleware global de exceções.
- Configuração do Serilog.
- Aplicação automática de migrations.

---

## Decisões arquiteturais

### Clean Architecture

A Clean Architecture foi utilizada para proteger o domínio contra detalhes externos como HTTP, banco de dados, autenticação, Swagger e frameworks.

Benefícios:

- Baixo acoplamento.
- Alta testabilidade.
- Separação clara de responsabilidades.
- Facilidade de manutenção.
- Evolução mais segura do sistema.

---

### CQRS com MediatR

A aplicação separa operações de escrita e leitura através de Commands e Queries.

Commands:

```text
CreateOrderCommand
CancelOrderCommand
```

Queries:

```text
GetOrdersQuery
GetOrderByIdQuery
```

Essa abordagem facilita a aplicação de comportamentos transversais, como validação e logging, usando pipeline behaviors do MediatR.

---

### Controllers

A API utiliza Controllers em vez de Minimal APIs.

Motivos:

- Melhor organização por recurso.
- Facilidade de leitura para avaliação técnica.
- Integração clara com Swagger.
- Uso explícito de atributos como `[Authorize]`.
- Controllers finos, sem lógica de negócio.

---

### Repository específico

A solução utiliza `IOrderRepository` em vez de um repositório genérico.

Motivos:

- Evita abstrações genéricas desnecessárias.
- Mantém a intenção do domínio explícita.
- Permite métodos específicos para pedidos.
- Reduz complexidade acidental.

---

### Domínio rico

As regras de negócio ficam dentro das entidades de domínio.

Exemplos:

```csharp
order.Cancel();
order.TotalAmount;
```

O handler apenas orquestra o caso de uso. Ele não decide se um pedido pode ou não ser cancelado e também não calcula o total do pedido.

---

## Regras de negócio

### Pedido

Um pedido possui:

```text
Id
CustomerId
Status
CreatedAt
Items
```

Status possíveis:

```text
Pending
Cancelled
```

### Item do pedido

Um item possui:

```text
Id
OrderId
ProductName
Quantity
UnitPrice
```

### Regras

- Um pedido deve possuir pelo menos um item.
- `Quantity` deve ser maior que zero.
- `UnitPrice` deve ser maior que zero.
- Apenas pedidos com status `Pending` podem ser cancelados.
- `TotalAmount` deve ser calculado dentro do domínio.

Cálculo:

```text
TotalAmount = Σ (Quantity × UnitPrice)
```

---

## Autenticação

Observação: as chaves e credenciais presentes no projeto são exclusivamente para teste de ambiente local/de desenvolvimento e não devem ser utilizadas em produção.

A autenticação é feita com JWT Bearer Token.

Endpoint:

```http
POST /auth/login
```

Usuário fixo:

```json
{
  "email": "dev@ortiz.com",
  "password": "Senha@123"
}
```

Resposta esperada:

```json
{
  "accessToken": "jwt-token",
  "tokenType": "Bearer",
  "expiresInMinutes": 60
}
```

Todos os endpoints de pedidos exigem autenticação.

---

## Swagger

O Swagger está disponível em ambiente de desenvolvimento.

URL local:

```text
http://localhost:8080/swagger
```

### Como autenticar no Swagger

Após executar o login, copie o valor de `accessToken`.

No botão `Authorize` do Swagger, informe o token no seguinte formato:

```text
Bearer {seu_token}
```

Exemplo:

```text
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6...
```

---

## Ajuste de compatibilidade do Swagger

Durante a validação com .NET 10, foi necessário ajustar a serialização do Swagger para o formato Swagger 2.0 devido a incompatibilidades entre versões recentes de Swashbuckle e Microsoft.OpenApi.

No `Program.cs`, o Swagger foi configurado assim:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(options =>
    {
        options.SerializeAsV2 = true;
    });

    app.UseSwaggerUI();
}
```

Como o Swagger foi serializado em V2, o JWT foi configurado no Swagger como `apiKey` no header `Authorization`.

Configuração utilizada em `SwaggerExtensions.cs`:

```csharp
options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
{
    Description = "Informe o token JWT no formato: Bearer {seu token}",
    Name = "Authorization",
    In = ParameterLocation.Header,
    Type = SecuritySchemeType.ApiKey,
    Scheme = "Bearer"
});
```

Por isso, no Swagger, o token deve ser informado manualmente com o prefixo `Bearer`.

---

## Endpoints

| Método | Rota | Autenticação | Descrição |
|---|---|---|---|
| POST | `/auth/login` | Não | Retorna um JWT válido |
| POST | `/api/orders` | Sim | Cria um novo pedido |
| GET | `/api/orders?page=1&pageSize=10` | Sim | Lista pedidos com paginação |
| GET | `/api/orders/{id}` | Sim | Retorna um pedido por ID |
| PATCH | `/api/orders/{id}/cancel` | Sim | Cancela um pedido |

---

## Exemplos de uso

### Login

```http
POST /auth/login
Content-Type: application/json
```

Body:

```json
{
  "email": "dev@ortiz.com",
  "password": "Senha@123"
}
```

Resposta:

```json
{
  "accessToken": "jwt-token",
  "tokenType": "Bearer",
  "expiresInMinutes": 60
}
```

---

### Criar pedido

```http
POST /api/orders
Authorization: Bearer {token}
Content-Type: application/json
```

Body:

```json
{
  "customerId": "2f59740e-b8f5-4b5a-9f60-064c31a8dc61",
  "items": [
    {
      "productName": "Notebook Dell",
      "quantity": 1,
      "unitPrice": 4500.00
    },
    {
      "productName": "Mouse Logitech",
      "quantity": 2,
      "unitPrice": 120.00
    }
  ]
}
```

Resposta esperada:

```json
{
  "id": "08fdcab0-b489-4d19-86b9-9e37beaa1dd9",
  "customerId": "2f59740e-b8f5-4b5a-9f60-064c31a8dc61",
  "status": "Pending",
  "createdAt": "2026-06-06T18:03:06.5654236Z",
  "totalAmount": 4740,
  "items": [
    {
      "id": "20fde4f0-17bd-4c5b-8655-ecfa3f484baa",
      "productName": "Notebook Dell",
      "quantity": 1,
      "unitPrice": 4500,
      "total": 4500
    },
    {
      "id": "2d32dfeb-4ff4-493a-b93c-bdb4058ffabd",
      "productName": "Mouse Logitech",
      "quantity": 2,
      "unitPrice": 120,
      "total": 240
    }
  ]
}
```

O campo `id` externo representa o ID do pedido. Os IDs dentro de `items` representam os IDs dos itens do pedido.

---

### Listar pedidos

```http
GET /api/orders?page=1&pageSize=10
Authorization: Bearer {token}
```

---

### Buscar pedido por ID

```http
GET /api/orders/{id}
Authorization: Bearer {token}
```

Exemplo:

```http
GET /api/orders/08fdcab0-b489-4d19-86b9-9e37beaa1dd9
```

---

### Cancelar pedido

```http
PATCH /api/orders/{id}/cancel
Authorization: Bearer {token}
```

Exemplo:

```http
PATCH /api/orders/08fdcab0-b489-4d19-86b9-9e37beaa1dd9/cancel
```

---

## Regra de domínio: cancelamento duplicado

Apenas pedidos com status `Pending` podem ser cancelados.

Ao tentar cancelar um pedido já cancelado, a API retorna:

```json
{
  "message": "Only pending orders can be cancelled",
  "errors": []
}
```

Essa regra fica protegida dentro da entidade de domínio `Order`.

---

## Validações

As validações são implementadas com FluentValidation e executadas através de um pipeline behavior do MediatR.

### Pedido sem itens

Request inválida:

```json
{
  "customerId": "2f59740e-b8f5-4b5a-9f60-064c31a8dc61",
  "items": []
}
```

Resposta esperada:

```json
{
  "message": "Validation failed",
  "errors": {
    "Items": [
      "Order must have at least one item"
    ]
  }
}
```

---

### Quantity inválido

Request inválida:

```json
{
  "customerId": "2f59740e-b8f5-4b5a-9f60-064c31a8dc61",
  "items": [
    {
      "productName": "Produto inválido",
      "quantity": 0,
      "unitPrice": 10
    }
  ]
}
```

Resultado esperado: erro de validação para `Quantity`.

---

### UnitPrice inválido

Request inválida:

```json
{
  "customerId": "2f59740e-b8f5-4b5a-9f60-064c31a8dc61",
  "items": [
    {
      "productName": "Produto inválido",
      "quantity": 1,
      "unitPrice": 0
    }
  ]
}
```

Resultado esperado: erro de validação para `UnitPrice`.

---

## Tratamento de erros

A API possui middleware global de exceções.

Formato padrão:

```json
{
  "message": "Order not found",
  "errors": []
}
```

Erros tratados:

- Erros de validação.
- Erros de domínio.
- Recurso não encontrado.
- Erros inesperados.

---

## Banco de dados e migrations

A aplicação utiliza SQLite com Entity Framework Core.

Tabelas principais:

```text
Orders
OrderItems
__EFMigrationsHistory
```

A aplicação executa migrations automaticamente na inicialização.

### Criar migration

PowerShell:

```powershell
dotnet ef migrations add InitialCreate `
  --project .\src\OrderManagement.Infrastructure `
  --startup-project .\src\OrderManagement.Api `
  --output-dir Persistence\Migrations
```

Bash:

```bash
dotnet ef migrations add InitialCreate \
  --project ./src/OrderManagement.Infrastructure \
  --startup-project ./src/OrderManagement.Api \
  --output-dir Persistence/Migrations
```

### Aplicar migration

PowerShell:

```powershell
dotnet ef database update `
  --project .\src\OrderManagement.Infrastructure `
  --startup-project .\src\OrderManagement.Api
```

Bash:

```bash
dotnet ef database update \
  --project ./src/OrderManagement.Infrastructure \
  --startup-project ./src/OrderManagement.Api
```

---

## Logging

A aplicação utiliza Serilog.

Foram configurados logs para:

- Requests.
- Responses.
- Exceções.
- Tempo de execução dos commands e queries.

O logging de commands e queries é feito via `LoggingBehavior` no pipeline do MediatR.

---

## Testes

A solução possui testes unitários para:

- Regras de domínio.
- `CreateOrderCommandHandler`.
- `CancelOrderCommandHandler`.
- Validators.

Executar testes:

```bash
dotnet test
```

---

## Segurança de dependências

Foi executada validação de vulnerabilidades com:

```bash
dotnet list package --vulnerable --include-transitive
```

Durante a validação, foi identificada uma vulnerabilidade transitiva no pacote:

```text
System.Security.Cryptography.Xml 9.0.0
```

A correção foi feita adicionando referência explícita para uma versão segura no projeto `OrderManagement.Infrastructure`.

PowerShell:

```powershell
dotnet add .\src\OrderManagement.Infrastructure\OrderManagement.Infrastructure.csproj package System.Security.Cryptography.Xml --version 10.0.8
```

Bash:

```bash
dotnet add ./src/OrderManagement.Infrastructure/OrderManagement.Infrastructure.csproj package System.Security.Cryptography.Xml --version 10.0.8
```

Após a correção, recomenda-se validar novamente:

```bash
dotnet restore
dotnet build
dotnet test
dotnet list package --vulnerable --include-transitive
```

---

## Execução local

### Restaurar pacotes

```bash
dotnet restore
```

### Build

```bash
dotnet build
```

### Testes

```bash
dotnet test
```

### Executar API

PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ASPNETCORE_URLS="http://localhost:8080"

dotnet run --project .\src\OrderManagement.Api\OrderManagement.Api.csproj
```

Bash:

```bash
ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:8080 dotnet run --project ./src/OrderManagement.Api/OrderManagement.Api.csproj
```

Swagger:

```text
http://localhost:8080/swagger
```

---

## Execução via Docker

Na raiz do projeto:

```bash
docker compose up --build
```

Swagger via Docker:

```text
http://localhost:8080/swagger
```

Parar containers:

```bash
docker compose down
```

Parar containers e remover volume do banco:

```bash
docker compose down -v
```

---

## Comandos finais de validação

Antes de entregar o projeto, execute:

```bash
dotnet restore
dotnet build
dotnet test
dotnet list package --vulnerable --include-transitive
```

Depois valide a execução via Docker:

```bash
docker compose up --build
```

---

## Troubleshooting

### Swagger abre, mas o Authorize não envia Bearer corretamente

Como o Swagger está serializado como Swagger 2.0, informe o token manualmente no formato:

```text
Bearer {token}
```

Correto:

```text
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6...
```

Incorreto:

```text
eyJhbGciOiJIUzI1NiIsInR5cCI6...
```

---

### Erro: no such table: Orders

Esse erro indica que o banco SQLite foi criado sem as tabelas da aplicação.

Solução:

```powershell
Remove-Item .\src\OrderManagement.Api\orders.db -Force -ErrorAction SilentlyContinue
Remove-Item .\orders.db -Force -ErrorAction SilentlyContinue

dotnet ef migrations add InitialCreate `
  --project .\src\OrderManagement.Infrastructure `
  --startup-project .\src\OrderManagement.Api `
  --output-dir Persistence\Migrations

dotnet ef database update `
  --project .\src\OrderManagement.Infrastructure `
  --startup-project .\src\OrderManagement.Api
```

Depois execute a API novamente.

---

### Swagger mostra: Unable to render this definition

Foi aplicada a correção:

```csharp
app.UseSwagger(options =>
{
    options.SerializeAsV2 = true;
});
```

Após alterar essa configuração, execute:

```bash
dotnet build
```

E suba a API novamente.

---

### Terminal fica travado após dotnet run

Isso é esperado.

Quando a API está rodando, o terminal fica ocupado com o processo web.

Para executar outros comandos, abra outro terminal.

Para parar a API:

```text
Ctrl + C
```

---

### Porta 8080 em uso

Execute a API em outra porta:

```powershell
$env:ASPNETCORE_URLS="http://localhost:5000"

dotnet run --project .\src\OrderManagement.Api\OrderManagement.Api.csproj
```

Swagger:

```text
http://localhost:5000/swagger
```

---

## Checklist final

```text
[x] JWT funcionando
[x] Login funcionando
[x] Endpoints protegidos exigem autenticação
[x] Swagger funcionando
[x] Authorize com Bearer funcionando
[x] POST /api/orders funcionando
[x] GET /api/orders funcionando
[x] GET /api/orders/{id} funcionando
[x] PATCH /api/orders/{id}/cancel funcionando
[x] Cancelamento duplicado bloqueado pelo domínio
[x] TotalAmount calculado no domínio
[x] FluentValidation implementado
[x] Erros padronizados
[x] CQRS implementado
[x] MediatR implementado
[x] Pipeline de validação implementado
[x] Pipeline de logging implementado
[x] EF Core funcionando
[x] SQLite funcionando
[x] Migration real criada
[x] dotnet build passando
[x] dotnet test passando
[x] Pacotes vulneráveis tratados
[x] Docker validado
```

---

## Observações finais

Este projeto foi estruturado com foco em qualidade arquitetural, separação de responsabilidades, testabilidade e clareza para avaliação técnica.

As regras de negócio estão centralizadas no domínio.

Os casos de uso ficam na camada Application.

Os detalhes técnicos ficam na Infrastructure.

A API atua apenas como camada de entrada HTTP.

Essa separação permite manutenção mais simples, testes mais confiáveis e evolução futura com menor acoplamento.


## 👨‍💻 Autor

**Igor Ortiz dos Santos**  
🔗 [LinkedIn](https://www.linkedin.com/in/igor-ortiz-b87265200/)


## 🚀 Stack Principal

**Backend:** .NET • Clean Architecture • CQRS  
**Frontend:** React • TypeScript • Tailwind  
**Automação:** n8n • APIs • Integrações
