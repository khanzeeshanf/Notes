# What is Azure App Configuration?
Azure App Configuration is a centralized service for managing application settings and feature flags across all your applications.

Think of it as a cloud-based key-value store where you store configuration data (settings, flags, features) instead of in code or local files.

`Key point: It's NOT for secrets — use Key Vault for secrets/passwords. App Configuration is for non-sensitive settings.`
<img width="1024" height="1536" alt="Azure App Configuration" src="https://github.com/user-attachments/assets/05b1eeff-9db1-482d-a5c5-89058b919862" />

## Is App Configuration Free?
No, it's not free, but it has a free tier for testing:

| Tier     | Cost                | Features                                                    |
| -------- | ------------------- | ----------------------------------------------------------- |
| Free     | Free (credit: $200) | Up to 10 KB storage, basic features               |
| Standard | ~$15/month          | Full features, auto-refresh, 250 KB storage  |
| Premium  | ~$90/month          | Higher scale, geo-replication, 10 MB storage                |


Free trial: You get $200 credit for first 30 days (can use for App Configuration)

For production: Standard tier (~$15/month) is cost-effective for most apps.


## Why Do We Use App Configuration?

| Problem                 | Solution with App Configuration                                     |
| ----------------------- | ------------------------------------------------------------------- |
| Settings in code        | Centralize in cloud, no code changes needed                         |
| Multiple environments   | Same code, different config per environment (dev/test/prod)         |
| Hard to update settings | Update in portal → auto-refresh apps (no rebuild) |
| Feature flags scattered | Dedicated UI for feature flag management          |
| Version control issues  | Point-in-time replay of settings                    |

Key Features of App Configuration

| Feature               | What It Does                                                      |
| --------------------- | ----------------------------------------------------------------- |
| Key-value store       | Store settings as key=value pairs          |
| Feature flags         | Enable/disable features dynamically              |
| Auto-refresh          | Apps update settings automatically when changed  |
| Multi-tenancy         | Support multiple apps, environments, customers  |
| Point-in-time replay  | Rollback to previous config version                |
| Key Vault integration | Reference Key Vault secrets                      |
| Templated settings    | Copy settings across environments with templates  |
| ACL (Access Control)  | Set permissions per setting                        |
| REST API              | Access settings via API (no SDK needed)                    |


## Feature Flag Feature — What Is It?
Feature Flag = On/Off Switch for Code like IXP
A feature flag is a binary variable (true/false or on/off) that controls whether a code block runs

```
// Feature flag is REMOVED from code, stored in App Config
if (featureManager.IsEnabled("NewUIFeature")) {
    ShowNewUI();
}
```
Feature Flag Components
| Component       | Role                                                                  |
| --------------- | --------------------------------------------------------------------- |
| Feature Flag    | Binary state (on/off) + associated code block          |
| Feature Manager | Handles flag lifecycle, caching, updates              |
| Filter          | Rule for evaluating flag state (e.g., audience, time)  |

## App Configuration + Key Vault Integration 
Why
| Service           | Purpose                                                |
| ----------------- | ------------------------------------------------------ |
| App Configuration | Non-sensitive settings (feature flags, configs, DSN)   |
| Key Vault         | Secrets (passwords, API keys, certs)                   |
| Integration       | App Config references Key Vault secrets (one API call) |


` App Configuration can reference Key Vault secrets directly. Your app calls App Configuration API and gets both settings AND secrets in one place`

┌────────────────────────────────────────────────────────────--┐
│  CORRECT CHAIN (Your Understanding + Fix)                    │
├────────────────────────────────────────────────────────────--┤
│                                                               │
│  YOUR CODE:                                                   │
│  _config.GetConnectionString("DBConnectionString")           │
│  └── Key in your code = "DBConnectionString"                  │
│                                                               │
│  APP CONFIGURATION:                                           │
│  Key: DBConnectionString                                        │
│  Value: @Microsoft.KeyVault(SecretName=SQL-ConnectionString)  │
│  └── Key in App Config = "DBConnectionString" (matches code)  │
│  └── Secret Name in Key Vault = "SQL-ConnectionString"        │
│                                                               │
│  KEY VAULT:                                                   │
│  Secret Name: SQL-ConnectionString                             │
│  Secret Value: "Server=myserver.database.windows.net..."      │
│  └── Secret Name = "SQL-ConnectionString"                      │
│  └── Actual Value = "Server=myserver..." (THE CONNECTION STRING)│
│                                                               │
└────────────────────────────────────────────────────────────--┘

C# exaample
add package
```
dotnet add package Microsoft.Azure.AppConfiguration.AspNetCore
dotnet add package Azure.Identity
```

add connection string
```
dotnet user-secrets init
dotnet user-secrets set Endpoints:AppConfiguration "<your-App-Configuration-endpoint>"
```

add in Program.cs
```
var builder = WebApplication.CreateBuilder(args); 

// Retrieve the endpoint
string endpoint = builder.Configuration.GetValue<string>("Endpoints:AppConfiguration")
    ?? throw new InvalidOperationException("The setting `Endpoints:AppConfiguration` was not found.");

// Load configuration from Azure App Configuration 
builder.Configuration.AddAzureAppConfiguration(options =>
{
    options.Connect(new Uri(endpoint), new DefaultAzureCredential());
});

// The rest of existing code in program.cs
// ... ...
```

Add a Settings.cs file at the root of your project directory. It defines a strongly typed Settings class for the configuration you're going to use. Replace the namespace with the name of your project.

```
namespace TestAppConfig
{
    public class Settings
    {
        public string BackgroundColor { get; set; }
        public long FontSize { get; set; }
        public string FontColor { get; set; }
        public string Message { get; set; }
    }
}
```

Bind the TestApp:Settings 

```
using TestAppConfig;

// Existing code in Program.cs
// ... ...

builder.Services.AddRazorPages();

// Bind configuration "TestApp:Settings" section to the Settings object
builder.Services.Configure<Settings>(builder.Configuration.GetSection("TestApp:Settings"));

var app = builder.Build();

// The rest of existing code in program.cs
// ... ...

```

in modeld
```
public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    public Settings Settings { get; }

    public IndexModel(IOptionsSnapshot<Settings> options, ILogger<IndexModel> logger)
    {
        Settings = options.Value;
        _logger = logger;
    }
}
```
