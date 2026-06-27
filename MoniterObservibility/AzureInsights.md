# Azure Application Insights - Detailed Study Notes

---

# Azure Application Insights
<img width="1024" height="1536" alt="azureinsite" src="https://github.com/user-attachments/assets/59dbdd4d-8d5a-4579-b952-7c64b9900d5f" />

## Definition

**Azure Application Insights** is an **Application Performance Management (APM)** service in Azure used to monitor applications, collect telemetry, detect failures, analyze performance, and troubleshoot distributed applications.

It is one of the core monitoring services inside **Azure Monitor**.

> **Application Insights = Monitoring + Logging + Telemetry + Performance Analysis + User Analytics**

---

# Relationship with Azure Monitor

```
Azure Monitor
│
├── Application Insights
│      ├── Application Monitoring
│      ├── Performance Monitoring
│      ├── Exception Tracking
│      ├── User Analytics
│      └── Distributed Tracing
│
└── Log Analytics
        ├── Kusto Queries
        ├── Log Storage
        └── Dashboards
```

Application Insights is **not a standalone service**.

It works together with:

* Azure Monitor
* Log Analytics
* Kusto Query Language (KQL)

Because of this, Azure documentation frequently redirects between these services.

---

# Why Application Insights?

Modern applications are no longer simple.

Example architecture:

```
Users
   │
   ▼
Frontend Web App
(Home, Orders, Products)
   │
   ▼
Backend API
   │
   ├────────► SQL Database
   │
   ├────────► External APIs
   │
   ├────────► Internal APIs
   │
   └────────► Azure Functions
```

Each component generates its own logs.

Without centralized logging:

* difficult to trace requests
* difficult to debug failures
* difficult to know which service failed
* difficult to correlate logs

Application Insights solves this by collecting telemetry from every component into one place.

---

# How Application Insights Works

Telemetry SDK or Agent is installed inside applications.

```
Client Browser
      │
      ▼
JavaScript SDK
      │
      ▼
Application Insights
      ▲
      │
ASP.NET Core SDK
      ▲
      │
Backend API
      ▲
      │
Azure Functions
      ▲
      │
Dependency Calls
(SQL / Storage / Queue / External APIs)
```

Everything sends telemetry to the same Application Insights resource.

---

# Monitoring Layers

## 1. Client-side Monitoring

Installed using JavaScript SDK.

Tracks:

* Page views
* User sessions
* User behavior
* Browser requests
* AJAX calls
* Client performance

Works similarly to **Google Analytics**.

---

## 2. Server-side Monitoring

Installed using SDK inside:

* ASP.NET Core
* .NET
* Node.js
* Java
* Python
* Azure Functions

Tracks:

* HTTP requests
* Response times
* Exceptions
* Dependencies
* CPU usage
* Memory
* Traces

---

## 3. Dependency Monitoring

Tracks calls from your application to:

* SQL Database
* Storage Accounts
* Azure Functions
* Queue Storage
* Blob Storage
* External REST APIs
* Internal APIs

Even if you cannot install Application Insights on an external API, it still records that your application made the dependency call.

---

# What Application Insights Tracks

## Request Telemetry

Measures:

* Request count
* Success rate
* Failure rate
* Response time
* Request duration

Example:

```
GET /
POST /Orders
GET /Products
```

---

## Dependency Telemetry

Tracks calls to:

* SQL
* Blob Storage
* Queue Storage
* Azure Functions
* REST APIs

Shows:

* Dependency duration
* Success/failure
* Response time

---

## Exception Telemetry

One of the most valuable features.

Provides:

* Exception type
* Stack trace
* Line number
* Failed request
* Full execution path
* Root cause

Instead of manually debugging, developers can often identify the issue directly from Application Insights.

---

## Performance Telemetry

Tracks:

* Slow requests
* Average response time
* Percentiles
* Bottlenecks

Helps identify performance issues before users notice them.

---

## Page View Telemetry

Tracks:

* Page visits
* Most visited pages
* Load time
* Browser performance

Example:

```
Home
Orders
Products
```

---

## User Analytics

Like Google Analytics.

Tracks:

* Users
* Sessions
* Retention
* Funnels
* User flows
* Demographics
* Segmentation

Useful for understanding application usage.

---

## Host Diagnostics

Collects diagnostics from the hosting environment.

Examples:

* CPU
* Memory
* Availability
* Resource utilization

---

## Custom Events

Developers can define their own telemetry.

Example:

```
OrderPlaced

PaymentCompleted

LoginSuccess

SubscriptionPurchased
```

---

# Distributed Logging

One of the biggest advantages.

Suppose a request flows through:

```
Browser

↓

Web App

↓

Backend API

↓

Azure Function

↓

Queue

↓

Blob Storage
```

Application Insights correlates all telemetry into **one transaction**.

This is called:

> **Distributed Tracing**

You can see the complete request path from start to finish.

---

# Data Analysis Options

Collected telemetry can be:

* Viewed in Azure Portal
* Queried using KQL
* Connected to Power BI
* Accessed through REST API
* Exported continuously
* Used in Visual Studio
* Sent to dashboards
* Used for alerts

---

# Major Application Insights Features

---

# 1. Application Map

One of the best features.

Automatically creates a live architecture diagram based on telemetry.

Example:

```
Browser

↓

Web App

↓

Backend API

↓

Azure Function

↓

Blob Storage

↓

Queue Storage
```

No manual diagram creation required.

The map is generated automatically from logs.

Displays:

* Components
* Dependencies
* Request counts
* Response times
* Failure rates

---

# 2. Smart Detection

Uses AI to detect:

* Performance anomalies
* Failure spikes
* Unusual behavior

Example:

```
Yesterday:
1% failures

Today:
15% failures

↓

Automatic alert generated
```

Can send:

* Email notifications
* Automatic alerts

---

# 3. Live Metrics Stream

Shows telemetry in real time.

No waiting.

Displays live:

* Requests
* Failed requests
* Dependencies
* CPU
* Memory
* Exceptions

Useful while developing.

Example:

```
Developer clicks button

↓

Immediately sees

Request

↓

Dependency

↓

Response

↓

Success
```

---

# 4. Search

Allows searching through telemetry.

Useful for:

* Finding requests
* Viewing traces
* Viewing exceptions
* Viewing logs over time

---

# 5. Logs (Analytics)

Uses **Kusto Query Language (KQL).**

Example:

```
requests
| limit 50
```

Very powerful.

Can:

* Filter
* Join
* Aggregate
* Summarize
* Build dashboards

KQL is also used in:

* Azure Monitor
* Log Analytics
* Azure Data Explorer

---

# 6. Metrics Explorer

Create dashboards for:

* CPU
* Requests
* Memory
* Exceptions
* Availability
* Response time

Can also create alerts.

---

# 7. Snapshot Debugger

Very useful for production debugging.

Instead of reproducing the issue locally:

Application Insights captures:

* Memory snapshot
* Call stack
* Variables

Allows debugging production failures.

---

# Failure Investigation

Example:

```
User

↓

Web App

↓

Backend API

↓

Azure Function

↓

FormatException
```

Application Insights shows:

* Failed request
* Exception type
* Stack trace
* Line number
* Dependencies
* Full transaction timeline

Example:

```
FormatException

↓

Line 22

↓

Convert.ToInt32("ABC")
```

Developer immediately knows where the failure occurred.

---

# Performance Investigation

Application Insights groups:

* Slow requests
* Fast requests
* Common bottlenecks

Shows:

* Average response time
* Longest requests
* Common parameters
* Dependency delays

Makes performance tuning much easier.

---

# Demo Architecture

```
Client Browser
      │
      ▼
jQuery Frontend
      │
      ▼
ASP.NET Core API
      │
      ▼
Azure Function
      │
      ├────────► Queue Storage
      │
      └────────► Blob Storage
      │
      ▼
Application Insights
```

Everything sends telemetry to a **single Application Insights instance**.

Result:

Automatic Application Map showing the entire architecture.

---

# Creating Application Insights

While creating an Azure Web App:

```
Create Resource

↓

Web App

↓

Monitoring

↓

Enable Application Insights

↓

Create new
or

Use existing
```

Azure automatically creates:

* App Service
* Application Insights

It also injects:

* Instrumentation Key
* Connection String

into application configuration.

---

# Important Configuration

Application Settings include:

```
APPINSIGHTS_INSTRUMENTATIONKEY

Connection String
```

These identify the Application Insights resource.

Similar to how Google Analytics uses a tracking ID.

---

# ASP.NET Core Setup

## Step 1

Install package

```
Microsoft.ApplicationInsights.AspNetCore
```

---

## Step 2

Configure:

```
services.AddApplicationInsightsTelemetry();
```

Add before:

```
AddControllersWithViews()
```

or older

```
AddMVC()
```

---

## Step 3

(Optional)

Add Application Insights section to:

```
appsettings.json

or

appsettings.Development.json
```

Allows logging from local development.

---

# Client-side Monitoring Setup

Insert JavaScript snippet into:

```
_Layout.cshtml
```

Inside:

```
<head>

Application Insights JavaScript

</head>
```

Also inject the JavaScript snippet using View Imports.

This enables browser telemetry.

---

# Deployment

Deploy application to Azure App Service.

Once deployed:

Application Insights immediately starts collecting:

* Requests
* Dependencies
* Exceptions
* Page views
* User telemetry

---

# Live Metrics

Immediately after deployment:

Open:

```
Application Insights

↓

Live Metrics Stream
```

See:

* Requests arriving
* Response times
* Failures
* Dependency calls

with almost no delay.

---

# Distributed Dependency Example

```
Browser

↓

Home Page

↓

Demo API

↓

Azure Function

↓

Blob Storage

↓

Queue Storage
```

Application Map automatically connects every dependency.

No manual configuration required.

---

# Alerts

Application Insights can notify when:

* Failure rate increases
* Performance degrades
* Availability drops
* Smart Detection finds anomalies

Notifications include:

* Email
* Azure Alerts

---

# Availability Tests

Application Insights can periodically test your application.

If unavailable:

* Generates alerts
* Reports downtime

Useful for monitoring production websites.

---

# Integration Options

Application Insights integrates with:

* Azure Monitor
* Log Analytics
* Power BI
* Visual Studio
* REST API
* Azure Dashboards
* Continuous Export
* Azure Storage

---

# Code-less Monitoring

Some Azure services support monitoring **without modifying application code**.

Example:

```
App Service

↓

Application Insights

↓

Enable Agent

↓

Monitoring starts
```

No SDK installation required.

---

# Best Features Summary

| Feature              | Purpose                                |
| -------------------- | -------------------------------------- |
| Application Map      | Visual architecture & dependency graph |
| Live Metrics         | Real-time monitoring                   |
| Exception Tracking   | Stack traces, line numbers, failures   |
| Dependency Tracking  | SQL, APIs, Storage, Functions          |
| Distributed Tracing  | End-to-end request correlation         |
| Performance Analysis | Detect slow requests                   |
| Smart Detection      | AI-based anomaly detection             |
| User Analytics       | Sessions, funnels, retention           |
| Search               | View requests, traces, logs            |
| Logs (KQL)           | Advanced querying & analytics          |
| Metrics Explorer     | Dashboards & alerts                    |
| Snapshot Debugger    | Debug production issues                |
| Availability Tests   | Monitor application uptime             |
| Code-less Monitoring | Enable monitoring without code changes |

---

# End-to-End Flow

```text
User Request
     │
     ▼
Frontend (JavaScript)
     │
     ▼
Application Insights (Client Telemetry)
     │
     ▼
Backend API (Server Telemetry)
     │
     ▼
Azure Function
     │
     ├────────► Queue Storage
     ├────────► Blob Storage
     ├────────► SQL Database
     └────────► External APIs
             │
             ▼
Application Insights
             │
             ▼
Azure Monitor
             │
             ▼
Log Analytics (KQL)
             │
             ▼
Dashboards • Alerts • Power BI • Visual Studio • REST API
```

---

# Exam/Interview Quick Points

* **Application Insights** is Azure's **Application Performance Management (APM)** service.
* It is a part of **Azure Monitor** and stores/query telemetry using **Log Analytics**.
* Supports **client-side** and **server-side** monitoring.
* Tracks **requests, dependencies, exceptions, page views, performance, custom events, users, and sessions**.
* Automatically performs **distributed tracing** across multiple services.
* **Application Map** visualizes architecture and dependency relationships from telemetry.
* **Live Metrics Stream** provides near real-time monitoring.
* **Smart Detection** uses AI to identify failures and performance anomalies.
* **Kusto Query Language (KQL)** is used to query telemetry data.
* Integrates with **Power BI, Visual Studio, REST API, Azure Dashboards**, and supports **Snapshot Debugger**, **Availability Tests**, and **code-less monitoring** for supported Azure services.
