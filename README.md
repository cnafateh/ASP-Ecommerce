<div align="center">

# 🛒 E-Commerce API

### A Production-Grade RESTful API Built with .NET 9

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=.net)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Entity Framework](https://img.shields.io/badge/EF%20Core-9.0-512BD4?logo=.net)](https://docs.microsoft.com/en-us/ef/core/)
[![MediatR](https://img.shields.io/badge/MediatR-12.0-0052CC?logo=mediatr)](https://github.com/jbogard/MediatR)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](http://makeapullrequest.com)

</div>

---

## 📖 Table of Contents

- [✨ Features](#-features)
- [🏗 Architecture](#-architecture)
- [🛠 Tech Stack](#-tech-stack)
- [📦 Project Structure](#-project-structure)
- [🚀 Getting Started](#-getting-started)
- [📡 API Endpoints](#-api-endpoints)
- [🗄 Database Schema](#-database-schema)
- [🔒 Security](#-security)
- [📈 Performance](#-performance)
- [🧪 Testing](#-testing)
- [🚧 Roadmap](#-roadmap)
- [🤝 Contributing](#-contributing)
- [📄 License](#-license)

---

## ✨ Features

### ✅ Implemented

| Module | Features | Status |
|--------|----------|--------|
| **Users** | Register, Login, Profile Management | ✅ Complete |
| **Categories** | CRUD Operations, Hierarchical Support | ✅ Complete |
| **Products** | CRUD Operations, Search, Filter | ✅ Complete |
| **Shopping Cart** | Add/Remove, Update Quantity, Calculate Total | ✅ Complete |
| **Orders** | Create from Cart, Order History | ✅ Complete |

### 🚧 Planned

- ✅ JWT Authentication
- ✅ Role-Based Authorization (Admin/Customer)
- ✅ Payment Gateway Integration (Stripe/PayPal)
- ✅ Email Notifications (Order Confirmation)
- ✅ Product Inventory Management
- ✅ Rating & Reviews System
- ✅ Discount & Coupon System
- ✅ Redis Caching
- ✅ Serilog Logging
- ✅ Global Exception Handling
- ✅ API Versioning
- ✅ Rate Limiting
- ✅ Docker Support

---

## 🏗 Architecture

This project follows **Clean Architecture** principles with **CQRS** pattern:
┌─────────────────────────────────────────────────────────┐
│ Presentation │
│ (Minimal API) │
└────────────────────┬────────────────────────────────────┘
│
┌────────────────────▼────────────────────────────────────┐
│ Application │
│ (Commands, Queries, Handlers, DTOs) │
└────────────────────┬────────────────────────────────────┘
│
┌────────────────────▼────────────────────────────────────┐
│ Domain │
│ (Entities, Value Objects, Interfaces) │
└────────────────────┬────────────────────────────────────┘
│
┌────────────────────▼────────────────────────────────────┐
│ Infrastructure │
│ (DbContext, Migrations, Repositories) │
└─────────────────────────────────────────────────────────┘

text

### Why Clean Architecture?

- **Independent of Frameworks** - Core business logic doesn't depend on external libraries
- **Testable** - Business logic can be tested without UI, database, or web server
- **Independent of Database** - Easy to switch between SQL Server, PostgreSQL, or MongoDB
- **Independent of External APIs** - External services can be changed without affecting core logic

---

## 🛠 Tech Stack

### Core Framework
| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 9.0 | Runtime & Framework |
| C# | 12.0 | Programming Language |
| ASP.NET Core | 9.0 | Web API Framework |

### Data Access
| Technology | Version | Purpose |
|------------|---------|---------|
| Entity Framework Core | 9.0 | ORM |
| SQL Server | 2022 | Primary Database |
| AutoMapper | 12.0 | Object Mapping |

### Design Patterns & Libraries
| Technology | Purpose |
|------------|---------|
| MediatR | CQRS Implementation |
| FluentValidation | Request Validation |
| Swagger/OpenAPI | API Documentation |

### Dev Tools
| Tool | Purpose |
|------|---------|
| Git | Version Control |
| GitHub Actions | CI/CD |
| Postman | API Testing |

---

## 📦 Project Structure
EcommerceAPI/
├── src/
│ ├── Domain/ # Enterprise core business logic
│ │ ├── Entities/ # Database entities
│ │ ├── Enums/ # Enumerations
│ │ └── Interfaces/ # Domain interfaces
│ │
│ ├── Application/ # Application business logic
│ │ ├── Common/ # Shared utilities
│ │ ├── Users/ # User module
│ │ ├── Categories/ # Category module
│ │ ├── Products/ # Product module
│ │ ├── Carts/ # Cart module
│ │ ├── Orders/ # Order module
│ │ └── DTOs/ # Data transfer objects
│ │
│ ├── Infrastructure/ # External concerns
│ │ ├── Data/ # EF Core configuration
│ │ ├── Migrations/ # Database migrations
│ │ └── DependencyInjection.cs
│ │
│ └── WebAPI/ # Presentation layer
│ ├── Endpoints/ # Minimal API endpoints
│ ├── Middleware/ # Custom middleware
│ └── Program.cs # Application entry point
│
├── tests/ # Test projects
│ ├── UnitTests/ # Unit tests
│ └── IntegrationTests/ # Integration tests
│
├── .gitignore
├── README.md
├── LICENSE
└── EcommerceAPI.sln

text

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express)
- [Git](https://git-scm.com/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/ecommerce-api.git
   cd ecommerce-api
Configure connection string

Update appsettings.json in WebAPI project:

json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EcommerceDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
Install dotnet-ef tool (if not installed)

bash
dotnet tool install --global dotnet-ef
Apply database migrations

bash
dotnet ef database update --project src/Infrastructure --startup-project src/WebAPI
Run the application

bash
cd src/WebAPI
dotnet run
Access Swagger UI

Open your browser and navigate to:

text
https://localhost:7000/swagger
📡 API Endpoints
Users
Method	Endpoint	Description	Auth
POST	/api/users/register	Register new user	None
POST	/api/users/login	Login user	None
Categories
Method	Endpoint	Description	Auth
GET	/api/categories	Get all categories	None
GET	/api/categories/{id}	Get category by ID	None
POST	/api/categories	Create category	Admin
PUT	/api/categories/{id}	Update category	Admin
DELETE	/api/categories/{id}	Delete category	Admin
Products
Method	Endpoint	Description	Auth
GET	/api/products	Get all products	None
GET	/api/products/{id}	Get product by ID	None
GET	/api/products/category/{categoryId}	Get products by category	None
POST	/api/products	Create product	Admin
PUT	/api/products/{id}	Update product	Admin
DELETE	/api/products/{id}	Delete product	Admin
Cart
Method	Endpoint	Description	Auth
GET	/api/cart?userId={userId}	Get user cart	User
POST	/api/cart/items	Add item to cart	User
PUT	/api/cart/items/{itemId}	Update item quantity	User
DELETE	/api/cart/items/{itemId}	Remove item from cart	User
Orders
Method	Endpoint	Description	Auth
GET	/api/orders?userId={userId}	Get user orders	User
POST	/api/orders?userId={userId}	Create order from cart	User
GET	/api/orders/{orderId}	Get order details	User
Example Request
bash
# Create an order
curl -X POST "https://localhost:7000/api/orders?userId=1" \
  -H "Content-Type: application/json"

# Response
{
  "orderId": 1,
  "userId": 1,
  "orderDate": "2026-05-11T10:30:00Z",
  "totalAmount": 150.00,
  "status": "Pending"
}
🗄 Database Schema
sql
-- Core Tables
Users (Id, Username, Email, PasswordHash, CreatedAt)
Categories (Id, Name, Description, ParentCategoryId)
Products (Id, Name, Description, Price, StockQuantity, CategoryId)
CartItems (Id, UserId, ProductId, Quantity, AddedAt)
Orders (Id, UserId, OrderDate, TotalAmount, Status)
OrderItems (Id, OrderId, ProductId, Quantity, UnitPrice)

-- Relationships
Products → Categories (Many-to-One)
CartItems → Users, Products (Many-to-One)
Orders → Users (Many-to-One)
OrderItems → Orders, Products (Many-to-One)
🔒 Security
Current Security Measures
✅ Password Hashing (BCrypt)

✅ SQL Injection Prevention (EF Core Parameterized Queries)

✅ Input Validation (FluentValidation)

✅ HTTPS Enforcement

Planned Security Enhancements
🔄 JWT Authentication

🔄 Role-Based Authorization

🔄 Rate Limiting

🔄 CORS Configuration

🔄 XSS Protection Headers

🔄 CSRF Protection

📈 Performance
Current Optimizations
✅ Asynchronous Programming (async/await)

✅ Efficient Database Queries (EF Core Optimization)

Planned Optimizations
🔄 Redis Caching

🔄 Response Compression

🔄 Pagination for Large Datasets

🔄 Database Indexing Strategy

🔄 Connection Pooling

🧪 Testing
bash
# Run unit tests
dotnet test tests/UnitTests

# Run integration tests
dotnet test tests/IntegrationTests

# Run all tests with coverage
dotnet test --collect:"XPlat Code Coverage"
🚧 Roadmap
Phase 1: Foundation ✅
Project setup with Clean Architecture

Basic CRUD operations

Database migrations

Swagger documentation

Phase 2: Authentication & Security 🔄
JWT authentication

Role-based authorization

Password reset functionality

Email verification

Phase 3: Advanced Features 📅
Payment gateway integration

Product search & filtering

Reviews & ratings

Wishlist functionality

Phase 4: Production Ready 📅
Docker containerization

CI/CD pipeline (GitHub Actions)

Comprehensive logging (Serilog)

Application monitoring

Load testing & optimization

🤝 Contributing
Contributions are welcome! Please follow these steps:

Fork the repository

Create a feature branch (git checkout -b feature/AmazingFeature)

Commit your changes (git commit -m 'Add some AmazingFeature')

Push to the branch (git push origin feature/AmazingFeature)

Open a Pull Request

Coding Standards
Follow Clean Architecture principles

Write meaningful commit messages

Add comments for complex logic

Write unit tests for new features

Update documentation accordingly

📄 License
This project is licensed under the MIT License - see the LICENSE file for details.

👨‍💻 Author
Your Name

GitHub: @yourusername

LinkedIn: Your Name

Email: your.email@example.com

<div align="center">
⭐ Show Your Support
If this project helped you, please give it a star! ⭐

Built with ❤️ using .NET 9