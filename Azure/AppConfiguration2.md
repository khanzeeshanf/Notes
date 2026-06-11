# Azure App Configuration & Feature Management

## Introduction

Azure App Configuration is a service designed for the **centralization of application configuration** and **feature management**. Whether you are developing desktop applications or web applications, this service provides a central place to manage all application settings and feature flags.

---

## Core Concepts & How It Works

### Feature Flags

A feature flag allows you to enable or disable features on demand when rolling out new functionality in production.

* **Traffic Redirection:** You can redirect a percentage of traffic so that only a part of your application traffic gets the features enabled while still maintaining an on/off switch.
* **No Rebuilds:** Azure App Configuration allows you to implement these flags without needing to rebuild or redeploy your code.

### Centralization vs. Traditional Local Configuration

In a classical web development scenario, you move JSON configuration files to `appsettings.json`. While this separates code from environment configuration, scaling to multiple app services or Azure Functions creates challenges.

* **The Problem:** If multiple services share a resource setting (like a SQL connection string or storage keys) and that setting changes, you must update every single service individually and plan for downtime.
* **The Solution:** Azure App Configuration acts as a centralized repository. All applications connect to this single service to pull their configuration. When a change is made in App Configuration, all applications grab the updated setting from that single place.

```
[ Traditional Approach ]
App Service 1 ──> Local appsettings.json (SQL Conn String)
App Service 2 ──> Local appsettings.json (SQL Conn String)
Function App  ──> Local Local Settings   (SQL Conn String)
*Requires manual updates across all instances if connection string changes.

[ Centralized Approach with Azure App Configuration ]
App Service 1 ──┐
App Service 2 ──┼─> [ Azure App Configuration ] ──> (Single SQL Conn String)
Function App  ──┘
*Change once in Azure App Configuration, and all services retrieve the updated value.

```
<img width="1346" height="702" alt="image" src="https://github.com/user-attachments/assets/87e660ae-51f6-4f4b-b046-57ad90016bec" />

### Integration with Azure Key Vault

If you need to store highly sensitive information, the recommended pattern is to use **both** Azure App Configuration and Azure Key Vault.

* App Configuration features a specific integration with Key Vault.
* Highly sensitive information remains securely stored within Key Vault.
* App Configuration stores only the **references (URLs)** to the Key Vault secrets.
* The application connects to App Configuration, picks up the URL for the Key Vault secret, and resolves it directly from Key Vault.

### Event Integration via Azure Event Grid

Azure App Configuration integrates with Azure Event Grid to build reactive applications.

* When a configuration change occurs, all subscribed applications are instantly notified via Event Grid events.
* Applications can immediately act on this information and refresh settings without failing or requiring a manual restart.

---

## Key Benefits & Scenarios

### Typical Scenarios

* Web development (Microservices, Serverless, Event-driven applications).
* Integration with Continuous Deployment (CD) pipelines.

### Key Features

* **Quick Setup:** Can be running and integrated into an application within five minutes.
* **Labels:** Tag configuration entries with labels for logical separation (e.g., separating environments like `Development` or `Production`).
* **History & Comparison:** Review settings over time, utilize a feature management UI, and compare configurations across different services.
* **Security:** Supports Managed Identities, data encryption at rest and in transit, and Azure Key Vault references.

---

## Azure Portal Walkthrough

### 1. Provisioning the Service

1. Open the Azure Portal, click **Create a resource**, and search for **App Configuration**.
2. Click **Create** and configure the following parameters:
* **Resource Name:** Must be unique (e.g., `am-demo-01`) as it forms the public endpoint URL (`https://<name>.azconfig.io`).
* **Subscription:** Select your target subscription.
* **Resource Group:** Select an existing group or create a new one.
* **Location:** Select your region (e.g., West Europe).
* **Pricing Tier:** Select the Free tier (for testing) or Standard tier.


3. Click **Create**. Provisioning completes in approximately 30 seconds.

### 2. Managing Key-Values

Navigate to the **Configuration Explorer** blade and click **Create**:

* **Key-Value:** Stores standard settings directly inside App Configuration.
* *Example:* Key: `demo`, Value: `123`.
* Keys are hidden in the UI by default for presentation purposes but can be viewed using the **Show values** button or modified via **Edit**.
* **Duplicate Keys & Labels:** You can create multiple entries with the identical key name if they have different labels (e.g., Key: `demo`, Value: `1234`, Label: `development`). You can then filter keys by label at the top of the explorer.


* **Key Vault Reference:** Holds only the URI address pointing to a secret stored inside an Azure Key Vault.

### 3. Managing Feature Flags

Navigate to the **Feature Manager** blade and click **Add**:

* Define a **Feature flag name** (e.g., `demo-flag`) and an optional label.
* You can turn the state **On** or **Off** directly from the UI toggles.
* **Filters:** You can apply targeting filters, such as a **Percentage filter** (e.g., ensuring only 50% of users see the feature).
* *Note:* Feature flags are stored as specialized JSON keys within the Configuration Explorer, which are automatically parsed by the Azure App Configuration SDKs.

### 4. Operations Tools

* **History:** Restore previous configurations from historical states.
* **Compare:** Compare configuration values across different App Configuration instances.
* **Import/Export:** Migrate configurations to or from App Services, or export them into local configuration formats like JSON files.

---

## Development Demos (.NET Core)

### Demo 1: .NET Core Console Application

#### Prerequisites & Portal Setup

1. In the Azure Portal under your App Configuration instance, go to **Configuration Explorer** -> **Create** -> **Key-Value**.
2. Set Key to `TestApp:Settings:Message` and Value to your custom string.
3. Navigate to **Access Keys** under the settings blade. Click **Show values** and copy the **Primary Connection String**.

#### Step 1: Create Project & Add Packages

Initialize a standard console application and install the required Microsoft Extension package:

```bash
dotnet new console
dotnet add package Microsoft.Extensions.Configuration.AzureAppConfiguration
dotnet restore

```

#### Step 2: Set Environment Variable

Set the connection string as an environment variable in your terminal session.

**PowerShell:**

```powershell
$Env:ConnectionString = "Endpoint=https://am-demo-01.azconfig.io;Id=...;Secret=..."

```

**macOS/Linux CLI:**

```bash
export ConnectionString="Endpoint=https://am-demo-01.azconfig.io;Id=...;Secret=..."

```

#### Step 3: Implement Code (`Program.cs`)

Add the necessary `using` directives and replace the main entry point to build the configuration provider:

```csharp
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;

namespace AppConfigConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            // Retrieve the connection string from the environment variable
            string connectionString = Environment.GetEnvironmentVariable("ConnectionString");

            // Build configuration by connecting to Azure App Configuration
            var builder = new ConfigurationBuilder();
            builder.AddAzureAppConfiguration(connectionString);
            var config = builder.Build();

            // Read the central setting; fallback to 'Hello World' if null
            string message = config["TestApp:Settings:Message"] ?? "Hello World";
            
            Console.WriteLine(message);
        }
    }
}

```

Run the application using `dotnet build` followed by `dotnet run` to see the message pulled down from Azure.

---

### Demo 2: ASP.NET Core MVC Web Application

#### Step 1: Add Configuration Keys in Portal

Create the following key-value pairs in your Azure App Configuration instance:

* `TestApp:Settings:FontColor` = `black`
* `TestApp:Settings:FontSize` = `24`
* `TestApp:Settings:BackgroundColor` = `white`
* `TestApp:Settings:Message` = `Data from Azure App Configuration`

#### Step 2: Create Web Project & Manage Secrets

Initialize an MVC application, add the App Configuration package, and use `.NET User Secrets` to securely store your local development credentials.

```bash
dotnet new mvc
dotnet add package Microsoft.Extensions.Configuration.AzureAppConfiguration
dotnet restore

```

Open your `.csproj` project file and add a `UserSecretsId` within the main `<PropertyGroup>`:

```xml
<PropertyGroup>
  <TargetFramework>netcoreapp3.1</TargetFramework>
  <UserSecretsId>Custom-Randomized-Guid-String-Here</UserSecretsId>
</PropertyGroup>

```

Save the file, then configure the secret connection string via the command line:

```bash
dotnet user-secrets set ConnectionString "Endpoint=https://am-demo-01.azconfig.io;Id=...;Secret=..."

```

#### Step 3: Configure Application Bootstrap (`Program.cs`)

Modify the web host builder to include Azure App Configuration during the host initialization phase:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

namespace AppConfigMvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    // Build temporary configuration to fetch user secrets
                    var settings = config.Build();
                    string connString = settings["ConnectionString"];
                    
                    // Add Azure App Configuration provider
                    config.AddAzureAppConfiguration(connString);
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}

```

#### Step 4: Inject Configuration into Views (`Views/Home/Index.cshtml`)

Inject the configuration service directly into your Razor view to style elements dynamically based on Azure settings:

```html
@using Microsoft.Extensions.Configuration
@inject IConfiguration Configuration

@{
    ViewData["Title"] = "Home Page";
    
    // Retrieve values from the centralized configuration service
    string bgColor = Configuration["TestApp:Settings:BackgroundColor"];
    string fontColor = Configuration["TestApp:Settings:FontColor"];
    string fontSize = Configuration["TestApp:Settings:FontSize"];
    string message = Configuration["TestApp:Settings:Message"];
}

<div style="background-color: @bgColor; color: @fontColor; font-size: @fontSize px; height: 100vh; padding: 20px;">
    <h1>@message</h1>
</div>

```

#### Step 5: Clean Layout Template (`Views/Shared/_Layout.cshtml`)

To ensure standard styles don't conflict with your dynamic demo styles, simplify your application layout wrapper to output only the required view contents:

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"]</title>
</head>
<body>
    <main role="main">
        @RenderBody()
    </main>
</body>
</html>

```

#### Step 6: Testing Configuration Behavior

1. Execute `dotnet run` and view the page on `localhost`. The styles (white background, black text, 24px font) match the cloud configuration.
2. Go to the Azure Portal, click **Edit** on your keys, change `BackgroundColor` to `blue`, `FontSize` to `36`, and `FontColor` to `white`.
3. Refreshing the browser **will not** instantly show changes because configuration providers load values into memory during application initialization.
4. Restart your web server (`Ctrl+C` then `dotnet run`) and refresh the browser to load the updated values from Azure.

> [!TIP]
> To update values dynamically without restarting, you can implement dynamic refresh intervals and configuration caching strategies via the SDK, or use event-driven architectures.

---

## Demo 3: Reactive Updates Using Azure Event Grid & Logic Apps

To establish a reactive pipeline where configuration changes instantly broadcast updates without polling overloads, you can use **Azure Event Grid**.

### Step 1: Verify Subscription Resource Provider

1. In the Azure Portal, navigate to your **Subscriptions** blade.
2. Select your active subscription and scroll down to **Resource providers**.
3. Search for `Microsoft.EventGrid`.
4. Ensure the status is marked as **Registered**. If not, select it and click **Register** (otherwise events will fail to trigger without returning errors).

### Step 2: Create an Azure Logic App

1. Search for **Logic Apps** in the Azure portal and click **Create**.
2. Select your Resource Group, provide a name (e.g., `appconfig-event`), select your region, and choose **Review and Create**.
3. Once deployed, open the **Logic App Designer** and choose **Blank Logic App**.

### Step 3: Configure the Event Grid Trigger

1. Search for the **Azure Event Grid** connector and select the trigger: **When a resource event occurs**.
2. Sign in with your Azure identity account credentials.
3. Configure the trigger properties:
* **Subscription:** Select your subscription.
* **Resource Type:** `Microsoft.AppConfiguration.configurationStores`
* **Resource Name:** Select your instance (e.g., `am-demo-01`).
* **Event Type Item - 1:** `Microsoft.AppConfiguration.KeyValueModified` (You can also track `KeyValueDeleted`).


4. Click **Save**.

### Step 4: Execute and Test the Pipeline

1. Open your App Configuration's **Configuration Explorer** in a separate browser tab or window.
2. Edit an existing property (e.g., changing `BackgroundColor` from `blue` to `red`) and click **Apply**.
3. Return to your Logic App overview run history page and click **Refresh**.
4. An execution record will appear within milliseconds of saving the configuration.
5. Expand the run tracking steps to inspect the JSON payload schema sent by Event Grid. It contains key metadata including:
* `eventType`: `Microsoft.AppConfiguration.KeyValueModified`
* `subject`: The specific identifier uri pointing to the key changed.
* `data`: Contextual properties tracking what changed.



Applications can subscribe to these Event Grid endpoints to instantly fetch updated configuration models when modifications are detected.
