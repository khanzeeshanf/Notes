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


---
# What is Middleware in Web API (.NET)?

- Middleware is a software component or code block assembled into an application pipeline   to handle incoming HTTP requests and outgoing responses.
- Think of it as a series of specialized gates or an assembly line that every request
  must pass through before it reaches your core logic, and then pass back through on its
  way back to the client.

* Every request goes through middleware components before reaching the controller, and responses go through them again on the way back

```c#
  // .NET 6+ Program.cs
var app = builder.Build();
app.UseAuthentication();  // Middleware 1
app.UseAuthorization();   // Middleware 2
app.UseRouting();         // Middleware 3
app.MapControllers();     // Endpoint
app.Run();
```

### Existing (Built-in) Middleware
| Middleware          | Purpose                                           |
| ------------------- | ------------------------------------------------- |
| Authentication      | Adds authentication support      |
| Authorization       | Secures application with permissions  |
| Routing             | Routes requests to handlers        |
| CORS                | Manages cross-origin requests      |
| Session             | Adds user session support        |
| StaticFiles         | Serves CSS, JS, images d           |
| Diagnostics         | Handles exceptions/errors        |
| ResponseCompression | Enables gzip compression            |
| Logging             | Captures request/response logs       |
| HSTS                | Adds security headers                |


### we can create custom middleware
Three ways to create custom middleware:
1. Using Request Delegate (inline):
```c#
app.Use(async (context, next) =>
{
    Console.WriteLine("Before request");
    await next(); // call next middleware
    Console.WriteLine("After request");
});
```
2. Using Convention (class with InvokeAsync):
```c#
public class CustomMiddleware
{
    private readonly RequestDelegate _next;
    
    public CustomMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        // Before
        await _next(context);
        // After
    }
}

// Register in Program.cs
app.UseMiddleware<CustomMiddleware>();
```
3. Using IMiddleware Interface:
```c#
public class CustomMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        await next(context);
    }
}
```

# Middleware vs Filter

### What is Filter?

- Filter is a piece of code that runs at specific stages in the MVC request pipeline to execute custom logic
- Filters are attributes that can be applied to actions, controllers, or globally to modify request handling.

### Built-in Filters
| Filter Type   | When It Runs                      | Purpose                           | Example                             |
| ------------- | --------------------------------- | --------------------------------- | ----------------------------------- |
| Authorization | First (before everything)         | Check if user can access          | [Authorize]                 |
| Resource      | After routing, before action      | Caching, performance              | [ResponseCache]     |
| Action        | Before & after action method runs | Validate model, modify parameters | Custom validation    |
| Result        | Before & after action result      | Modify response                   | Custom header modification  |
| Exception     | Catches unhandled exceptions      | Error handling                    | [HandleError]       |


### How to Create Custom Filter
- step 1 Implement the Filter Interfac like
```c#
using Microsoft.AspNetCore.Mvc.Filters;

public class ExecutionTimeLoggerAttribute : Attribute, IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        // Runs BEFORE action method
        Console.WriteLine("Before action");
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Runs AFTER action method
        Console.WriteLine("After action");
    }
}

```
-step 2 Apply the Filter

Apply to a specific action:

```csharp
[ActionExecutionTimeLogger]
[HttpGet]
public IActionResult Get() { }
```
Apply to a controller:

```csharp
[CustomExceptionFilter]
public class UserController : ControllerBase { }
```

| Aspect       | Middleware                                                  | Filter                                                                          |
| ------------ | ----------------------------------------------------------- | ------------------------------------------------------------------------------- |
| Level        | Low-level, works on HttpContext stackoverflow+1             | High-level, works on MVC context                             |
| Scope        | Runs for all requests (including non-MVC) stackoverflow+1   | Runs only for MVC controller actions                             |
| MVC Context  | No access to ModelState, IActionResult stackoverflow        | Full access to MVC components                                 |
| Registration | In Program.cs with UseXxx() c-sharpcorner                   | On controller/action or globally                                   |
| Use Case     | Cross-cutting: auth, CORS, logging, routing stackoverflow+1 | Action-specific: validation, result modification, authorization  |
| Can Target   | All routes or specific routes                               | Single controller, action, or globally                           |
| Access       | HttpContext only                                            | HttpContext, ModelState, IActionResult, ActionDescriptor         |


### Use Middleware when:
- You need to handle all requests (even non-MVC)
- You only need HttpContext access (logging, auth, CORS)
- You want cross-cutting concerns at app level

### Use Filter when:
- You need MVC-specific details (ModelState, IActionResult)
- You want to apply to specific actions/controllers
- You need to modify action results or model validation
- Runs only for MVC controller actions

### Authorization Middleware vs Authorization Filter
Key Difference in One Line
-Authorization Middleware runs globally for all requests and checks permissions at the app level, while Authorization Filter runs only for MVC controller actions and checks permissions at the endpoint level

  
