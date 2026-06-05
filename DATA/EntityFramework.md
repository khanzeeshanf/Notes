
# What is EF?
Entity Framework (EF) is Microsoft's Object-Relational Mapper (ORM) for .NET  
It enables developers to work with databases using .NET objects instead of writing raw SQL.

`EF Core is the modern, lightweight, cross-platform, open-source version of EF designed for .NET Core/.NET 5`
<img width="1024" height="1536" alt="EF" src="https://github.com/user-attachments/assets/d3cf7da4-83be-4ada-9cb8-e04d60130849" />

why we use it
| Benefit               | Explanation                                                                                |
| --------------------- | ------------------------------------------------------------------------------------------ |
| Productivity          | Eliminates 80-90% of data-access code; work with C# classes instead of SQL  |
| Type Safety           | Compile-time checking vs. string-based SQL queries                                   |
| Maintainability       | Single source of truth; changes to schema reflected in code                          |
| Change Tracking       | Automatically detects changes and generates precise SQL                      |
| Database Independence | Switch databases by changing provider (SQL Server → PostgreSQL)                      |

## How it worked

`.NET Objects (Entities) ←→ DbContext (O/RM Layer) ←→ Database Provider ←→ Database`

- You define entity classes (C# classes mapping to tables)
- DbContext tracks changes to entities
- EF translates LINQ queries → SQL
- Change tracker detects Added/Modified/Deleted states
- SaveChanges() generates and executes INSERT/UPDATE/DELETE

`Entity Framework (EF) Core does not work only with SQL databases;
it also officially supports NoSQL databases. While EF was originally designed as an Object-Relational Mapper (ORM)
exclusively for relational databases, modern EF Core utilizes a provider plugin API that allows it to communicate with non-relational data`


## Entity Framework has 3 approaches for building the data model:
| Approach                  | What You Create First       | How Database Is Created                                                 | When to Use                                                                     |
| ------------------------- | --------------------------- | -------------------------------------------------------- | ---------------------------------------------------------------- |
| Code First                | C# entity classes (POCOs)   | EF creates DB from code using migrations                 | New projects, domain-driven design, want full control over code  |
| Database First (DB First) | Existing database           | EF generates C# classes from database using scaffolding  | Existing DB, legacy apps, data-intensive applications            |
| Model First               | EDMX visual model (diagram) | EF creates DB from visual model designer                 | Small projects, prefer visual design over coding                 |


 `In large organizations with multiple teams sharing a database, Database First is often safer 
 because it prevents migration conflicts and ensures everyone works with the same schema.`

 ## Scaffold DbContex
 This generates entity classes and DbContext from an existing database
 
 ```
# Using Package Manager Console
Scaffold-DbContext "Server=(localdb)\mssqllocaldb;Database=Blogging;Trusted_Connection=True;" \
  Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Tables Blog,Post -ContextDir Context -Context BlogContext
```
## Lazy Loading vs Eager Loading
Eager Loading Example

```csharp
var blogs = context.Blogs
    .Include(b => b.Posts)
    .ThenInclude(p => p.Author)
    .ToList();  // Single query with JOINs
```
Lazy Loading Example
```csharp
// Install: Microsoft.EntityFrameworkCore.Proxies
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseLazyLoadingProxies();  // Enable [web:12]
}

public class Blog
{
    public virtual ICollection<Post> Posts { get; set; }  // virtual required [web:12]
}

var blog = context.Blogs.Find(1);
var firstPost = blog.Posts.FirstOrDefault();  // Automatic query triggers here [web:12]
```

## What is DbContext and DbSet?

| Component | Purpose                                                                                                        |
| --------- | -------------------------------------------------------------------------------------------------------------- |
| DbContext | Represents a session with the database; gateway for CRUD operations; manages change tracking  |
| DbSet<T>  | Represents a table in the database; allows querying/saving entities of type T        |


## How to Connect to DB
A ) Override OnConfiguring
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer("Server=localhost;Database=MyDb;Trusted_Connection=True;");
}
```
OR  
B)Dependency Injection (Recommended for ASP.NET Core)
```csharp
// Program.cs
builder.Services.AddDbContext<BlogContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyDb;Trusted_Connection=True;"
  }
}
```

` In disconnected scenarios, you must explicitly set entity states (Add, Update, Attach) because EF doesn't track changes across request
`

##CURD and other operations
```
// DbContext configuration
optionsBuilder.UseSqlServer(connectionString)
              .UseLazyLoadingProxies()  // Optional
              .EnableSensitiveDataLogging();  // Dev only

// Query patterns
context.Blogs.Where(b => b.Url.Contains("example")).ToList();
context.Blogs.Include(b => b.Posts).ThenInclude(p => p.Author).ToList();
context.Blogs.AsNoTracking().Where(b => b.Id > 10).ToListAsync();

// CRUD
context.Blogs.Add(entity); await context.SaveChangesAsync();
context.Blogs.Update(entity); await context.SaveChangesAsync();
context.Blogs.Remove(entity); await context.SaveChangesAsync();

// Raw SQL
context.Blogs.FromSqlRaw("SELECT * FROM Blogs WHERE Id = {0}", id);
context.Database.ExecuteSqlRaw("UPDATE Blogs SET Url = {0}", newUrl);

// Transaction
using var tx = await context.Database.BeginTransactionAsync();
try { await context.SaveChangesAsync(); await tx.CommitAsync(); }
catch { await tx.RollbackAsync(); throw; }
//Raw SQL with safe parameterization
await context.Database.ExecuteSqlInterpolatedAsync($"UPDATE Blogs SET Url={newUrl} WHERE Id={blogId}");


```

## List of Key Extension Methods


| Category        | Methods                                                                                                                                                     |
| --------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Querying        | Where(), Select(), OrderBy(), OrderByDescending(), ThenBy(), ThenByDescending(), GroupBy(), Join(), Include(), ThenInclude(), Skip(), Take() thinktecture+1 |
| Tracking        | AsNoTracking(), AsTracking(), AsQueryTrackingBehavior(), AsSplitQuery(), AsSingleQuery() stackoverflow+1                                                    |
| Async           | ToListAsync(), FirstOrDefaultAsync(), SingleAsync(), AnyAsync(), CountAsync(), FindAsync(), SaveChangesAsync() scholarhat                                   |
| Filtering       | Where(), Any(), All(), Contains(), IsEmpty()                                                                                                                |
| Aggregation     | Count(), LongCount(), Sum(), Average(), Min(), Max(), Aggregate()                                                                                           |
| Change Tracking | Entry(), DetectChanges(), Update(), UpdateRange(), Attach(), Remove(), RemoveRange() learnentityframeworkcore+1                                             |
| Raw SQL         | FromSqlRaw(), FromSqlInterpolated(), ExecuteSqlRaw(), ExecuteSqlInterpolated() learnentityframeworkcore+1                                                   |
| Concurrency     | IsConcurrencyToken(), ValueGeneratedOnAdd(), ValueGeneratedOnAddOrUpdate()                                                                                  |


## Change Tracking Internals
`EF maintains an identity map within DbContext (same entity instance returned for same key)`

When entities are queried, EF stores original values in change tracker
`On SaveChanges():`
- DetectChanges() runs automatically (scans tracked entities)
- Determines EntityState (Added/Modified/Deleted/Unchanged)
- Generates SQL based on state
- Opens transaction
- Executes commands in dependency order (FK constraints)
- Commits/rolls back
- Memory leak risk: Long-lived DbContext retains all tracked entities

## N+1 Query Problem
Problem: N+1 queries (1 for Blogs + N for Posts) → performance disaster  
Fix 1: Eager loading → .Include(b => b.Posts).ToList() (single query)  
Fix 2: Project only needed data → .Select(b => new { b.Id, b.Posts })  
Detect: Use SQL Profiler or EF Core logging

## AsNoTracking When to Use
Use for read-only queries (display, API responses)
`Benefits: Skips change tracking overhead → 20-40% faster for read-heavy scenarios`

## DbContext Lifetime
- Scoped (recommended): One instance per request

- NOT Singleton: DbContext is not thread-safe; memory leaks from tracking

- NOT Transient: Unnecessary overhead, breaks unit of work pattern



## Migration Strategy

`Database-First Migration`

Step 1: Make Changes Directly in Database  
Step 2: Re-Scaffold to Update C# Models
```
Scaffold-DbContext "Server=localhost;Database=MyDb;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force
```
- `Force` / --force: Overwrites existing model files

- `tables` : Specify which tables to update

- `context` : Update existing DbContext instead of creating new one

Step 3 (Optional) Create Migration for Version Control
```bash
# Track the DB change in Git
dotnet ef migrations add AddPhoneNumberToUsers
```
This creates a migration file showing the ALTER TABLE for documentation.
