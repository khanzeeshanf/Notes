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

# Web API Method Return Types

| Return Type                                | Use Case                                     | Status Code    | Notes                                                       |
| ------------------------------------------ | -------------------------------------------- | -------------- | ----------------------------------------------------------- |
| IActionResult                              | Multiple outcomes (OK, BadRequest, NotFound) | Any            | Most flexible, recommended                    |
| ActionResult<T>                            | Return specific type OR status code          | Any            | Type-safe + flexible, recommended for data APIs  |
| Task<IActionResult>                        | Async method with multiple outcomes          | Any            | Async version of IActionResult                     |
| Task<ActionResult<T>>                      | Async method returning data OR status        | Any            | Best for async data APIs                           |
| Concrete type (string, int, List<T>, User) | Simple API, always returns OK                | 200 OK         | Less flexible, auto-serializes to JSON           |
| IEnumerable<T> / List<T>                   | Return list of items                         | 200 OK         | Always 200, auto-serializes                        |
| void                                       | No return data                               | 204 No Content | Fixed status, no body                            |


| Scenario                                | Return Type                                            |
| --------------------------------------- | ------------------------------------------------------ |
| Multiple outcomes (OK, Error, NotFound) | IActionResult or ActionResult<T>            |
| Async with multiple outcomes            | Task<IActionResult> or Task<ActionResult<T>>  |
| Simple data, always OK                  | Concrete type (List<T>, User)               |
| Async simple data                       | Task<List<T>> or Task<User>                   |
| No return data                          | void → 204 No Content                       |
| Full HTTP control (headers, custom)     | HttpResponseMessage (old)                |
| Modern clean code                       | IActionResult (recommended)                   |

-----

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

<img width="1024" height="1536" alt="2323bgrt563cvc892323" src="https://github.com/user-attachments/assets/410b120a-99f9-452f-81cf-32d6207fee44" />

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
| Registration | In Program.cs with UseXxx()                    | On controller/action or globally                                   |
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



------

#  Routing in web api

- Routing is the process of matching an incoming HTTP request to a specific controller action.
- It determines how URLs are mapped to controller actions in your API.

## How Routing Works

When a request comes in:
- Routing middleware matches the URL to a defined route
- Finds the controller and action method based on the route
- Executes the matched action and returns the response

### Types of Routing
1. Convention-Based Routing (Global)
Defined globally in Program.cs (.NET Core) or WebApiConfig.cs (.NET 4.8):

.NET 6+ (Program.cs):

```csharp
builder.Services.AddRouting();
var app = builder.Build();
app.MapControllers(); // Default route: api/{controller}/{id}
```

.NET Core 3.1 (Startup.cs):

```csharp
public void Configure(IApplicationBuilder app)
{
    app.UseRouting();
    app.UseEndpoints(endpoints =>
    {
        endpoints.MapControllers();
    });
}
```
.NET Framework 4.8 (WebApiConfig.cs):

```csharp
config.Routes.MapHttpRoute(
    name: "DefaultApi",
    routeTemplate: "api/{controller}/{id}",
    defaults: new { id = RouteParameter.Optional }
);
```

2. Attribute Routing (Fine-grained control)
Defined directly on controller and action using attributes:

```csharp
[Route("api/[controller]")]  // Controller level
public class UserController : ControllerBase
{
    [HttpGet]                    // GET /api/user
    public IActionResult GetAll() { }

    [HttpGet("{id}")]            // GET /api/user/123
    public IActionResult GetById(int id) { }
  }
  ```

## Can We Customize Routing?
Yes, you can fully customize routing.


Customization Examples
1. Global Route with Action Name:

```csharp
// .NET 4.8 - WebApiConfig.cs
config.Routes.MapHttpRoute(
    name: "ActionApi",
    routeTemplate: "api/{controller}/{action}/{id}",
    defaults: new { id = RouteParameter.Optional }
);
```
// Now URLs become: /api/users/GetById/123
2. Controller-Level Routing:

```csharp
[RoutePrefix("v1/[controller]")]
public class UserController : ApiController
{
    // GET: v1/user
    public IHttpActionResult Get() { }
}
```
3. Action-Level Custom Route:

```csharp
[Route("~/Notification/Email")]
public IHttpActionResult SendEmail() { }
```
// URL: /Notification/Email (overrides RoutePrefix)
4. Custom Route Template:

```csharp
config.Routes.MapHttpRoute(
    name: "CustomRoute",
    routeTemplate: "{region}/{controller}/{id}",
    defaults: new { id = RouteParameter.Optional }
);
```
// URL: /north/users/123


# Route Constraints List
Route constraints restrict how URL parameters are matched to action methods
Syntax: {parameter:constraint}

| Constraint | Description                                       | Example                                         |
| ---------- | ------------------------------------------------- | ----------------------------------------------- |
| alpha      | Matches uppercase or lowercase letters (a-z, A-Z) | {x:alpha}                          |
| bool       | Matches a Boolean value (true/false)              | {x:bool}                           |
| datetime   | Matches a DateTime value                          | {x:datetime}                       |
| decimal    | Matches a decimal value                           | {x:decimal}                        |
| double     | Matches a 64-bit floating-point value             | {x:double}                         |
| float      | Matches a 32-bit floating-point value             | {x:float}                          |
| guid       | Matches a GUID value                              | {x:guid}                           |
| int        | Matches a 32-bit integer value                    | {x:int}                            |
| long       | Matches a 64-bit integer value                    | {x:long}                           |
| uuid       | Matches a UUID value                              | {x:uuid}                           |
| int?       | Matches a nullable integer                        | {id:int?}                          |
| length     | Matches string with specified length or range     | {x:length(6)} or {x:length(1,20)}  |
| minlength  | Matches string with minimum length                | {x:minlength(10)}                  |
| maxlength  | Matches string with maximum length                | {x:maxlength(10)}                  |
| min        | Matches integer with minimum value                | {x:min(10)}                        |
| max        | Matches integer with maximum value                | {x:max(10)}                        |
| range      | Matches integer within a range                    | {x:range(10,50)}                   |
| regex      | Matches a regular expression                      | {x:regex(^\\d{3})}                 |


Examples
Type Constraints:

```csharp
[HttpGet("{id:int}")]                    // Only matches integers
public IActionResult GetById(int id) { }

[HttpGet("{name:alpha}")]                // Only letters
public IActionResult GetByName(string name) { }

[HttpGet("{email:email}")]               // Valid email format
public IActionResult GetByEmail(string email) { }

```
Range Constraints:

```csharp
[HttpGet("{age:int:min(0):max(150)}")]   // Age between 0-150
public IActionResult GetByAge(int age) { }

[HttpGet("{page:int:min(1)}/{pageSize:int:range(1,100)}")]
public IActionResult GetPage(int page, int pageSize) { }

```
Length Constraints:

```csharp
[HttpGet("{code:length(6)}")]            // Exactly 6 characters
public IActionResult GetByCode(string code) { }

[HttpGet("{username:length(3,20)}")]     // 3-20 characters
public IActionResult GetByUsername(string username) { }

```
Regex Constraint:

```csharp
[HttpGet("{phone:regex(^\d{3}-\d{3}-\d{4}$)}")]  // Phone format 123-456-7890
public IActionResult GetByPhone(string phone) { }
```


<img width="1024" height="1536" alt="23ewrdfsg453236557" src="https://github.com/user-attachments/assets/f7224d86-9e13-4c1c-98f5-54a07c364c0a" />


# AutoMapper in Web API?

AutoMapper is an object-to-object mapping library that automatically converts one object type to another, eliminating manual property-by-property mapping.

### Common Use Case in Web API
Mapping Domain Entities to DTOs

```csharp
// Entity (Database Model)
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}

// DTO (API Response)
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; }
}

// Manual mapping (without AutoMapper)
var userDto = new UserDto
{
    Id = user.Id,
    Name = user.Name,
};

// AutoMapper (with AutoMapper)
var userDto = _mapper.Map<UserDto>(user);
```

How to use

```
Install-Package AutoMapper.Extensions.Microsoft.DependencyInjection
```

Create Profile

What is Profile?
Profile is a class that inherits from AutoMapper.Profile and contains all your mapping configurations.
It's where you define source-to-destination mappings using CreateMap

      dotnet add package AutoMapper
      
```csharp
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<User, UserDto>();           // Entity → DTO
        CreateMap<UserDto, User>();           // DTO → Entity
    }
}
```
Register in DI

```csharp
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
```

 Inject & Use in Controller

 Custom Mapping
When property names don't match:

```csharp
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.IsActive));
    }
}
```
------
# What is Model Binder?
Model Binder is a mechanism that automatically maps HTTP request data to action method parameters or model properties

- ASP.NET Core has a built-in DefaultModelBinder that handles most scenarios automatically:
  - Converts string values to int, bool, DateTime, etc. automatically
  - Populates complex objects property by property
  - Works with arrays, collections, and dictionaries

```csharp
// Client sends: POST /api/users { "name": "John", "email": "john@email.com" }

// Controller action
[HttpPost]
public IActionResult Create(User user)  // ← Model binder creates User object
{
    // user.Name = "John"
    // user.Email = "john@email.com"
    // All automatically done by Model Binder!
}
```

you can create custom model binders
A real-life custom model binder example is when a third-party API sends nonstandard values like Yes/No for booleans, but your controller wants a strongly typed bool

      GET /api/orders?isPriority=Yes

```csharp
public class YesNoBooleanModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider
            .GetValue(bindingContext.ModelName)
            .FirstValue;

        if (string.Equals(value, "Yes", StringComparison.OrdinalIgnoreCase))
        {
            bindingContext.Result = ModelBindingResult.Success(true);
        }
        else if (string.Equals(value, "No", StringComparison.OrdinalIgnoreCase))
        {
            bindingContext.Result = ModelBindingResult.Success(false);
        }
        else
        {
            bindingContext.ModelState.AddModelError(
                bindingContext.ModelName,
                "Value must be Yes or No.");
        }

        return Task.CompletedTask;
    }
}
```
At interview level, the key idea is that a custom model binder is useful when input normalization belongs at the framework boundary, not inside controller business logic. That keeps controllers thin, improves reusability across endpoints, and centralizes parsing rules for legacy clients, composite identifiers, or domain-specific value objects.

A strong answer also mentions when not to use one: if simple validation or transformation can be handled with DTOs, converters, or action filters, a custom binder may be overengineering. Use a custom binder when request-to-model translation itself is the core problem.


---
# Cookies in Web API
Cookies are small pieces of data that a server sends in an HTTP response, which the client (browser) stores and returns on subsequent requests

How Cookies Work
```text
Browser → POST /login { "username": "john", "password": "secret" }
Server → 200 OK + Set-Cookie: sessionId=abc123; HttpOnly; Secure
         
Browser → GET /api/profile (automatically includes Cookie: sessionId=abc123)
Server → 200 OK { "name": "John", "email": "john@email.com" }
```
Key Cookie Attributes
| Attribute | Purpose                                         | Security              |
| --------- | ----------------------------------------------- | --------------------- |
| HttpOnly  | Cannot be accessed by JavaScript (prevents XSS) | ✅ High                |
| Secure    | Only sent over HTTPS                            | ✅ High                |
| SameSite  | Controls cross-site request behavior            | ✅ High                |
| Expires   | When cookie expires (datetime)                  | Session vs persistent |
| Path      | Which URL paths can access the cookie           | Limited scope         |
| Domain    | Which domain can access the cookie              | Subdomain control     |

SameSite Values
| Value  | Behavior                                       | Use Case          |
| ------ | ---------------------------------------------- | ----------------- |
| Strict | Cookie never sent on cross-site requests       | Maximum security  |
| Lax    | Cookie sent on top-level navigations (default) | Balanced security |
| None   | Cookie sent on all requests (requires Secure)  | Cross-site APIs   |


Setting Cookies in Web API
ASP.NET Core (.NET 6+)
```csharp
// Set cookie in response
[HttpPost("login")]
public IActionResult Login(LoginModel model)
{
    var options = new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Lax,
        Expires = DateTime.UtcNow.AddHours(1)
    };
    
    Response.Cookies.Append("sessionId", "abc123", options);
    return Ok();
}
```

Reading Cookies in Web API
```csharp
// Get cookie from request
[HttpGet("profile")]
public IActionResult GetProfile()
{
    var sessionId = Request.Cookies["sessionId"];
    
    if (string.IsNullOrEmpty(sessionId))
        return Unauthorized();
    
    // Use session to get user data
    return Ok(new { Name = "John" });
}
```
Deleting Cookies
```csharp
[HttpPost("logout")]
public IActionResult Logout()
{
    Response.Cookies.Delete("sessionId");
    return Ok();
}
```
Security Best Practices
- Always use HttpOnly for authentication cookies (prevents JavaScript access)
- Always use Secure in production (HTTPS only)
- Use SameSite=Lax or Strict to prevent CSRF attacks
- Set short expiration for sensitive operations
- Never store sensitive data in cookies (they're visible to client


      HTTP/1.1 200 OK
      Set-Cookie: sessionId=abc123; Secure
      HTTP/1.1 200 OK
      Set-Cookie: sessionId=abc123; HttpOnly
      // With HttpOnly (protected)
      console.log(document.cookie);  // 👈 Cookie hidden! Output: "" (empty)

example

      HTTP/2 200 OK
      Set-Cookie: sessionId=abc123; HttpOnly; Secure; SameSite=Lax; Path=/; Expires=Wed, 03 Jun 2026 07:41:00 GMT

----------
<img width="1024" height="1536" alt="dqweqwr23eweqwr" src="https://github.com/user-attachments/assets/9883bfc0-133a-42c4-821f-566dd64b6043" />

# What is CORS?
    CORS (Cross-Origin Resource Sharing) is a browser security mechanism that restricts web pages from making requests to domains other than the one that served the page.

By default, browsers enforce the Same-Origin Policy - a website at example.com cannot make API calls to api.another-site.com without explicit permission

## Why CORS Exists
- CORS protects users from malicious sites:
- Prevents evil.com from reading your banking data at bank.com
- Prevents unauthorized cross-site data access
- Server must explicitly allow cross-origin requests via headers

## How to Fix CORS in Web API
⚠️ IMPORTANT: Fix CORS on Backend, NOT Frontend
The correct way to fix CORS is on the server side, not by changing frontend code.

### ASP.NET Core Web API
Add CORS Service in Program.cs
```
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMultipleOrigins", policy =>
    {
        policy.WithOrigins(
            "http://localhost:3000",
            "https://myapp.com",
            "https://www.myapp.com"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});
```
⚠️ Never use AllowAnyOrigin() in production!
        
        options.AddPolicy("AllowAll", policy =>
### Production CORS Headers (Specific Domain)
Request from Browser
       
        GET /api/users HTTP/1.1
        Host: api.yoursite.com
        Origin: https://xyz.com

Server Response Headers

        HTTP/1.1 200 OK
        Access-Control-Allow-Origin: https://xyz.com
        Access-Control-Allow-Methods: GET, POST, PUT, DELETE, OPTIONS
        Access-Control-Allow-Headers: Content-Type, Authorization
        Access-Control-Allow-Credentials: true
        Access-Control-Max-Age: 86400
        Vary: Origin
        Content-Type: application/json


    
-----------------------


# What is API Versioning?

    API versioning is the practice of assigning distinct identifiers to different iterations of an API so clients can target a specific version and continue working even as the API evolves.

Without versioning, every change you make is a potential breaking change for existing clients. With versioning, you can introduce v2 with new behavior while v1 continues to work exactly as before.

## API Versioning Strategies
1. URI Path Versioning (Most Popular)
Include version in the URL path:

        https://api.yoursite.com/api/v1/users
        https://api.yoursite.com/api/v2/users

2. Query Parameter Versioning  
Include version as query string:

        https://api.yoursite.com/api/users?api-version=1
        https://api.yoursite.com/api/users?api-version=2
  
3. Header Versioning
Include version in custom header:
        
        GET /api/users HTTP/1.1
        Host: api.yoursite.com
        Api-Version: 1

### How to Do API Versioning in ASP.NET Core Web API
Step 1: Install NuGet Package
       
        dotnet add package Microsoft.AspNetCore.Mvc.Versioning
Configure in Program.cs
```
// Add API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);  // Default v1
    options.AssumeDefaultVersionWhenUnspecified = true;  // Use v1 if not specified
    options.ReportApiVersions = true;  // Add "api-supported-versions" header
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),  // URL: /api/v1/users
        new QueryStringApiVersionReader()  // Query: ?api-version=1
    );
});
```
Create Versioned Controllers
```csharp
[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]  // Version 1
public class UsersControllerV1 : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(new List<string> { "John", "Jane" });
    }
}

[ApiController]
[Route("api/[controller]")]
[ApiVersion("2.0")]  // Version 2
[Route("api/v{version:apiVersion}/[controller]")]  // Include version in URL
public class UsersControllerV2 : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        // Different response structure
        return Ok(new { 
            Users = new List<string> { "John", "Jane" },
            TotalCount = 2
        });
    }
}

```
Alternative: Single Controller with Multiple Versions
```csharp
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class UsersController : ControllerBase
{
    [HttpGet]
    [MapToApiVersion("1.0")]
    public IActionResult GetUsersV1()
    {
        return Ok(new List<string> { "John", "Jane" });
    }

    [HttpGet]
    [MapToApiVersion("2.0")]
    public IActionResult GetUsersV2()
    {
        return Ok(new { 
            Users = new List<string> { "John", "Jane" },
            TotalCount = 2
        });
    }
}

```
### Error Handling

Error handling in a Web API is all about predictability. When something goes wrong, your API shouldn’t just crash or return a generic, scary "500 Internal Server Error" page. Instead, it should return a structured, meaningful response that helps the client understand what went wrong and how to fix it.

## The Global Error Handling Pattern (Middleware)
This ensures that any unhandled exception anywhere in your application is caught, logged, and formatted uniformly.

        public class GlobalExceptionHandler : IExceptionHandler

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();



## Using Proper HTTP Status Codes & Problem Details
To return standardized client-side errors (like 404 Not Found or 400 Bad Request), use the built-in Problem() or ValidationProblem() results provided by the ControllerBase class.

## Automatic Model Validation Errors (400 Bad Request)
ASP.NET Core automatically validates data annotations (like [Required] or [EmailAddress]) on your Request DTOs. If validation fails, it automatically breaks the request pipeline and returns a structured 400 Bad Request Problem Details JSON response.

---
# Logging in a Web API

Logging in a Web API is your system's black box recorder. When an application crashes, slows down, or behaves weirdly in production, logs are often your only way to figure out what happened.

## The Core Concept: Structured Logging
-Traditional logging just writes plain text to a file (e.g., "User 42 logged in at 10:00 AM"). If you have millions of logs, searching through plain text is a nightmare.

-Modern Web APIs use Structured Logging. Instead of a flat string, logs are treated as key-value pairs (usually serialized as JSON). This allows log aggregators to index the properties, letting you instantly search for logs where UserId == 42.

## Logging your Web API data to Azure Application Insights

Step 1: Create the Application Insights Resource in Azure
  
                Once deployed, open the resource and copy the Connection String from the top-right of the Overview dashboard.

Step 2: Install the NuGet Packag

                dotnet add package Microsoft.ApplicationInsights.AspNetCore

Step 3: Configure the Connection String

      Paste your Azure connection string safely inside your appsettings.json file.

Step 4: Enable Application Insights in Program.cs

```
// 🚀 Register Application Insights Telemetry
builder.Services.AddApplicationInsightsTelemetry(builder.Configuration);
```
Step 5: Start Logging

You don't need to learn a new syntax. Continue using the standard .NET ILogger pattern. The SDK intercepts these messages and sends them to the cloud automatically.

```
catch (Exception ex)
        {
            // This unhandled error automatically lands in App Insights 'exceptions' table
            _logger.LogError(ex, "Failed processing order for Customer: {CustomerId}", request.CustomerId);
            return StatusCode(500, "Processing failure.");
        }
```

# Controller class

In ASP.NET Core, a Controller is the backbone of your application's entry point. It is a class responsible for handling incoming HTTP requests, processing them (often by interacting with services or databases), and returning an HTTP response back to the client.
```
Historically (in older .NET Framework days), MVC and Web API used entirely different base classes (Controller vs ApiController). In modern ASP.NET Core, they have been unified into the same framework, but they are used differently based on what the client expects to receive.\
```

```ControllerBase``` is the parent. In ASP.NET Core, ControllerBase is the base class that sits at the very top of the hierarchy, and ```Controller``` inherits directly from it.

ControllerBas : ```Ok(), BadRequest(), NotFound(), CreatedAtAction(), Problem().```

Controller : ```View(), PartialView(), ViewBag, and ViewData.```

```
[ApiController]
[Route("api/[controller]")]
// Inheriting from 'ControllerBase' is optimized for pure data endpoints
public class UsersController : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        var activeUsers = _service.GetUsers();
        
        // Automatically serializes the list of users into a raw JSON array 
        // with a 200 OK status code.
        return Ok(activeUsers); 
    }
}
```

```
// Inheriting from 'Controller' gives access to the View() method
public class HomesController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var activeUsers = _service.GetUsers();
        
        // Looks for a file named Index.cshtml inside the Views/Home folder
        // Compiles the HTML with the user data and returns a web page.
        return View(activeUsers); 
    }
}
```

# Stateless API to Stateful

- Yes, you can convert a stateless API to a stateful one, but in the world of Web APIs, you usually want to avoid this unless you have a very specific use case.

= By default, HTTP is a stateless protocol. To make an API stateful, the server must remember who the client is and what they did in previous requests.

## Approach A : How to Convert a Stateless API to Stateful
Using Server-Side Sessions (The Traditional Way)
You can enable HTTP Sessions. The server stores data in its memory and hands a SessionID cookie to the client. On subsequent requests, the client sends the cookie back, and the server looks up their data.

## Approach B: Moving from HTTP to WebSockets (SignalR)

If you need true statefulness (like a live chat, a multiplayer game, or a real-time financial dashboard), standard HTTP endpoints aren't great. Instead, you convert the endpoint into a WebSocket connection using SignalR in .NET.

With WebSockets, the connection stays open indefinitely, and the server keeps a live, stateful track of that specific client connection

## Approach C: External State (The Hybrid Approach)
Instead of holding state in the Web API's application memory, you save the state to a fast, external database like Redis (an in-memory data structure store) or a traditional SQL database using a unique client token.

Why Making an API Stateful Can Be Dangerous
1. The Scaling Nightmare (The Biggest Issue)
Stateless: If your API gets hit with millions of requests, you can easily spin up 10 identical copies of your API server behind a load balancer. It doesn't matter which server handles a request because none of them hold internal memory.

Stateful: If Server A holds User 1's session data in its local memory, and the load balancer sends User 1's next request to Server B... Server B has no idea who they are. Your application breaks unless you implement complex "sticky sessions" or a centralized state cache (like Redis).


2. Memory Bloat
If you have 100,000 active users and you store shopping carts, user profiles, or multi-step form data in the server's RAM, your server will quickly run out of memory and cras


3. Server Restarts Lose Everything
If you store state in the server's local memory and deploy a code update (or the server crashes and restarts), every single active user loses their state and gets logged out or has their progress wiped.


# ASYNC in API

      async doesn’t make the database query faster, and it doesn’t stop the request from waiting. Instead, it changes what the server thread does while that waiting happens.

## Visualizing the Thread Architecture
    Your Web API has a limited pool of worker threads. When an API is synchronous, long-running I/O operations (like database queries, reading a file, or calling a third-party API) tie up those threads.
### Without Async (Synchronous Blocking)
Request 1 arrives $\rightarrow$ Thread A takes it $\rightarrow$ Thread A requests data from Database $\rightarrow$ Thread A freezes (Blocks).Request 2 arrives $\rightarrow$ Thread B takes it $\rightarrow$ Thread B requests data $\rightarrow$ Thread B freezes.If 200 people hit your API at the exact same millisecond, your server runs out of available threads. New users get a 503 Service Unavailable or a timeout error, even though your server's CPU usage is sitting at 1%!

### With Async (Non-Blocking)

Request 1 arrives $\rightarrow$ Thread A takes it $\rightarrow$ Thread A requests data from Database $\rightarrow$ Thread A yields and returns to the thread pool.Thread A is now free to handle Request 2, Request 3, or Request 40!When the database finishes processing Request 1, the server grabs whatever thread is currently free (it could be Thread A, Thread B, or Thread C) to package the data and send it back to the client.


    By using async/await, a server with only 20 threads can easily handle thousands of simultaneous users, because no thread is ever allowed to sit idle doing "nothing" while waiting for external data.
