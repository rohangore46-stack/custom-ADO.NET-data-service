# Custom ADO.NET Data Service with Caching and Web API

## 1. Project Overview

This project demonstrates how to build a reusable data access layer using **ADO.NET** in an ASP.NET Core Web API application.

It uses both connected and disconnected data access models to perform database operations. It also implements SQL transactions to maintain data consistency and memory caching to improve API performance.

The project uses **C#, ASP.NET Core Web API, ADO.NET, SQL Server, and IMemoryCache**.

## 2. Technologies Used

- C#
- ASP.NET Core Web API (.NET 8)
- ADO.NET
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- IMemoryCache
- Swagger / OpenAPI
- Visual Studio

## 3. Project Features

- Perform CRUD operations using ADO.NET.
- Use parameterized SQL queries to prevent SQL injection.
- Implement connected data access using `SqlConnection` and `SqlCommand`.
- Implement disconnected data access using `SqlDataAdapter` and `DataSet`.
- Use SQL transactions for multi-table operations.
- Implement commit and rollback functionality.
- Create RESTful Web API endpoints that return JSON responses.
- Implement memory caching using `IMemoryCache`.
- Configure cache expiration through `appsettings.json`.
- Test API endpoints using Swagger.

## 4. Project Structure

```text
CustomADODataService/
│
├── Controllers/
│   └── ProductsController.cs
│
├── Data/
│   └── ProductRepository.cs
│
├── Models/
│   ├── Product.cs
│   ├── Order.cs
│   └── OrderItem.cs
│
├── Database/
│   └── CustomADODataDB.sql
│
├── Program.cs
├── appsettings.json
├── CustomADODataService.csproj
├── README.md
└── .gitignore
```

## 5. Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open `Database/CustomADODataDB.sql`.
4. Execute the SQL script.
5. The script creates the `CustomADODataDB` database and the required tables:
   - Products
   - Orders
   - OrderItems

It also inserts sample product records.

## 6. Configure Connection String

Open `appsettings.json` and update the SQL Server connection string according to your system.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=CustomADODataDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "CacheSettings": {
    "ExpirationMinutes": 5
  }
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

## 7. How to Run the Project

**Step 1:** Open the project in Visual Studio or VS Code.

**Step 2:** Restore the required NuGet packages.

```bash
dotnet restore
```

**Step 3:** Update the database connection string in `appsettings.json`.

**Step 4:** Execute the SQL script in SQL Server Management Studio.

**Step 5:** Build the project.

```bash
dotnet build
```

**Step 6:** Run the application.

```bash
dotnet run
```

**Step 7:** Open the Swagger URL shown in the terminal to test the API endpoints.

## 8. API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Add a new product |
| PUT | `/api/products/{id}` | Update an existing product |
| DELETE | `/api/products/{id}` | Delete a product |
| GET | `/api/products/disconnected` | Retrieve products using DataSet |
| POST | `/api/products/orders` | Create an order using a transaction |

## 9. ADO.NET Implementation

### Connected Architecture

The connected architecture uses:

- `SqlConnection` to connect to SQL Server.
- `SqlCommand` to execute SQL queries.
- `SqlDataReader` to read database records.

### Disconnected Architecture

The disconnected architecture uses:

- `SqlDataAdapter` to retrieve data.
- `DataSet` to store data in memory.
- Data can be accessed without keeping the database connection continuously open.

### Transaction Management

The order creation operation uses SQL transactions.

- **Commit:** Saves all database changes when the operation succeeds.
- **Rollback:** Cancels the transaction if an error occurs.

### Memory Caching

The project uses `IMemoryCache` to temporarily store product data.

- Reduces repeated database calls.
- Improves API response performance.
- Cache expiration is configurable.
- Cache is invalidated when product data changes.

## 10. Testing

You can test all API endpoints using Swagger UI.

Example POST request to add a product:

```json
{
  "name": "Laptop",
  "price": 55000,
  "stock": 10
}
```

Use the appropriate product fields shown in the `Product.cs` model when sending requests.

## 11. Advantages

- Improves database access performance.
- Provides reusable data access code.
- Uses parameterized queries for safer database operations.
- Maintains data consistency through transactions.
- Supports connected and disconnected architectures.
- Reduces unnecessary database calls through caching.
- Provides RESTful API endpoints for client applications.

## 12. Conclusion

This project helped me understand how to develop a reusable data access layer using ADO.NET. I learned how to perform CRUD operations, retrieve disconnected data using DataSet, manage SQL transactions, create RESTful Web API endpoints, and implement memory caching.

Overall, this project demonstrates practical database connectivity and API development using ASP.NET Core and ADO.NET.

---

**Project Name:** Custom ADO.NET Data Service with Caching and Web API  
**Framework:** ASP.NET Core Web API (.NET 8)  
**Database:** Microsoft SQL Server  
**Language:** C#
