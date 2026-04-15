# E-Commerce API - Professional Backend Solution

A modern, robust, and secure E-Commerce API built with .NET 8 using Clean Architecture principles. This project provides a full-featured backend for managing products, categories, shopping carts, orders, and promotional codes with advanced security and auditing.

---

## 🚀 Tech Stack

- **Framework**: .NET 8 Web API
- **Persistence**: Entity Framework Core 8 (SQL Server)
- **Security**: ASP.NET Core Identity, JWT Bearer Authentication
- **Mapping**: AutoMapper
- **Validation**: FluentValidation
- **Email**: MailKit (SMTP)
- **Documentation**: Swagger/OpenAPI

---

## 🏗 Architecture

The project follows **Clean Architecture** to ensure high maintainability and testability:

```text
Project API (Entry Point)
   │
   ├── Application (Interfaces, DTOs, Services, Mappings, Validators)
   │     │
   │     └── Domain (Entities, Enums, Base Logic)
   │
   └── Infrastructure (Data Context, Repositories, Unit of Work, Settings)
```

- **Domain**: Pure business entities and shared logic. No external dependencies.
- **Application**: Business logic implementations and orchestration.
- **Infrastructure**: Implementation of persistence, external services (Email), and database-specific configurations.
- **API**: Controllers, Middlewares, and Program setup.

---

## 📋 Prerequisites

Before running the project, ensure you have the following installed:
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or LocalDB)
- [Git](https://git-scm.com/downloads)

---

## 🛠 Setup & Installation

1. **Clone the repository**:
   ```bash
   git clone https://github.com/mahmoudlabeb/E-commerce.git
   cd E-commerce
   ```

2. **Configure Database**:
   Update the connection string in `Project/appsettings.json` if necessary:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Setup User Secrets**:
   Set up your local SMTP credentials for development:
   ```bash
   cd Project
   dotnet user-secrets init
   dotnet user-secrets set "MailSettings:Username" "your-email@example.com"
   dotnet user-secrets set "MailSettings:Password" "your-app-password"
   ```

4. **Run Migrations**:
   Ensure you have the `dotnet-ef` tool installed, then run:
   ```bash
   dotnet ef database update
   ```

5. **Run the Project**:
   ```bash
   dotnet run
   ```
   The API will be available at `https://localhost:5001` (or check console output).

---

## 📍 API Endpoints Summary

### Authentication (`/api/Auth`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| POST | `/register` | Register a new user account |
| POST | `/login` | Authenticate and get JWT/Refresh tokens |
| POST | `/refresh-token` | Renew JWT using Refresh token |
| POST | `/forgot-password` | Send password reset email |
| POST | `/reset-password` | Update password using reset token |

### Products (`/api/Products`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| GET | `/` | List products (Paginated, Search, Sort) |
| GET | `/{id}` | Get product details |
| POST | `/` | Add new product (Authorized) |
| PUT | `/{id}` | Update product (Seller/Admin) |
| DELETE | `/{id}` | Soft delete product (Seller/Admin) |

### Categories (`/api/Categories`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| GET | `/` | List all categories (Paginated) |
| GET | `/{id}/products` | Get products belonging to a category |
| POST | `/` | Create category (Admin only) |

### Cart (`/api/Cart`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| GET | `/` | Get current user/guest cart |
| POST | `/items` | Add product to cart |
| PUT | `/items/{id}` | Update item quantity |
| POST | `/apply-promo` | Apply a promo code to subtotal |
| POST | `/checkout-summary` | View totals before placing order |

### Orders (`/api/Orders`)
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| GET | `/` | List user order history (Paginated) |
| POST | `/` | **Checkout**: Transform cart into Order (Transactional) |
| PUT | `/{id}/cancel` | Cancel a Pending order |

---

## 🔐 Auth & Roles

The system uses **JWT (JSON Web Tokens)** for authentication.
- **JWT Lifespan**: 15 Minutes
- **Refresh Token Lifespan**: 7 Days

| Role | Permissions |
| :--- | :--- |
| **Admin** | Full system control, manage categories, delete any item, manage promo codes. |
| **Seller** | Manage own products, view own analytics (if implemented). |
| **Customer** | Browse catalog, manage own cart, place and view own orders. |

---

## 🌍 Environment Variables (Production)

For production deployments (e.g., Azure, AWS, Docker), set the following variables:

| Variable | Description |
| :--- | :--- |
| `ConnectionStrings__DefaultConnection` | Production Database Connection String |
| `JwtSettings__Key` | Secret key (min 32 chars) |
| `MAILSETTINGS__USERNAME` | Production SMTP Username |
| `MAILSETTINGS__PASSWORD` | Production SMTP Password |

---

## 📜 License
Licensed under the [MIT License](LICENSE).
