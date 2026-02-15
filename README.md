# Order Background Service

Um serviço de processamento de pedidos em background desenvolvido com .NET 10, demonstrando o uso de Background Services para processamento assíncrono de tarefas.

## 📋 Sobre o Projeto

Este projeto implementa um sistema de gerenciamento de pedidos com processamento em background, utilizando uma arquitetura limpa (Clean Architecture) dividida em camadas bem definidas. O serviço processa pedidos de forma assíncrona através de uma fila em memória.

## 🏗️ Arquitetura

O projeto está organizado em quatro camadas principais:

- **OrderBackgroundService.Api**: Camada de apresentação (Web API)
- **OrderBackgroundService.Application**: Camada de aplicação (serviços e interfaces)
- **OrderBackgroundService.Domain**: Camada de domínio (entidades e enumeradores)
- **OrderBackgroundService.Infrastructure**: Camada de infraestrutura (implementações concretas)

## 🚀 Tecnologias

- .NET 10
- ASP.NET Core Web API
- Background Services (IHostedService)
- Swagger/OpenAPI
- Dependency Injection

## ⚙️ Funcionalidades

- ✅ Criação de pedidos via API REST
- ✅ Processamento assíncrono em background
- ✅ Fila em memória para gerenciamento de pedidos
- ✅ Armazenamento em memória dos pedidos processados
- ✅ Consulta de pedidos por ID ou listagem completa
- ✅ Gestão de status dos pedidos (Pending, Paid, Failed)

## 📦 Estrutura de Pastas

```
OrderBackgroundService/
├── OrderBackgroundService.Api/
│   ├── Controllers/
│   │   └── OrdersController.cs
│   └── Program.cs
├── OrderBackgroundService.Application/
│   ├── Interfaces/
│   │   ├── IOrderQueue.cs
│   │   └── IOrderStore.cs
│   └── Services/
│       └── OrderProcessorService.cs
├── OrderBackgroundService.Domain/
│   ├── Entities/
│   │   └── Order.cs
│   └── Enumerators/
│       └── OrderStatus.cs
└── OrderBackgroundService.Infrastructure/
    └── Messaging/
        ├── InMemoryOrderQueue.cs
        └── InMemoryOrderStore.cs
```

## 🔧 Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- IDE compatível (Visual Studio 2025, Visual Studio Code, Rider, etc.)

## 🏃 Como Executar

1. Clone o repositório:
```bash
git clone <url-do-repositorio>
```

2. Navegue até a pasta do projeto API:
```bash
cd OrderBackgroundService.Api
```

3. Execute o projeto:
```bash
dotnet run
```

4. Acesse a documentação Swagger:
```
https://localhost:<porta>/swagger
```

## 📡 Endpoints da API

### Criar Pedido
```http
POST /api/orders
Content-Type: application/json

{
  "totalAmount": 100.50
}
```

**Resposta:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "statusName": "Pending"
}
```

### Listar Todos os Pedidos
```http
GET /api/orders
```

### Buscar Pedido por ID
```http
GET /api/orders/{id}
```

## 🔄 Fluxo de Processamento

1. Um pedido é criado através do endpoint POST `/api/orders`
2. O pedido é enfileirado na `InMemoryOrderQueue`
3. O `OrderProcessorService` (Background Service) processa os pedidos da fila
4. Após o processamento, o pedido é armazenado no `InMemoryOrderStore`
5. O status do pedido é atualizado (Paid ou Failed)

## 📝 Status dos Pedidos

- **Pending**: Pedido criado e aguardando processamento
- **Paid**: Pedido processado com sucesso
- **Failed**: Falha no processamento do pedido

## 🧪 Desenvolvimento

Para compilar o projeto:
```bash
dotnet build
```

Para executar em modo de desenvolvimento:
```bash
dotnet run --project OrderBackgroundService.Api
```
