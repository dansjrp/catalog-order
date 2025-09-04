# Catalog Order Management System

A full-stack e-commerce catalog and order management system built with .NET 10.0 and Angular 20, featuring clean architecture principles, comprehensive logging, and containerized deployment.

## 🚀 Minimum Requirements

### System Requirements
- **Docker Desktop**: Latest version with Docker Compose support
- **Git**: For version control
- **Ports**: 5291 (Backend API), 4200 (Frontend), 5432 (PostgreSQL)

### Development Requirements (Optional)
- **.NET 10.0 Preview SDK**: For local backend development
- **Node.js 20+**: For local frontend development
- **PostgreSQL**: For local database development

## 🏃‍♂️ Quick Start

### Running with Docker (Recommended)

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd catalog-order
   ```

2. **Start all services**
   ```bash
   docker-compose up --build
   ```

3. **Access the applications**
   - Frontend: http://localhost:4200
   - Backend API: http://localhost:5291/api
   - Database: localhost:5432

4. **Stop all services**
   ```bash
   docker-compose down
   ```

### Development Setup

#### Backend Development
```bash
cd backend
dotnet restore
dotnet run --project src/CatalogOrder.Api
```

#### Frontend Development
```bash
cd frontend
npm install
npm start
```

#### Database Migrations
```bash
cd backend
dotnet ef migrations add MigrationName --project src/CatalogOrder.Infrastructure --startup-project src/CatalogOrder.Api
dotnet ef database update --project src/CatalogOrder.Infrastructure --startup-project src/CatalogOrder.Api
```

## 🛠️ Technologies Used

### Backend (.NET 10.0)
- **ASP.NET Core 10.0**: Modern web API framework with performance optimizations
- **Entity Framework Core**: Code-first ORM with PostgreSQL provider
- **Serilog**: Structured logging with emoji indicators for enhanced readability
- **Npgsql**: High-performance PostgreSQL driver for .NET

**Why these choices?**
- .NET 10.0 provides cutting-edge performance and modern language features
- EF Core offers robust database abstraction with migration support
- Serilog enables production-ready logging with structured data
- PostgreSQL provides enterprise-grade reliability and performance

### Frontend (Angular 20)
- **Angular 20**: Latest version with standalone components and signals
- **TypeScript**: Type-safe development with enhanced developer experience
- **ngx-bootstrap**: Bootstrap components for Angular
- **RxJS**: Reactive programming for HTTP client operations

**Why these choices?**
- Angular 20 offers the latest performance improvements and developer tools
- TypeScript ensures code quality and maintainability
- Standalone components reduce bundle size and improve modularity
- RxJS provides powerful reactive programming patterns

### Database & Infrastructure
- **PostgreSQL 16.2**: Advanced open-source relational database
- **Docker & Docker Compose**: Containerization for consistent environments
- **Nginx**: High-performance web server for frontend serving

**Why these choices?**
- PostgreSQL offers advanced features like JSON support and full-text search
- Docker ensures environment consistency across development and production
- Nginx provides efficient static file serving and load balancing capabilities

### Development & Quality
- **xUnit**: Modern testing framework for .NET
- **Health Checks**: Built-in application health monitoring
- **CORS**: Configured for secure cross-origin requests

## 🧪 Testing Strategy

### Unit Tests
Located in `backend/tests/CatalogOrder.Tests/`

```bash
# Run unit tests
cd backend
dotnet test
```

### Integration Tests with Containers
The application includes comprehensive integration testing using Docker containers:

1. **Database Integration Tests**
   - Tests use containerized PostgreSQL instances
   - Ensures database schema and migrations work correctly
   - Validates seeding functionality with 20 products and 10 customers

2. **API Integration Tests**
   - Full API endpoint testing with real database connections
   - Container-based testing ensures environment consistency
   - Health check validation ensures proper service dependencies

3. **End-to-End Testing**
   - Full application stack testing using Docker Compose
   - Validates frontend-backend-database integration
   - Tests data flow from seeding through API to frontend consumption

```bash
# Run integration tests with containers
docker-compose -f docker-compose.test.yml up --build --abort-on-container-exit
```

### Test Data Seeding
The application automatically seeds the database with:
- **20 Products**: Comprehensive product catalog with varied categories
- **10 Customers**: Sample customer data for testing order functionality
- **Realistic Data**: Products include electronics, books, clothing, and home goods

## 🏗️ Architectural Patterns

### Backend Architecture (Clean Architecture)

The backend follows **Clean Architecture** principles with clear separation of concerns:

```
src/
├── CatalogOrder.Api/           # Presentation Layer
│   ├── Controllers/            # API controllers
│   ├── Middleware/            # Custom middleware (logging, error handling)
│   └── Program.cs             # Application entry point
├── CatalogOrder.Application/   # Application Layer
│   ├── Products/              # Product business logic
│   ├── Customers/             # Customer business logic
│   ├── Orders/                # Order business logic
│   └── Common/                # Shared application logic
├── CatalogOrder.Domain/        # Domain Layer
│   ├── Entities/              # Domain entities
│   ├── Repositories/          # Repository interfaces
│   └── Common/                # Domain shared logic
└── CatalogOrder.Infrastructure/ # Infrastructure Layer
    ├── Data/                  # Database context and seeding
    ├── Repositories/          # Repository implementations
    └── Migrations/            # Database migrations
```

#### SOLID Principles Implementation

1. **Single Responsibility Principle (SRP)**
   - Each class has a single, well-defined responsibility
   - Controllers handle HTTP concerns only
   - Services contain business logic
   - Repositories handle data access

2. **Open/Closed Principle (OCP)**
   - Interfaces allow extension without modification
   - New features can be added through new implementations
   - Plugin architecture for different data sources

3. **Liskov Substitution Principle (LSP)**
   - Repository interfaces can be substituted with different implementations
   - Service interfaces allow for different business logic implementations

4. **Interface Segregation Principle (ISP)**
   - Small, focused interfaces (IProductRepository, ICustomerRepository)
   - Clients depend only on interfaces they use

5. **Dependency Inversion Principle (DIP)**
   - High-level modules depend on abstractions
   - Dependency injection container manages all dependencies
   - Infrastructure depends on domain interfaces

#### Key Patterns

- **Repository Pattern**: Abstracts data access logic
- **Dependency Injection**: Manages object lifetime and dependencies
- **CQRS-like Structure**: Separate models for commands and queries
- **Middleware Pattern**: Cross-cutting concerns like logging and error handling

### Frontend Architecture (Angular Best Practices)

```
src/
├── app/
│   ├── components/            # Feature components
│   │   ├── products/          # Product management
│   │   ├── customers/         # Customer management
│   │   └── orders/            # Order management
│   ├── services/              # HTTP services and business logic
│   ├── models/                # TypeScript interfaces/models
│   └── shared/                # Shared components and utilities
```

#### Frontend Patterns

1. **Component-Based Architecture**
   - Standalone components for better tree-shaking
   - Reusable, testable components
   - Clear component hierarchy

2. **Service Layer Pattern**
   - HTTP services handle API communication
   - Business logic separated from presentation
   - Observable-based reactive programming

3. **Reactive Programming**
   - RxJS for handling asynchronous operations
   - Reactive forms for user input
   - Event-driven architecture

## 📊 Logging & Monitoring

The application features comprehensive logging with Serilog:

- **🚀 Startup Events**: Application initialization
- **🔄 Processing**: Ongoing operations  
- **✅ Success**: Completed operations
- **📦 Data Operations**: Database and seeding operations
- **🌱 Seeding**: Database initialization
- **🔍 Queries**: Database query operations

Logs are structured JSON format suitable for log aggregation systems like ELK stack.

## 🐳 Docker Configuration

### Multi-Stage Builds
Both frontend and backend use optimized multi-stage Docker builds:
- Development dependencies separated from production
- Minimal production images
- Layer caching for faster builds

### Health Checks
- PostgreSQL health checks ensure database readiness
- Backend depends on healthy database before starting
- Restart policies for resilient operation

### Volume Management
- Persistent PostgreSQL data storage
- Development volume mounting for hot reloading

## 🔒 Security Features

- **CORS Configuration**: Secure cross-origin resource sharing
- **Environment Variables**: Sensitive configuration externalized
- **Database Connection Security**: Parameterized queries prevent SQL injection
- **Input Validation**: Model validation on API endpoints

## 📈 Performance Optimizations

- **Connection Pooling**: Efficient database connection management
- **Async/Await**: Non-blocking operations throughout
- **Pagination**: Efficient data loading with PagedResult pattern
- **Docker Layer Caching**: Faster build times
- **Angular OnPush**: Optimized change detection strategy

## 🚀 Deployment

The application is production-ready with:
- Containerized deployment
- Environment-specific configuration
- Health monitoring endpoints
- Structured logging for observability
- Database migration automation

---

**Happy Coding! 🎉**

For questions or contributions, please refer to the project documentation or create an issue in the repository.
