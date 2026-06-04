# Dapper
<img width="1024" height="1536" alt="dapper" src="https://github.com/user-attachments/assets/fcfc40d8-9d71-42ba-8a37-e3ffcd5917a0" />

- **Dapper** is a lightweight **"Micro-ORM"** (Object-Relational Mapper) for .NET. Unlike full ORMs like Entity Framework (EF) Core, which generate SQL for you behind the scenes, Dapper takes a minimalist approach. 

- It doesn't write the SQL—you write the raw SQL, and Dapper handles the tedious job of mapping the database results directly into your C# objects with blazing-fast speed.

## Why use Dapper?
Why choose Dapper over Entity Framework Core

**Performance:** Dapper is famously known as the "King of Micro-ORMs." It is nearly as fast as using raw ADO.NET SqlDataReader because it uses clever caching and dynamic IL (Intermediate Language) generation under the hood.

**Control:** You have 100% control over the SQL queries. If you need to optimize a complex query or use database-specific features, Dapper won't get in your way.

**Simplicity:** It extends the standard IDbConnection interface. You just open a connection, write a line of code, and get your C# objects back.


## To use Dapper, you first install the NuGet package:

```bash
dotnet add package Dapper
dotnet add package Microsoft.Data.SqlClient
```


## Fetching Data (Querying)

Dapper provides Query<T>, QueryFirstOrDefault<T>, and QuerySingle<T>.
```csharp
using Microsoft.Data.SqlClient;
using Dapper;

string connectionString = "YourConnectionStringHere";

using (var connection = new SqlConnection(connectionString))
{
    // 1. Get all products
    string sqlAll = "SELECT Id, Name, Price FROM Products";
    IEnumerable<Product> products = connection.Query<Product>(sqlAll);

    // 2. Get a single product using Parameterized Queries (Safe from SQL Injection!)
    string sqlSingle = "SELECT Id, Name, Price FROM Products WHERE Id = @ProductId";
    var product = connection.QueryFirstOrDefault<Product>(sqlSingle, new { ProductId = 1 });
}
```
## Modifying Data (Executing Commands)

```C#
using (var connection = new SqlConnection(connectionString))
{
    string insertSql = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price)";
    
    var newProduct = new { Name = "Gaming Mouse", Price = 49.99m };
    
    int rowsAffected = connection.Execute(insertSql, newProduct);
    Console.WriteLine($"{rowsAffected} row(s) inserted.");
}
```
## Running a Stored Procedure

Dapper makes running stored procedures incredibly clean by using the commandType parameter.

```C#
using (var connection = new SqlConnection(connectionString))
{
    var parameters = new { CategoryId = 5 };
    
    var products = connection.Query<Product>(
        "GetProductsByCategory", 
        parameters, 
        commandType: System.Data.CommandType.StoredProcedure
    );
}
```

## QueryMultiple

QueryMultiple is used when you want to execute multiple SQL queries in a single database round-trip and map the results to different C# objects. This is a massive performance saver for fetching related data.

**The Scenario**

Imagine fetching an Invoice and all its InvoiceItems at the same time.
```
// Code Implementation
string sql = @"
    SELECT Id, CustomerName FROM Invoices WHERE Id = @InvoiceId;
    SELECT Id, Product, Amount FROM InvoiceItems WHERE InvoiceId = @InvoiceId;";

using (var connection = new SqlConnection(connectionString))
{
    using (var multi = await connection.QueryMultipleAsync(sql, new { InvoiceId = 1 }))
    {
        // Read the first result set (Invoice)
        var invoice = await multi.ReadFirstOrDefaultAsync<Invoice>();
        
        if (invoice != null)
        {
            // Read the second result set (Invoice Items) and assign them
            var items = await multi.ReadAsync<InvoiceItem>();
            invoice.Items.AddRange(items);
        }
        
        return invoice;
    }
}
```
## Dapper.Contrib
Dapper.Contrib is an official extension package that gives you basic CRUD methods (Insert, Update, Get, Delete) without writing raw SQL.
First, install the NuGet package:

```Bash
dotnet add package Dapper.Contrib
```
you use attributes like [Table] and [Key] (for auto-incrementing IDs) or [ExplicitKey] (if you provide the ID yourself) to decorate your model

```c#
using (var connection = new SqlConnection(_connString))
        {
            // 1. CREATE (Insert)
            var newCustomer = new Customer { Name = "Alice", Email = "alice@email.com" };
            long newId = connection.Insert(newCustomer); // Returns the newly generated ID
            
            // 2. READ (Get)
            Customer customer = connection.Get<Customer>(newId);
            
            // 3. UPDATE
            customer.Email = "alice.new@email.com";
            bool isSuccess = connection.Update(customer); // Generates UPDATE SQL automatically
            
            // 4. DELETE
            bool isDeleted = connection.Delete(customer); // Generates DELETE SQL automatically
        }
```

## Real-Life Scenarios: Dapper vs. Entity Framework (EF)
I prefer Entity Framework Core for rapid development and standard CRUD operations, but I bring in Dapper for performance-critical APIs, reporting, or when I need to write highly optimized, complex SQL queries


### 1 The CQRS Pattern (Command Query Responsibility Segregation)

In modern high-scale applications, architecture is often split into Write operations (commands) and Read operations (queries).

**The Setup:** You use EF Core for the Write side because EF handles complex business logic, tracking changes, and maintaining database relationships easily.

**Why Dapper Wins on Reads:** For the Read side (like populating a massive dashboard, generating reports, or supplying data to search filters), you don't need change-tracking or heavy object graphs. You use Dapper to execute raw, ultra-fast SELECT statements directly into flat Data Transfer Objects (DTOs).

### High-Throughput Analytics & Reporting Dashboards
Imagine you are building an analytics dashboard for an e-commerce platform that needs to pull data from millions of rows across 5 joined tables (e.g., calculating average order values per region over time).

The Problem with EF: EF Core's LINQ provider might generate a deeply nested, suboptimal SQL query with unnecessary joins or subqueries that slows down the database.

Why Dapper Wins: A DBA (Database Administrator) can write a highly optimized, perfectly indexed raw SQL query or Stored Procedure. Dapper allows you to run that exact hand-crafted query without any overhead, serving the dashboard in milliseconds instead of seconds.

### Dealing with Legacy Databases
Imagine you are hired to build a new microservice that interacts with a 15-year-old database designed without modern conventions (e.g., composite keys everywhere, no clear foreign keys, tables named TBL_MSTR_01, etc.).

**The Problem with EF**: Forcing EF Core to map to a poorly designed legacy database requires hundreds of lines of messy Fluent API configurations.

**Why Dapper Wins:** Dapper doesn't care about database design or relationships. As long as you can write a SQL query that returns columns matching your C# property names (using AS aliases if necessary), Dapper will map it perfectly. It completely decouples your application code from the messy database structure.

### How do you prevent SQL Injection attacks in Dapper?

Always use Parameterized Queries by passing an anonymous object or a class instance into Dapper's parameter argument. Never use string interpolation ($"") or concatenation to build SQL strings with user inputs.

```c#
// DO NOT DO THIS (Vulnerable to SQL Injection):
var sql = $"SELECT * FROM Users WHERE Email = '{userInput}'";
var user = connection.QueryFirstOrDefault<User>(sql);

// DO THIS (Safe):
var sql = "SELECT * FROM Users WHERE Email = @Email";
var user = connection.QueryFirstOrDefault<User>(sql, new { Email = userInput });
```

