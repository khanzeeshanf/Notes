# Azure Monitor Workbooks – Detailed Study Notes

<img width="1024" height="1536" alt="azuremoniter" src="https://github.com/user-attachments/assets/9d21606f-fe3d-47b5-b755-605333f2bf2b" />

---

# Azure Monitor

Azure Monitor is **Microsoft's unified monitoring platform** used to collect, analyze, visualize, and act upon telemetry collected from applications, infrastructure, Azure services, hybrid environments, and on-premises systems.

It is **not only for infrastructure administrators**, but for:

* Developers
* Cloud Architects
* Infrastructure Engineers
* Security Teams (SOC)
* Network Operations Center (NOC)
* Data Engineers
* Operations Teams

The purpose is to understand **how applications and infrastructure behave** and detect problems before customers notice them.

---

# What Azure Monitor Can Monitor

Azure Monitor can collect data from almost everywhere.

It supports monitoring of:

* Infrastructure
* Applications
* Azure Services
* Custom Applications
* Azure Resources
* Any Cloud
* Hybrid Cloud
* On-Premises Servers
* Custom Logs
* Metrics
* Transactions
* Telemetry

**Key idea**

> If data can be sent to Azure Monitor, it can be analyzed and visualized.

---

# Types of Data Azure Monitor Uses

Azure Monitor works with several kinds of monitoring data.

## 1. Metrics

Metrics are numerical values measured over time.

Examples

* CPU %
* Memory Usage
* Disk Usage
* Request Count
* Network Throughput

Metrics are generally easier to understand because they are already numeric.

---

## 2. Logs

Logs contain detailed event information.

Examples

* Application Logs
* System Logs
* Security Logs
* Audit Logs

Logs provide much deeper insights than metrics but require querying.

---

## 3. Custom Logs

Organizations can send their own data into Azure Monitor.

Examples

* Business Events
* Custom Application Events
* Manufacturing Data
* IoT Data

---

## 4. Transactions

Azure Monitor can monitor request transactions.

Examples

* API Requests
* Database Calls
* User Requests
* Application Dependencies

---

## 5. Telemetry

Telemetry combines many kinds of monitoring information.

It may include

* Performance
* Errors
* Availability
* Dependencies
* User Activity

---

# Why Multiple Data Types Matter

When Metrics, Logs and Transactions are combined, Azure Monitor tells the **complete story** of how an application behaves.

Instead of seeing only CPU usage, you can understand:

* What happened
* When it happened
* Why it happened
* Which resource caused it

---

# Kusto Query Language (KQL)

When working with Logs and Custom Logs, Azure Monitor uses **Kusto Query Language (KQL).**

KQL is Microsoft's query language for analyzing monitoring data.

Without KQL:

* Only basic monitoring is possible.

With KQL:

* Advanced analysis
* Filtering
* Aggregation
* Correlation
* Troubleshooting

The speaker emphasizes that:

> Logs become powerful only when you know KQL.

---

# Visualization is Essential

Collecting data alone is **not enough**.

Without visualization:

* Operators spend more time reading tables.
* Important problems are easily missed.

Azure Monitor provides visualization using:

* Dashboards
* Workbooks

---

# Azure Monitor Workbooks

Workbooks are interactive dashboards that allow users to:

* Execute KQL queries
* Display metrics
* Visualize logs
* Build reports
* Combine multiple data sources
* Add filters
* Add parameters
* Create clickable resources

They transform raw monitoring data into meaningful visual reports.

---

# Example Scenario

The speaker demonstrates monitoring Azure Local Storage Volumes.

The query returns:

* Cluster Name
* Health Status
* Used Space
* Total Capacity

Initially the result appears like a normal table.

Example

| Cluster   | Health | Used Space | Capacity      |
| --------- | ------ | ---------- | ------------- |
| Cluster01 | Empty  | 46         | 5497558138880 |

Although data exists, it is difficult to understand.

Questions remain unanswered:

* Is Health OK?
* Is 46 a percentage?
* Is Capacity in Bytes?
* Is Storage Running Out?

Workbooks solve these problems.

---

# Workbook Column Formatting

Every column inside a Workbook can be customized.

Each column has rendering options.

Possible rendering includes:

* Icons
* Bars
* Colors
* Thresholds
* Number Formatting
* Links

---

# Health Status Visualization

Original value

```
Health Status = Empty
```

Empty actually means:

```
Healthy
```

Instead of showing an empty cell, Workbook can transform it.

Configuration:

Default Value

```
Unknown
```

Rule

```
If value == 0 (empty)

Show

✔ Success Icon

Text

Healthy
```

Otherwise

```
⚠ Warning Icon

Text

Warning
```

Result

Instead of blank values:

```
✔ Healthy
⚠ Warning
```

This makes dashboards much easier for monitoring teams.

---

# Why Icons are Better

The speaker prefers icons instead of large color blocks.

Reason:

Icons are:

* Less visually aggressive
* Easier to scan
* Cleaner dashboards

Colors are still available when stronger emphasis is needed.

---

# Used Space Visualization

Original Value

```
46
```

Users cannot immediately understand whether:

* GB
* %
* MB

Workbook improves it.

Render Type

```
Under Bar
```

Color

```
Green → Red
```

Range

```
Minimum = 0
Maximum = 100
```

Number Format

```
Percentage
```

Result

```
██████████░░░░░░ 46%
```

The value is much easier to understand visually.

---

# Why Set Min and Max?

If Percentage uses automatic scaling:

```
20%
40%
60%
```

The bars may appear misleading.

Explicitly setting

```
0 → 100
```

ensures correct visual comparison.

---

# Human Readable Capacity

Original value

```
5497558138880
```

Workbook Number Formatting:

```
Bytes
```

Automatically becomes

```
5 TB
```

Benefits

* Easier to read
* Easier to compare
* No manual calculations

---

# Sorting Still Uses Raw Values

Although displayed as

```
5 TB
```

Internally Azure Monitor still stores

```
5497558138880 Bytes
```

Sorting therefore remains accurate.

Example

```
200 MB

will NOT appear above

5 TB
```

Sorting always uses the original byte value.

---

# Resource ID to Clickable Links

Most Azure resources have a

```
Resource ID
```

Normally it appears like:

```
/subscriptions/.../resourceGroups/.../providers/...
```

Very difficult to use manually.

Workbook recognizes Resource IDs automatically.

Instead of plain text:

```
Resource ID
```

It becomes

```
Clickable Link
```

Clicking the link opens the Azure resource directly.

Benefits

* Faster troubleshooting
* Easier navigation
* Better experience for 24×7 Operations Teams

---

# Multiple Log Analytics Workspaces

Normally a Workbook queries one Log Analytics Workspace.

However, Workbooks can:

* Load all subscriptions
* Query multiple workspaces simultaneously

Configuration

```
Load All Subscriptions
```

Same KQL query executes against every selected workspace.

Benefits

* Centralized Monitoring
* Single Dashboard
* Cross-subscription visibility

Very useful for enterprises managing:

* Multiple subscriptions
* Multiple environments
* Global infrastructure

---

# Requirement for Multi-Workspace Queries

The speaker emphasizes one important condition:

You should have standardized environments.

If every workspace stores data differently, combining them becomes difficult.

Standardization allows:

* One query
* One Workbook
* One Dashboard

---

# Data Sources Supported by Workbooks

Workbooks are not limited to Log Analytics.

Supported sources include:

* Log Analytics Workspace
* Azure Resource Graph
* Azure Resource Manager
* Metrics
* JSON
* Many others

This allows combining information from multiple systems into one report.

---

# Azure Resource Graph

Azure Resource Graph provides information about Azure resources across an entire tenant.

Examples of information:

* Virtual Machines
* Storage Accounts
* Resource Groups
* AKS Clusters
* Networking Resources
* Azure Services

Using Resource Graph inside Workbooks allows centralized inventory reporting.

---

# Clickable Resource Graph Results

If the query returns

```
ID
```

instead of

```
Name
```

Workbook again recognizes Azure Resource IDs.

Result

Every resource becomes clickable.

This significantly speeds up investigations.

---

# Resource Graph Evolution

The speaker notes that:

Azure Resource Graph is continuously evolving.

Microsoft regularly adds:

* New resource types
* New properties
* Better query capabilities

---

# Metrics Visualization

Metrics can be displayed directly inside Workbooks.

Examples

* CPU
* Memory
* Network
* Disk
* Request Rate

Charts help identify:

* Spikes
* Trends
* Performance degradation

Sometimes visualization alone is sufficient without immediately creating alerts.

---

# Workbook Parameters

Workbooks support reusable parameters.

Parameters allow users to filter dashboards interactively.

Example

Monitor all Arc-enabled machines.

Filter:

```
Only machines NOT onboarded to Microsoft Defender
```

Instead of seeing every server, the Workbook displays only the machines requiring attention.

Benefits

* Faster investigation
* Cleaner dashboards
* Interactive filtering

---

# Using Queries for Alerts

The same KQL query used in a Workbook can also create an Azure Monitor Alert.

Workflow

```
Data

↓

KQL Query

↓

Workbook

↓

Alert Rule

↓

Notification

↓

Investigation
```

When an alert fires:

* Operators already know what failed.
* The query identifies the affected resource.
* Investigation begins immediately.

---

# Production Dashboard Example

The speaker demonstrates production dashboards containing:

* Metrics
* Parameters
* Arc Machines
* Defender Status
* Monitoring Data
* Multiple Visualizations

The dashboards allow operations teams to monitor large environments efficiently.

---

# Best Practices from the Session

* Collect telemetry from every important source.
* Learn Kusto Query Language (KQL).
* Never rely only on raw tables.
* Use Workbooks for visualization.
* Use icons instead of excessive colors when possible.
* Format percentages correctly.
* Convert bytes into human-readable units.
* Make Resource IDs clickable.
* Query multiple subscriptions from one Workbook.
* Standardize Log Analytics Workspaces.
* Use parameters for filtering.
* Reuse KQL queries for alerts.
* Combine Metrics, Logs, Resource Graph, and Log Analytics in one Workbook.

---

# Key Takeaways

* **Azure Monitor** is a comprehensive monitoring platform for applications, infrastructure, Azure resources, hybrid environments, and custom telemetry.
* **KQL** is the foundation for querying and analyzing logs.
* **Workbooks** transform raw monitoring data into interactive dashboards with icons, bars, thresholds, charts, links, and filters.
* Formatting (percentages, bytes, icons) greatly improves readability while preserving raw values for accurate sorting.
* **Resource IDs** can become clickable links, making troubleshooting much faster.
* Workbooks can query **multiple Log Analytics Workspaces**, **multiple subscriptions**, **Azure Resource Graph**, **Metrics**, **JSON**, and other data sources from a single dashboard.
* The same KQL queries can be reused to create **Azure Monitor Alerts**, enabling proactive monitoring and faster incident response.
