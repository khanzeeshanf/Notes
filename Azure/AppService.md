

### Overview of Azure App Service
*Azure App Service* is a fully managed platform-as-a-service (PaaS) designed for hosting web applications, mobile backends, REST APIs, and Azure functions. It allows developers to focus on writing code while delegating infrastructure management—such as OS updates, security patching, and resource scaling—to *Azure*.
<img width="1024" height="1536" alt="Azure App Service" src="https://github.com/user-attachments/assets/42e3cd9d-4974-4abc-b881-0e85611b4159" />

### Core Concepts
* **App Service Plan:** This represents the underlying infrastructure for your application. It defines the operating system, region, instance size, and pricing tier (SKU).
* **Pricing Tiers:**
    * **Shared (Free/Shared):** Best for low-traffic or testing scenarios.
    * **Dedicated (Basic/Standard/Premium):** Offers more CPU, memory, and advanced features like auto-scaling and staging slots.
    * **Isolated:** Provides maximum security and performance in a private environment.
* **Scaling:**
    * **Vertical Scaling:** Increasing hardware capacity (CPU, memory, storage) for existing instances.
    * **Horizontal Scaling:** Adding more virtual machine instances to handle increased traffic.

### Key Benefits
* **High Availability:** Offers a 99.95% Service Level Agreement (SLA).
* **Deployment Flexibility:** Supports numerous languages, including *.NET/C#*, *PHP*, *Java*, *Ruby*, *Node.js*, and *Python*.
* **Built-in Security:** Integrated authentication and authorization (e.g., *Azure AD*, *Google*, *Facebook*).
* **CI/CD Integration:** Seamless connectivity with *Azure DevOps*, *GitHub*, and *Docker Hub*.
* **Zero Downtime:** Supports rapid releases and staging slots to test code before pushing to production.

### Deployment Methods
1. **Visual Studio:** Allows direct publishing of local code to *Azure* by creating a publish profile that points to your web application resource.
2. **Deployment Center:** A portal-based tool that links your *Azure* resource directly to a source control repository (like *Azure Repos*), automating the build and deployment process whenever changes are pushed.
3. **Azure DevOps CI/CD Pipelines:**
    * **Build Pipeline:** Triggers upon pushing code to the main branch. It handles NuGet restoration, code compilation, and artifact publication.
    * **Release Pipeline:** Automatically consumes artifacts from the build pipeline to deploy the application to the production web app, ensuring a fully automated, professional deployment cycle.


`Creating an **Azure App Service** web application is a straightforward process managed via the *Azure Portal*. Below are the key steps and details :`

### 1. Initial Setup in Azure Portal 
* **Navigate to Create a Resource:** Log in to [portal.azure.com](https://portal.azure.com) and search for **"Web App"** or select **App Services** to create a new resource.
* **Configuration:** 
    * **Subscription & Resource Group:** Select your active subscription and an existing resource group or create a new one.
    * **App Name:** Provide a unique name for your application. This becomes part of your URL (e.g., `yourappname.azurewebsites.net`).
    * **Publish & Runtime Stack:** Choose **"Code"** as the publish type and select your environment (e.g., **.NET 6**).
    * **Region:** Select the region closest to your location for better performance.

### 2. Choosing the Pricing Tier 
* It is critical to select the appropriate **App Service Plan** (SKU). 
* By default, *Azure* may suggest a paid tier. If you are experimenting or testing, look under the **"Dev/Test"** tab to select the **"Shared" (Free)** tier, which provides a free compute allowance.

### 3. Verification
* After the deployment process completes (which takes a few minutes), you can click **"Go to resource"** to view your app’s dashboard. *Azure* will automatically deploy a default placeholder website to confirm the service is live.

### Why use an App Service Plan?
As explained at , the **App Service Plan** is the foundational unit that defines:
* **Operating System & Region:** Where and how your code runs.
* **Instance Size:** Whether you have small, medium, or large compute resources.
* **Scaling:** Whether you can use auto-scaling (vertical or horizontal) to handle traffic spikes.

Once created, you can deploy your code using various methods, including **Visual Studio** , the **Deployment Center** , or **Azure DevOps CI/CD Pipelines** .

The video demonstrates three distinct methods for deploying a web application to an Azure App Service. Each method offers different levels of automation and control, allowing you to choose the workflow that best fits your development cycle.

### 1. Direct Publishing via Visual Studio
This method is the most straightforward and is ideal for quick testing or manual updates directly from your development environment.
* **Process:** You right-click your project within Visual Studio and select the "Publish" option.
* **Configuration:** The wizard allows you to target your specific Azure App Service. It automatically creates a "publish profile" that contains the necessary credentials and configuration details to connect to your Azure resource.
* **Execution:** Once the profile is set up, you simply click the "Publish" button. Visual Studio builds the application locally and pushes the compiled artifacts directly to the Azure production environment.

### 2. Deployment Center
This approach introduces a level of automation by linking your Azure web app directly to a source control repository (such as Azure Repos).
* **Setup:** Within the Azure Portal, you navigate to the "Deployment Center" for your web app.
* **Integration:** You select your repository and the specific branch you wish to track. 
* **Automation:** Once connected, any code pushed to the specified branch in your repository is automatically picked up by the Deployment Center. It triggers a deployment process, pulling the new code and updating the live site. This is an excellent middle-ground for developers who want a seamless, automated update path without setting up a full CI/CD pipeline.

### 3. Azure DevOps CI/CD Pipelines
This is the most robust and professional method, providing full control over the build and release lifecycle. It requires the Deployment Center to be disconnected to prevent conflicts.
* **Build Pipeline:** This pipeline defines the "Build" stage. It is triggered by a commit to your main branch and performs tasks like restoring NuGet dependencies, compiling the code, and publishing the output as a set of artifacts.
* **Release Pipeline:** This pipeline takes the artifacts produced by the build pipeline and defines the "Release" stage. It handles the deployment logic to your Azure App Service. 
* **CI/CD Integration:** By configuring the release pipeline to trigger automatically whenever a new build is completed, you establish a true Continuous Integration and Continuous Deployment flow. This ensures that every update is tested, packaged, and released to production with zero downtime, making it the preferred method for production-grade applications.

[Resource 1](https://www.youtube.com/watch?v=5jOvVY1G62U) 



## host web app and Azure Function in the same App Service

There are two different ideas here that interviewers expect you to differentiate:

- Same App Service Plan (shared compute)

- Same App Service “app” (same site / code base)

## 1. Same App Service Plan (recommended)
You can absolutely run:

- A Web App (ASP.NET Core, Node, etc.)

- One or more Function Apps

- all on the same App Service Plan, so they share the same underlying VM pool and cost.

Key points:

You create a Web App and a Function App separately but pick the same App Service Plan during creation.

Billing is at plan level; adding more apps on the same plan does not increase cost, but they share CPU/RAM and scale together.

If you scale the plan out (say from 2 to 4 instances), both the Web App and Function App scale to 4 instances.

This is usually the design you should mention in interviews when they say “single App Service environment” or “same App Service plan”.

## 2. Same “App” (same site) – when is it possible?
This depends on the Functions hosting model and runtime:

On App Service plan hosting, an Azure Functions app is technically an App Service type under the hood and shares the same model.

However, the recommended pattern is still: one logical Function App, one logical Web App, even if they share the same plan.

Mixing a classic Web App and a Function App in the exact same “site” is not the standard path and is not what official docs promote; you instead deploy both projects into separate App Service resources on the same plan.

<img width="1024" height="1536" alt="Azure App Service 2" src="https://github.com/user-attachments/assets/912f95ea-e2e3-42f5-a0cb-84cf592b1126" />

App Service vs App Service Plan (and billing/scale)

# App Service (Web App/Function App)

A specific application definition: code + runtime + configuration + host name (like myapp.azurewebsites.net).

You can have many apps in a subscription; each must run inside a plan.

# App Service Plan

The compute container (VMs) that runs one or more apps: size (SKU), region, OS, instance count, and features.

When you scale the plan to N instances, every app in that plan runs on those N instances.

# Billing & scale tied to the plan

You pay for the App Service Plan (the reserved VMs), not per app; 10 apps on one P1v3 plan cost the same as 1 app, but share CPU/RAM.

Scaling is at plan level: when autoscale increases instances from 2 → 4, all apps and slots in that plan run on 4 instances.

“Pausing” or stopping one app does not stop billing; only changing the plan tier (e.g., to Free) or deleting the plan stops compute cost.

### Interview sound-bite:

> “An App Service is the app; an App Service Plan is the compute. You pay and scale at the plan level, and every app in that plan shares those resources.”

---

# Multi-tenant vs ASE vs AKS for microservices

## Multi-tenant App Service (default)

- Your app runs on shared infrastructure with other tenants; isolation is logical, not network-level.
- Cheaper and simpler; integrates with VNet using regional VNet integration and private endpoints for private access to the app.
- Good for most web APIs and moderate scale SaaS.

## App Service Environment (ASE v3, single-tenant)

- Dedicated, fully isolated deployment of App Service into your VNet; you control inbound/outbound networking.
- Designed for high scale and strict network isolation/compliance (e.g., no public internet, only internal load balancers).
- Higher cost and more complex networking, but gives you “PaaS inside your VNet”.

## When choose AKS instead of App Service for microservices?

### Choose App Service for microservices when:

- Simple HTTP APIs or background jobs, not heavy custom runtime/daemon patterns.
- You want PaaS with minimal infra management (no pods/nodes), and straightforward autoscale.

### Choose AKS when:

- Many small services with complex communication, sidecars, service mesh, gRPC, custom protocols, or stateful workloads.
- Need fine-grained control: pod autoscaling, custom scheduling, node pools, GPU/spot nodes, or hybrid with on-prem via Kubernetes tooling.
- Multi-tenant with strong pod-level isolation, or you already have Kubernetes platform/DevOps expertise.

### Interview answer pattern:

> “Default: multi-tenant App Service.  
> Need network-isolated PaaS in VNet at large scale: ASE.  
> Highly containerized microservices with complex networking and infra needs: AKS.”

---

# Deployment slots: blue-green, settings, swap with preview, warm-up, failures

## Deployment slots basics

A slot is a live copy of your app with its own hostname and config (e.g., myapp-staging.azurewebsites.net).

Production is one slot; you can add staging, testing, etc., on supported SKUs.

## Blue-green deployment with slots

- “Blue” = current prod, “Green” = new version in staging.
- Deploy to staging, test there, then swap staging ↔ production so the new version becomes live instantly, with near zero downtime and easy rollback.

## Slot settings

- Some app settings/connection strings can be marked as “slot settings” so they stay with the slot (e.g., test DB in staging).
- Non-slot settings move with the app during swap (e.g., feature flags that you want to switch).

## Swap with preview and warm-up

### Swap with preview = two-phase swap:

- Phase 1: content/config is applied to target, app warm-up happens (requests, health checks).
- Phase 2: after validation, you complete the swap; DNS mapping flips quickly.

### Warm-up:

Ensure your app initializes caches, JIT, EF migrations, etc., before receiving real traffic, which reduces cold start for new version.

## Common swap failures

- Misconfigured slot settings: wrong DB connection moves to production or does not move as expected.
- Sticky resources per instance (in-memory cache, session affinity) causing inconsistent behavior after swap.
- App failing warm-up (startup errors, health probes failing), so swap remains pending or is aborted.

---

# Scale up vs scale out, autoscale, per-app limits

## Scale up (vertical)

- Change the SKU of the plan (e.g., S1 → P1v3) to get more CPU/RAM per instance and additional features.
- Good when a single instance is CPU/memory bound or you need features like more slots, VNet integration, or backup.

## Scale out (horizontal)

- Change instance count (manual or autoscale) from, say, 2 → 8 instances.
- Handles more concurrent requests by processing them on multiple instances in parallel.

## Autoscale rules

- Rules based on metrics like CPU %, memory, HTTP queue length, custom metrics, or schedule-based scaling.
- Example: if average CPU > 70% for 10 minutes, scale out; if < 40% for 30 minutes, scale in.
- Autoscale applies at App Service Plan level, so all apps in that plan follow the same scale.

## Per-app limits

- Internally, each app can influence plan usage; heavy app may starve others.
- Some SKUs expose per-app limits (e.g., max concurrent requests) or you manage it with quotas, separate plans, or rate limiting at gateway.

---

# Cold start, always-on, idle shutdown, “slow every morning”

## Cold start (mainly Functions/consumption, but pattern matters)

App or function is unloaded when idle; first request after idle has added delay due to loading runtime, JIT, etc.

## Always-on

Keeps the app loaded by pinging it periodically so worker process does not unload.

Recommended for web apps and Functions on App Service plans to avoid cold start and “first request is slow” behavior.

## Idle shutdown

On non-always-on apps, if no requests arrive for some time, worker process can be recycled to free resources, causing cold start on next request.

## Slow startup every morning scenario

Common interview scenario: app slow only on first runs in morning.

### Explanation:

App has gone idle or recycled overnight; first request triggers warm-up (loading assemblies, caches, DB connections).

### Fix:

- Enable Always-On
- Add warm-up endpoint
- Schedule pings
- Optimize startup code

---

# Handling traffic spikes: connections, concurrency, queues, caching

## Connection limits & concurrency

Every plan SKU has practical limits on concurrent connections and throughput per instance.

If you exceed capacity, you see timeouts, 503s, high CPU; scaling out or up, and optimizing app concurrency, is necessary.

## Queues for buffering work

Offload long-running / CPU-heavy processing to background workers via Service Bus or Storage Queues.

Web App quickly enqueues a message and returns 202/200; Functions or worker roles process queue messages asynchronously.

## Caching with Redis

Use Azure Cache for Redis to store session data, hot reference data, and results of expensive calls.

Reduces load on databases and downstream APIs during spikes and improves p99 latency.

### Interview pattern:

> “For spikes, scale out, use queues for async work, and Redis for caching; keep web tier thin and fast.”

---

# Networking: VNet integration, private endpoints, restrict public access

## VNet integration

Outbound connectivity from App Service into your VNet to reach private resources (SQL, Redis, APIs).

“Regional VNet integration” uses a delegated subnet in same region; traffic to RFC1918 ranges routes via this integration.

## Private endpoints

Inbound private access: create a private endpoint for your app in a VNet, so clients in the VNet hit a private IP rather than the public one.

Can combine with disabling public network access to fully restrict to internal networks.

## Restricting public access

- IP restrictions on the app to allow only specific IPs/ranges.
- Or use private endpoint + “Public network access: disabled” for strong isolation (commonly with ASE).

---

# IP restrictions, service endpoints vs private endpoints, outbound IPs & NAT

## IP restrictions

Per-app allow/deny list of client IPs; useful for intranet apps or limiting admin endpoints.

## Service endpoints vs private endpoints

### Service endpoints:

Secure traffic from a VNet to PaaS services over Microsoft backbone but still use public IPs of PaaS; less isolation.

### Private endpoints:

Map a PaaS resource to a private IP in your VNet; traffic stays on private IPs and can fully disable public exposure.

## Outbound IPs & NAT Gateway

Each App Service has a set of outbound IPs (documented in portal) used when calling external services.

Outbound IPs may change on some operations (like moving plans/regions); if a partner whitelists IPs, this can be painful.

### To fix outbound IP stability:

Integrate plan subnet with a NAT Gateway; all outbound traffic appears as the NAT public IP(s).

---

# Managed identity, Key Vault, app config, no secrets in code

## Managed identity

System-assigned or user-assigned identity that your app uses to authenticate to Azure resources without client secrets.

Used to authenticate to Key Vault, Storage, SQL, Service Bus, etc., via Azure AD.

## Secret management

Store secrets/connection strings in Azure Key Vault, not in appsettings.json or portal config.

App config or environment variables hold references (e.g., Key Vault references) rather than raw secrets.

## Connection strings

Put DB connection strings in App Service connection strings section or Key Vault; use managed identity for Azure SQL instead of username/password where possible.

### Interview phrase:

> “Use managed identities + Key Vault; no credentials in code or config. Rotate centrally without redeploying the app.”

---

# HTTPS, custom domains, SSL/TLS & rotation

## HTTPS & custom domains

Bind custom domain (e.g., api.mycorp.com) to your app using CNAME or A records.

Configure HTTPS bindings; Free App Service Managed Certificates or bring your own cert.

## Cert management & rotation

- App Service Managed Certificates auto-renew but have limitations (no wildcards, some scenarios unsupported).
- For enterprise, store certs in Key Vault, use automation (e.g., Azure DevOps or scripts) to update the binding regularly.

### Rotate without downtime

Upload new cert, bind it, verify it, then remove old cert after a grace period or using slots.

---

# Application Insights: tracing, dependencies, sampling, KQL

## Core capabilities

App Insights is the APM tool for App Service: requests, dependencies (SQL/HTTP), exceptions, custom events, and metrics.

Enables end-to-end distributed tracing across services using correlation IDs.

## Distributed tracing & dependency tracking

- Each incoming request becomes a “request telemetry”.
- Downstream calls to DB/HTTP show up as “dependencies” with timing and status.

Application Map visualizes services and dependencies with failure and latency hotspots.

## Sampling

Sampling reduces volume and cost by only sending a percentage of telemetry (e.g., 10%).

For high-traffic workloads, sampling is critical to control ingestion cost while keeping patterns visible.

## KQL basics

Data is queried with Kusto Query Language; key tables:

- requests
- dependencies
- exceptions
- traces

### Example patterns:

- Slowest requests in last hour.
- Top failing endpoints and error codes.
- All telemetry for a single operation ID to debug a specific trace.
