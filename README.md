# OnlineStoreSystem

A C# ASP.NET Core MVC online store application with session-based user authentication, backed by Entity Framework Core and SQL Server. Users can register, log in, browse/manage products, and place and view orders.

## Features

- User registration and login (session-based authentication, no external auth provider)
- Automatic redirect to registration if no users exist in the database yet
- Product management (list, create products with name, price, and stock quantity)
- Order management (view your orders, order details with line items, order history)
- Login-required access control on protected controllers (`[RequireLogin]` filter)
- Automatic EF Core database migration on application startup
- Exception dump service that logs detailed error information to a Logs folder
- UI text in Azerbaijani

## Technologies

- C# / ASP.NET Core MVC
- Entity Framework Core (with automatic migrations)
- SQL Server
- Session-based authentication (`AddSession`, `IDistributedMemoryCache`)
- Custom action filters and exception logging service
- Layered architecture (DAL / BLL / AppUI)

## Architecture

The solution is split into three projects:

- **OnlineStoreSystem.DAL** — Data Access Layer: `AppDbContext`, entities (User, Product, Order, OrderItem), and enums.
- **OnlineStoreSystem.BLL** — Business Logic Layer.
- **OnlineStoreSystem.AppUI** — Presentation Layer: MVC controllers (`AuthController`, `ProductsController`, `OrdersController`, `HomeController`), Razor views, custom filters, and the exception dump service.

## Requirements

- .NET SDK installed (https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or full instance)
- A configured connection string named `DefaultConnection` in `appsettings.json` under `OnlineStoreSystem.AppUI`

## Installation and Run

git clone https://github.com/RenaMehdiyeva88/OnlineStoreSystem.git
cd OnlineStoreSystem/OnlineStoreSystem.AppUI

Update the `DefaultConnection` string in `appsettings.json` to point to your SQL Server (or LocalDB) instance, then run:

dotnet run

The app applies EF Core migrations automatically on startup. Open the URL shown in the console in your browser — you'll land on the login page, and if no users exist yet, you'll be redirected to register the first account.

## Usage Example

1. Register the first user account (you'll be redirected here automatically if the database is empty).
2. Log in.
3. Go to **Products** to view or add products.
4. Go to **Orders** to view your order history and order details.

## Project Structure

OnlineStoreSystem/
├── OnlineStoreSystem.DAL/
│   ├── Data/AppDbContext.cs
│   ├── Entities/              # User, Product, Order, OrderItem
│   └── Enums/
├── OnlineStoreSystem.BLL/
├── OnlineStoreSystem.AppUI/
│   ├── Controllers/            # AuthController, ProductsController, OrdersController, HomeController
│   ├── Filters/                 # RequireLogin action filter
│   ├── Services/                 # ExceptionDumpService
│   ├── Views/
│   └── Program.cs               # App startup, session config, auto-migration
└── README.md

## Author

RenaMehdiyeva88 (https://github.com/RenaMehdiyeva88)
