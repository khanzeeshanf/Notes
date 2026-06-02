# What is Web API in .NET
<img width="1024" height="1536" alt="1231231312" src="https://github.com/user-attachments/assets/1a83706f-0d3d-4d57-a4fd-f8ce7fa54dd6" />


  - ASP.NET Web API is a framework for building HTTP-based services (REST APIs) that return data like JSON or XML instead of HTML views.

  - It's like WCF but only supports HTTP, making it ideal for RESTful services on web, mobile, and desktop clients

.NET Core vs .NET Framework 4.8
Both .NET Core and .NET 4.8 have Web API support.
| Framework           | Web API Type         | Notes                                              |
| ------------------- | -------------------- | --------------------------------------------------- |
| .NET Framework 4.8  | ASP.NET Web API 2    | Runs on Windows, IIS, uses System.Web                |
| .NET Core / .NET 5+ | ASP.NET Core Web API | Cross-platform, Linux/macOS/Windows, no System.Web  |


# Key Files in WEB API

* Startup.cs
  Startup.cs is the configuration class for ASP.NET Core (used in .NET 5 and earlier).
  It has two key methods
    - <mark>ConfigureServices</mark>	: Register services	Add DI services like database, logging, auth
    - <mark>Configure</mark>	Setup middleware	Configure HTTP request pipeline (routing, JSON, auth)
* Host.cs / Program.cs
    Host is the entry point that creates the web server (Kestrel) and runs the app
  
In .NET 6+, Startup.cs merged into Program.cs (minimal hosting model).
``` C#
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();
```
* <mark>appsettings.json</mark> : IConfiguration reads app settings from appsettings.json, environment variables, command-line args, etc
* IServiceCollection is the DI container where you register services

---
# What is DI (Dependency Injection)?

DI is a design pattern that separates components from their dependencies, making code testable, maintainable, and loosely coupled.
Instead of creating objects with new, you inject them via constructor/property/method.

In .NET 6+ (Minimal Hosting) : All registration happens in Program.cs using builder.Services
``` csharp
var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<ICacheService, CacheService>();
builder.Services.AddScoped<IDbContext, AppDbContext>();
builder.Services.AddTransient<IMessageService, EmailService>();

var app = builder.Build();
app.MapControllers();
app.Run();
```

Before .NET 5 (Startup.cs)
Registration happens in Startup.cs inside ConfigureServices

``` C#
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<ICacheService, CacheService>();
        services.AddScoped<IDbContext, AppDbContext>();
        services.AddTransient<IMessageService, EmailService>();
    }

    public void Configure(IApplicationBuilder app) { }
}

```
## DI Scopes (Lifetimes)
.NET provides 3 scopes

| Scope     | When Created               | Lifetime            | Use Case                                 | Example                                                         |
| --------- | -------------------------- | ------------------- | ---------------------------------------- | --------------------------------------------------------------- |
| Singleton | Once, first time requested | Entire app lifetime | Shared data, cache, config  ,logs    | builder.Services.AddSingleton<ICache, Cache>()        |
| Scoped    | Once per HTTP request      | Single request   ,The Controller, Repository, and Data Class will share the same instance during User A's request.  | DbContext, unit of work         | builder.Services.AddScoped<IUserRepo, UserRepo>()         |
| Transient | Every time requested       | Each injection   ,Even within the same HTTP request, the Controller, Repository, and Data Class will each get their own separate, unique instance.   | Lightweight, stateless services | builder.Services.AddTransient<IMsgService, MsgService>()  |


- By default, .NET creates a new instance of your controller for every single HTTP request it receives.
    Why : Thread Safety: Multiple users can request data at the same time. Giving each request its own controller instance prevents different threads from accidentally sharing or corrupting state.

- You can force .NET to reuse a single instance of a controller by explicitly registering it as a Singleton in your
    <i>builder.Services.AddSingleton<UserController>();</i>

# Lifecycle of an API request

* Server (Kestrel) : The built-in web server (Kestrel) receives the raw request and converts it into an internal HttpContext object.
      -->
* Middleware Pipeline : The request passes through a sequential chain of middleware components (configured in Program.cs)
        Exception Handling Middleware: Sets up a global safety net to catch any unhandled errors during the request.
        HTTPS Redirection Middleware: Forcibly redirects any unsafe HTTP requests to secure HTTPS URLs.
        Routing Middleware: Analyzes the incoming URL to match it with a specific Controller and Action method.
        CORS Middleware: Validates whether the external domain making the request has permission to access your API.
        Authentication Middleware: Validates identity tokens (like JWTs) to verify who the user is.
        Authorization Middleware: Checks the verified user's roles or policies to determine what they are allowed to do.
 --->
* Filter & MVC: 
        Model Binding: Automatically maps incoming JSON, form data, or query strings into C# objects/parameters.
        Action Filters: Executes custom code immediately before or after your controller method runs (often used for request validation).
        Action Execution: Runs your custom business logic inside the Controller (e.g., calling services, querying databases).
        Result Execution: Converts the returned C# data or status codes (like Ok() or NotFound()) into a standard HTTP Response package.
        The Reverse Flow: Sends the completed response backward through the same middleware pipeline to be modified or logged before Kestrel delivers it to the client.
