# Task Management System with Service Bus Integration

A comprehensive .NET 9 Web API application that implements a Task Management System with RabbitMQ message broker integration, following Clean Architecture principles and SOLID design patterns.

## 🚀 Features

- **Task Management**: Create, update status, and list tasks
- **Status Validation**: Enforces logical status transitions (NotStarted → InProgress → Completed)
- **Message Broker Integration**: RabbitMQ for task completion notifications
- **Database Persistence**: SQLite with Entity Framework Core
- **Docker Support**: Full containerization with docker-compose
- **Clean Architecture**: Domain, Application, Infrastructure, and API layers
- **SOLID Principles**: Dependency injection, CQRS with MediatR
- **Resilience**: Polly policies for retry mechanisms
- **Logging**: Structured logging with Serilog
- **API Documentation**: Swagger/OpenAPI integration

## 🏗️ Architecture

The solution follows Clean Architecture principles with the following layers:

```
src/
├── TaskService.Domain/          # Core business entities and rules
├── TaskService.Application/     # Use cases and business logic (CQRS)
├── TaskService.Infrastructure/  # Data access, messaging, external services
└── TaskService.Api/            # Web API controllers and configuration
```

### Key Components

- **Domain Layer**: `TaskItem` entity with business rules for status transitions
- **Application Layer**: Commands, Queries, and Handlers using MediatR
- **Infrastructure Layer**: EF Core repositories, RabbitMQ messaging, resilience policies
- **API Layer**: RESTful controllers with proper HTTP status codes

## 🛠️ Technology Stack

- **.NET 9** - Latest version
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 9** - ORM for data access
- **SQLite** - Lightweight database for local development
- **RabbitMQ** - Message broker for async communication
- **MediatR** - CQRS and mediator pattern implementation
- **AutoMapper** - Object-to-object mapping
- **FluentValidation** - Input validation
- **Serilog** - Structured logging
- **Polly** - Resilience and transient-fault-handling
- **Docker** - Containerization
- **Swagger/OpenAPI** - API documentation

## 📋 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/)

## 🚀 Quick Start

### Option 1: Docker Compose (Recommended)

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd task-mgmt-servicebus
   ```

2. **Start all services**
   ```bash
   docker-compose up -d
   ```

   This will start:
   - SQLite database (local file)
   - RabbitMQ (ports 5672, 15672)
   - Task Management API (port 5000)

3. **Access the application**
   - API: http://localhost:5000
   - Swagger UI: http://localhost:5000/swagger
   - RabbitMQ Management: http://localhost:15672 (guest/guest)

### Option 2: Local Development

1. **Start dependencies (optional)**
   ```bash
   # Start RabbitMQ using Docker (SQLite doesn't need external service)
   docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
   ```

2. **Build and run the application**
   ```bash
   cd src
   dotnet build
   dotnet run --project TaskService.Api
   ```

## 📚 API Endpoints

### Tasks

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/v1/tasks` | Create a new task |
| `GET` | `/api/v1/tasks` | Get all tasks |
| `GET` | `/api/v1/tasks/{id}` | Get task by ID |
| `PUT` | `/api/v1/tasks/{id}/status` | Update task status |

### Example Requests

**Create Task**
```bash
curl -X POST "http://localhost:5000/api/v1/tasks" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Implement user authentication",
    "description": "Add JWT-based authentication to the API"
  }'
```

**Update Task Status**
```bash
curl -X PUT "http://localhost:5000/api/v1/tasks/1/status" \
  -H "Content-Type: application/json" \
  -d '{
    "status": 1
  }'
```

**Get All Tasks**
```bash
curl -X GET "http://localhost:5000/api/v1/tasks"
```

## 🔄 Message Flow

When a task is marked as completed:

1. **Status Update**: Task status changes to `Completed`
2. **Message Publishing**: `TaskCompletedMessage` is published to RabbitMQ
3. **Message Consumption**: Background service consumes the message
4. **Logging**: Completion event is logged with task details

### Message Structure
```json
{
  "taskId": 1,
  "taskName": "Implement user authentication",
  "completedAt": "2024-01-15T10:30:00Z"
}
```

## 🗄️ Database Schema

### TaskItem Table
```sql
CREATE TABLE "Tasks" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL,
    "Status" INTEGER NOT NULL,
    "CreatedAtUtc" TEXT NOT NULL,
    "CompletedAtUtc" TEXT NULL
);
```

### Task Status Enum
- `0` - NotStarted
- `1` - InProgress  
- `2` - Completed

## 🧪 Testing

Run the test suite:
```bash
cd src
dotnet test
```

## 🐳 Docker Configuration

### Services
- **task-api**: .NET 9 Web API application
- **sqlite**: SQLite database (local file)
- **rabbitmq**: RabbitMQ with management interface

### Environment Variables
- Database connection strings
- RabbitMQ configuration
- Logging levels

## 📊 Monitoring and Logging

- **Structured Logging**: JSON format with correlation IDs
- **Health Checks**: Built-in ASP.NET Core health checks
- **Metrics**: OpenTelemetry integration (configurable)
- **Correlation Tracking**: Request correlation across services

## 🔧 Configuration

### Messaging Configuration

The application supports two messaging modes:

1. **In-Memory Messaging** (Default for local development):
   - Set `"UseRabbitMQ": false` in appsettings.json
   - Messages are processed in-memory for testing
   - No external dependencies required

2. **RabbitMQ Messaging** (Production):
   - Set `"UseRabbitMQ": true` in appsettings.json
   - Requires RabbitMQ service running
   - Full message broker functionality

### appsettings.json
```json
{
  "UseRabbitMQ": false,
  "ConnectionStrings": {
    "Sql": "Data Source=TaskManagement.db"
  },
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": "5672",
    "UserName": "guest",
    "Password": "guest",
    "ExchangeName": "task-management",
    "QueueName": "task-completed-queue"
  }
}
```

## 🏆 Design Patterns and Best Practices

### SOLID Principles
- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Open for extension, closed for modification
- **Liskov Substitution**: Derived classes are substitutable for base classes
- **Interface Segregation**: Clients depend only on interfaces they use
- **Dependency Inversion**: Depend on abstractions, not concretions

### Design Patterns
- **Repository Pattern**: Data access abstraction
- **CQRS**: Command Query Responsibility Segregation
- **Mediator Pattern**: Decoupled request/response handling
- **Factory Pattern**: Object creation abstraction
- **Observer Pattern**: Event-driven messaging

### Error Handling
- Global exception handling
- Validation with FluentValidation
- Proper HTTP status codes
- Structured error responses

## 🚧 Trade-offs and Limitations

### Current Limitations
1. **In-Memory Idempotency**: Message deduplication uses in-memory storage
2. **Single Database**: No read/write separation
3. **Basic Retry Logic**: Simple exponential backoff
4. **No Authentication**: API is currently open (can be added)

### Trade-offs Made
1. **SQLite vs SQL Server**: Chose SQLite for easier local development without external dependencies
2. **RabbitMQ vs Azure Service Bus**: Chose RabbitMQ for easier local development
3. **EF Core vs Dapper**: Chose EF Core for rapid development and migrations
4. **MediatR vs Direct Injection**: Chose MediatR for CQRS pattern implementation
5. **Docker Compose vs Kubernetes**: Chose Docker Compose for simplicity

### Future Improvements
1. **Distributed Caching**: Redis for idempotency and performance
2. **Event Sourcing**: Complete audit trail of task changes
3. **Authentication/Authorization**: JWT-based security
4. **Metrics and Monitoring**: Prometheus/Grafana integration
5. **Database Migrations**: Proper EF Core migrations
6. **Integration Tests**: End-to-end testing with TestContainers

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Troubleshooting

### Common Issues

**Database Connection Issues**
```bash
# Check if SQLite database file exists
ls -la TaskManagement.db

# Check connection string in appsettings.json
# SQLite uses local file: "Data Source=TaskManagement.db"
```

**RabbitMQ Connection Issues**
```bash
# Check if RabbitMQ is running
docker ps | grep rabbitmq

# Access RabbitMQ management UI
# http://localhost:15672 (guest/guest)
```

**Build Issues**
```bash
# Clean and rebuild
dotnet clean
dotnet build

# Restore packages
dotnet restore
```

### Logs
Check application logs for detailed error information:
```bash
docker-compose logs task-api
```
