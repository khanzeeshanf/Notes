# Azure Event Hubs – Detailed Study Notes (Part 1)
<img width="1024" height="1536" alt="EventHub0" src="https://github.com/user-attachments/assets/eedd3d90-63d5-438c-afa3-fdf6dce148a7" />

<img width="1122" height="1402" alt="EventHub1" src="https://github.com/user-attachments/assets/ee9edce4-66ef-4574-bddd-f78f1d966382" />

<img width="1024" height="1536" alt="EventHub2" src="https://github.com/user-attachments/assets/1482b63b-63cf-48c1-8852-f244b19d73f7" />

<img width="1024" height="1536" alt="EventHub3" src="https://github.com/user-attachments/assets/176715c6-dc44-4fb7-afa7-5e35742f2139" />

<img width="1024" height="1536" alt="EventHub4" src="https://github.com/user-attachments/assets/3a166bad-ba4a-4cec-a450-4c5cc829c961" />


### Introduction, Architecture, Core Concepts, Producers, Partitions & Namespace

*(Based on the transcript. These notes preserve almost every concept explained by the instructor while organizing them for easier study.)*

---

# Azure Event Hubs

## Definition

**Azure Event Hubs** is a **Big Data Event Streaming Service** provided by Microsoft Azure.

It is designed to **ingest (receive), store, and process millions of events in real time** from applications, devices, IoT systems, websites, services, and other data sources.

Instead of sending one request at a time like a traditional web application, Event Hubs continuously receives streams of data.

Think of Event Hubs as a **massive event pipeline** capable of collecting huge amounts of streaming data before other applications process it.

---

# What is Event Streaming?

Event Streaming means:

> Applications continuously send data to Event Hubs rather than sending occasional requests.

Unlike databases where data is inserted occasionally, Event Hubs is designed for **continuous streams**.

Example:

```
Temperature Sensor
        │
        ▼
Temperature Reading
        │
        ▼
Azure Event Hub
        │
        ▼
Analytics
```

Every second thousands—or even millions—of events may arrive.

Examples:

* Website click events
* Sensor readings
* GPS locations
* Financial transactions
* Application logs
* User activity
* IoT telemetry

---

# Key Characteristics of Azure Event Hubs

---

## 1. Big Data Event Streaming Service

Azure Event Hubs is specifically built for **streaming data**.

Instead of storing relational records, it continuously receives **events** from many producers.

Characteristics:

* Continuous ingestion
* High throughput
* Near real-time processing
* Massive scalability

---

## 2. Extremely Scalable

Event Hubs scales in two important ways.

### A. Size

It can process **terabytes of data**.

Meaning:

Very large datasets can continuously flow through Event Hubs.

Example

```
100 GB/day

↓

500 GB/day

↓

5 TB/day

↓

20 TB/day
```

Event Hubs is designed for these workloads.

---

### B. Velocity

Velocity means **how fast events arrive**.

Azure Event Hubs supports

* Millions of events per second

This makes it suitable for

* IoT
* Gaming
* Banking
* Telemetry
* Monitoring
* Smart devices

---

## 3. Reliability

One major design goal is **no data loss**.

The service is designed to tolerate failures.

Characteristics:

* Fault tolerant
* Highly available
* Reliable event ingestion
* Durable event storage for configured retention period

Even if consumers fail temporarily, the events remain available until their retention period expires.

---

## 4. Multiple Protocol Support

Applications can communicate with Event Hubs using multiple protocols.

Supported protocols include:

* AMQP (Advanced Message Queuing Protocol)
* HTTP
* Apache Kafka protocol

Therefore, many existing applications can integrate without major changes.

---

## 5. SDK Support

Microsoft provides SDKs for most common programming languages.

Examples:

* .NET
* Java
* Python
* JavaScript
* Node.js
* Go
* Others

Because of these SDKs:

* Developers do not need to manually call REST APIs.
* SDKs simplify sending and receiving events.
* Built-in support exists for features like checkpointing and retries.

---

# Supported Scenarios

Azure Event Hubs is useful whenever you need to process a continuous stream of events.

---

## 1. Stream Analytics

Continuously analyze incoming events.

Example:

```
Sensors

↓

Event Hub

↓

Analytics Engine

↓

Dashboard
```

---

## 2. Anomaly Detection

Detect unusual patterns.

Examples:

* Machine overheating
* Fraud detection
* Network attacks
* Suspicious user activity

---

## 3. Live Dashboards

Power dashboards with real-time data.

Examples:

* Website visitors
* Sales dashboard
* Manufacturing metrics
* Server health

---

## 4. Transaction Processing

Receive transaction streams.

Examples:

* Banking
* E-commerce
* Payment systems

---

## 5. Data Archiving

Store incoming event streams for later analysis.

Example:

```
Application

↓

Event Hub

↓

Storage

↓

Historical Reports
```

---

# Basic Event Hub Architecture

```
Applications

↓

Event Producers

↓

Azure Event Hub

↓

Partitions

↓

Consumers

↓

Analytics
Database
Storage
Dashboards
```

---

# Important Terminology

Before working with Event Hubs, there are several important concepts to understand.

---

# Event Producer

## Definition

An **Event Producer** is any application or service that sends events to Event Hubs.

Examples:

* Web application
* Mobile application
* IoT device
* Azure Function
* Logic App
* Microservice
* API

The producer is simply the **source of the events**.

---

## Producer Communication Protocols

A producer sends events using one of these protocols:

* AMQP
* HTTP
* Apache Kafka

The producer never writes directly into storage.

Instead:

```
Producer

↓

Azure Event Hub
```

---

## Example

An online shopping application.

```
Customer places order

↓

Application

↓

Order Event

↓

Azure Event Hub
```

Each order becomes one event.

---

# Event

An event is one individual piece of information.

Examples:

```
Temperature = 28°C

One Event
```

```
User Logged In

One Event
```

```
Payment Completed

One Event
```

Thousands or millions of these events are continuously sent.

---

# Event Hub

An Event Hub represents **one unique stream of related events**.

Example

```
Vehicle GPS Data

↓

Event Hub A
```

Another example

```
Temperature Sensors

↓

Event Hub B
```

Different data streams should generally use different Event Hubs.

---

# Event Hub Partitions

One of the most important concepts.

Every Event Hub is divided into **Partitions**.

```
Event Hub

──────────────

Partition 0

Partition 1

Partition 2

Partition 3
```

Partitions allow Event Hubs to scale horizontally.

---

## Number of Partitions

When creating an Event Hub, you choose the partition count.

Allowed range:

```
1 → 32 partitions
```

### Important Note from the Instructor

Microsoft documentation often states that the minimum is **2 partitions**.

However:

In the Azure Portal, you can actually create an Event Hub with **1 partition**, and it works correctly.

This is an important practical observation.

---

# Choosing Partition Count

The partition count is selected **during Event Hub creation**.

Example:

```
Partition Count = 4
```

Once created:

❌ It **cannot be changed**.

If you later need more partitions:

* Create a new Event Hub
* Reconfigure applications
* Migrate producers and consumers

**Exam Tip:** Always plan your partition strategy before creating an Event Hub.

---

# Load Balancing Across Partitions

As producers send events, Event Hubs distributes them across partitions.

```
Producer

↓

Event Hub

↓

Partition 0

Partition 1

Partition 2

Partition 3
```

This distribution is automatic.

---

## Important Note

There is **no guarantee** that every partition receives the same number of events.

Example:

```
Partition 0

500 Events

Partition 1

350 Events

Partition 2

900 Events

Partition 3

200 Events
```

Different partitions may grow at different rates.

Do **not** assume perfectly even distribution.

---

# Ordering Inside Partitions

Each partition behaves similarly to a queue.

Events are stored in order:

```
Oldest

↓

Event 1

↓

Event 2

↓

Event 3

↓

Newest
```

Within a single partition:

✅ Order is always preserved.

---

# Ordering Across Partitions

A very important concept.

Ordering is **NOT guaranteed** across multiple partitions.

Example

```
Partition 0

A

B

C
```

```
Partition 1

X

Y

Z
```

There is **no global order** between:

```
A

X

B

Y
```

The Event Hub does not synchronize ordering across partitions.

---

# Partition Key

Sometimes events **must** remain in order.

Example:

```
Bank Account

Transaction 1

↓

Transaction 2

↓

Transaction 3
```

If these transactions go to different partitions, processing order could be lost.

To solve this problem, use a **Partition Key**.

---

## What is a Partition Key?

A Partition Key is a value supplied by the producer when sending an event.

Event Hubs uses this key to ensure that all events with the same key go to the **same partition**.

Example:

```
CustomerID = 1001
```

All events for CustomerID 1001 are stored in one partition.

```
CustomerID 1001

↓

Partition 2

↓

Ordered Events
```

This guarantees ordering for related events.

---

## When Should You Use Partition Keys?

Use a partition key whenever event order matters.

Examples:

* Bank transactions
* Shopping carts
* Customer activity
* Device telemetry
* Session events
* Financial processing

---

# Namespace

Another important concept.

An **Event Hub Namespace** is a logical container for one or more Event Hubs.

Think of it as a folder that holds multiple Event Hubs.

```
Namespace

│

├── Event Hub A

├── Event Hub B

├── Event Hub C

└── Event Hub D
```

---

## Why Use a Namespace?

Suppose you have different streams of data.

```
Orders

↓

Event Hub A
```

```
Payments

↓

Event Hub B
```

```
IoT Devices

↓

Event Hub C
```

Instead of creating separate Azure resources for each stream, you place them inside one Namespace.

---

## Shared Properties of a Namespace

The Namespace provides shared configuration such as:

* Shared throughput
* Shared pricing
* Shared authorization (Shared Access Policies)
* Networking settings
* Geo-disaster recovery configuration
* Auto Inflate (auto-scaling)
* Monitoring and metrics

These settings apply across the Event Hubs contained within the Namespace.

---

# Architecture Summary

```
                 Event Producers
        (Apps, APIs, IoT, Logic Apps)

                      │
                      ▼
              Azure Event Hub Namespace
                      │
      ┌───────────────┼───────────────┐
      │               │               │
      ▼               ▼               ▼
  Event Hub A     Event Hub B     Event Hub C
      │
      ▼
 ┌───────────────────────────┐
 │      Partitions           │
 │                           │
 │ Partition 0               │
 │ Partition 1               │
 │ Partition 2               │
 │ Partition 3               │
 └───────────────────────────┘
```

---

# Key Takeaways (Quick Revision)

| Concept                 | Key Points                                                                                                                              |
| ----------------------- | --------------------------------------------------------------------------------------------------------------------------------------- |
| **Azure Event Hubs**    | Big Data event streaming service for ingesting millions of events in real time.                                                         |
| **Event Streaming**     | Continuous flow of data from producers to Event Hubs.                                                                                   |
| **Scalability**         | Handles terabytes of data and millions of events per second.                                                                            |
| **Reliability**         | Designed to avoid data loss and tolerate failures.                                                                                      |
| **Supported Protocols** | AMQP, HTTP, Apache Kafka.                                                                                                               |
| **Producer**            | Any application or service that sends events.                                                                                           |
| **Event**               | A single unit of data (e.g., login, payment, sensor reading).                                                                           |
| **Event Hub**           | Represents one unique stream of related events.                                                                                         |
| **Partition**           | Splits an Event Hub for parallel processing and scalability.                                                                            |
| **Partition Count**     | Configurable from 1–32 at creation time; cannot be changed later.                                                                       |
| **Ordering**            | Guaranteed only within a single partition.                                                                                              |
| **Partition Key**       | Ensures related events are routed to the same partition to preserve order.                                                              |
| **Namespace**           | Logical container that holds multiple Event Hubs and provides shared settings like throughput, pricing, authentication, and networking. |

---

**Next:** **Part 2 – Azure Portal Walkthrough, Event Hub Creation, Pricing Tiers, Throughput Units, Auto Inflate, Message Retention, Sending Events using .NET SDK and Logic Apps.**



-------------------------------------


# Azure Event Hubs – Detailed Study Notes (Part 2)

## Azure Portal Walkthrough, Event Hub Creation, Pricing Tiers, Throughput Units, Auto Inflate, Message Retention, Sending Events using .NET SDK & Logic Apps

*(Continuation of Part 1)*

---

# Creating an Azure Event Hub

Before sending or receiving events, you must first create an **Event Hubs Namespace**. An Event Hub itself cannot exist independently—it must be created inside a Namespace.

---

# Azure Portal Steps

## Step 1 – Create a Resource

Navigate to:

```
Azure Portal

↓

Create a Resource

↓

Search

↓

Event Hubs
```

Although you search for **Event Hubs**, the Azure Portal actually creates an **Event Hubs Namespace** first.

> **Important Note:** The portal displays **"Create Namespace"**, confirming that the first resource created is the Namespace, not the Event Hub itself.

---

# Namespace Configuration

During Namespace creation, configure the following:

## 1. Resource Group

Choose an existing Resource Group or create a new one.

Example:

```
Resource Group

↓

EventHub-Tutorial
```

---

## 2. Namespace Name

The Namespace name must be globally unique.

Example:

```
am-demo
```

This name becomes part of the service endpoint (FQDN).

---

## 3. Region

Choose the Azure region where the Namespace will be deployed.

Example used in the demo:

```
North Europe
```

> **Best Practice:** Deploy Event Hubs close to producers and consumers to reduce latency.

---

# Pricing Tiers

Azure Event Hubs offers multiple pricing tiers.

The transcript focuses on:

* Basic
* Standard

---

## Basic Tier

Features:

* Lower cost
* Suitable for simple workloads
* Supports **1 Consumer Group**
* Message retention limited to **1 day**
* Fewer enterprise features

Best suited for:

* Small applications
* Learning
* Testing
* Development

---

## Standard Tier

Features:

* Supports **20 Consumer Groups**
* Message retention up to **7 days**
* Supports Event Capture
* Better scalability
* More production-ready

Best suited for:

* Enterprise applications
* Multiple downstream consumers
* Analytics workloads

> **Demo Choice:** The instructor selects the **Standard Tier** to demonstrate Consumer Groups and Event Capture.

---

# Consumer Groups (Introduction)

A Consumer Group represents an independent view of the Event Hub data.

Imagine multiple applications reading the same stream.

```
Event Hub

        │
 ┌──────┼─────────┐
 │      │         │
 ▼      ▼         ▼
App A  App B   App C
```

Each application should typically use its own Consumer Group.

> Consumer Groups are explained in detail in Part 3.

---

# Throughput Units (TU)

One of the most important Namespace settings.

## Definition

A **Throughput Unit (TU)** defines the processing capacity allocated to an Event Hubs Namespace.

Think of it as a performance unit.

Higher Throughput Units = Higher ingestion and processing capacity.

---

## Configurable Range

```
1 → 20 Throughput Units
```

---

## Need More Than 20?

Two options:

### Option 1

Submit an Azure Support Request.

Maximum can be increased to:

```
40 Throughput Units
```

---

### Option 2

Use **Dedicated Event Hub Clusters**.

Dedicated clusters provide:

* Higher throughput
* Dedicated resources
* Enterprise-scale performance

Suitable for:

* Very large enterprises
* Massive IoT deployments
* Extremely high event ingestion

---

# Demo Configuration

The instructor selects:

```
Throughput Units = 1
```

Reason:

Only a few events are being processed during the demo.

---

# Namespace Deployment

After configuring:

```
Review + Create

↓

Create
```

Deployment usually completes within a couple of minutes.

---

# Namespace Overview

Once deployed, opening the Namespace reveals shared configurations.

```
Namespace

├── Shared Access Policies
├── Scaling
├── Networking
├── Geo Recovery
├── Monitoring
└── Event Hubs
```

---

# Shared Access Policies

Namespaces contain shared authentication settings.

These policies determine who can:

* Send events
* Receive events
* Manage Event Hubs

These permissions can also be configured at the individual Event Hub level.

---

# Scaling Options

Inside the Namespace, Azure provides scaling controls.

You can:

* Change Throughput Units
* Enable Auto Inflate

---

# Auto Inflate

## Definition

Auto Inflate is Azure's automatic scaling feature for Event Hubs.

The instructor describes it as:

> "Just another name for auto-scaling."

---

## How It Works

Instead of manually increasing Throughput Units:

```
1 TU

↓

2 TU

↓

5 TU

↓

10 TU
```

Azure automatically scales based on traffic.

---

## Advantages

* Cost-effective
* No manual intervention
* Handles traffic spikes automatically

---

## When Not to Use Auto Inflate

If your application requires:

* Guaranteed performance
* Dedicated throughput
* Predictable capacity

Use fixed Throughput Units or Dedicated Clusters instead.

---

# Additional Namespace Features

The Namespace also includes:

## Geo Recovery

Used for disaster recovery across Azure regions.

---

## Networking

Configure:

* Firewall
* Virtual Networks
* Private Endpoints

---

## Monitoring

Azure Monitor metrics are available for the entire Namespace.

---

# Creating an Event Hub

After creating the Namespace:

Navigate to:

```
Namespace

↓

Event Hubs

↓

+ Event Hub
```

---

# Event Hub Configuration

Configure:

## Name

Example:

```
my-demo
```

Each Event Hub represents one independent event stream.

---

## Partition Count

Choose the number of partitions.

Range:

```
1–32
```

Demo:

```
Partition Count = 1
```

Reason:

The demo does not require heavy parallel processing.

---

### Important Reminder

Partition count:

✅ Set during creation

❌ Cannot be changed later

---

# Message Retention

One important Event Hub property.

## Definition

Message Retention determines how long Event Hub keeps received events.

---

## Why Is Retention Needed?

Multiple applications may read the same event stream.

Some may process immediately.

Others may process later.

Therefore Event Hub stores events temporarily.

---

## Sliding Window

Retention behaves like a sliding window.

Example:

```
Retention = 1 Day
```

Events older than 24 hours are automatically removed.

```
Yesterday's Events

↓

Deleted

↓

Today's Events

↓

Available
```

---

## Standard Tier

Supports:

```
1–7 Days
```

---

## Basic Tier

Supports only:

```
1 Day
```

---

# Event Capture (Mentioned During Creation)

During Event Hub creation:

```
Enable Capture

ON/OFF
```

The instructor leaves it OFF initially because it is explained later.

(Event Capture is covered in Part 4.)

---

# Sending Events

After creating the Event Hub, applications can begin sending data.

The instructor demonstrates this using:

* .NET SDK
* Visual Studio Code

---

# .NET Console Application

Create a new project.

```
dotnet new console
```

---

# Install Required Packages

Producer SDK:

```
Azure.Messaging.EventHubs

Azure.Messaging.EventHubs.Producer
```

Restore packages:

```
dotnet restore
```

---

# Program Setup

The application requires two important properties.

```
Connection String

Event Hub Name
```

These identify:

* Which Namespace
* Which Event Hub

---

# EventHubProducerClient

The application creates:

```
EventHubProducerClient
```

This is the primary SDK class used to send events.

Think of it as the connection between your application and Azure Event Hubs.

---

# Creating an Event Batch

Instead of sending events individually:

The SDK creates a batch.

```
Batch

├── Event 1
├── Event 2
└── Event 3
```

---

## Why Use Batches?

Advantages:

* Fewer network calls
* Better performance
* Higher throughput
* Lower overhead

---

# Adding Events

Each event is converted into bytes.

The demo uses:

```
UTF-8 Encoding
```

Example:

```
Text

↓

UTF-8 Bytes

↓

EventData

↓

Batch
```

---

# Sending the Batch

Once the batch is ready:

```
ProducerClient

↓

SendAsync(batch)
```

All events are transmitted together.

---

# Getting the Event Hub Name

From Azure Portal:

```
Namespace

↓

Event Hub

↓

my-demo
```

Copy this name into the application.

---

# Getting the Connection String

There are **two ways**.

---

## Option 1 (Recommended)

Create a Shared Access Policy **inside the Event Hub**.

```
Event Hub

↓

Shared Access Policies

↓

+ Add
```

---

### Permissions

You can grant:

* Manage
* Send
* Listen

For sending events:

Choose:

```
Send
```

---

Example policy:

```
my-sender
```

---

Copy its Connection String into the application.

---

## Important Observation

The Connection String ends with:

```
EntityPath=my-demo
```

Meaning:

It points directly to the specific Event Hub.

---

## Option 2

Create Shared Access Policies at the Namespace level.

```
Namespace

↓

Shared Access Policies
```

Use this when one application needs to access multiple Event Hubs.

---

# RootManageSharedAccessKey

Azure automatically creates:

```
RootManageSharedAccessKey
```

This is an administrator key.

It grants full control over the Namespace.

> **Best Practice:** Avoid using this key in production applications. Create least-privilege Shared Access Policies instead.

---

# Running the Application

Compile:

```
dotnet build
```

Run:

```
dotnet run
```

---

## Demo Result

The console displays:

```
3 Events Published
```

Meaning:

The SDK successfully sent three events to Event Hubs.

---

# Monitoring Event Hub

Azure Portal provides metrics.

Two levels are available.

---

## Namespace Metrics

Located under:

```
Namespace

↓

Overview

↓

Metrics
```

Shows:

* Requests
* Messages
* Throughput
* Overall activity

---

## Event Hub Metrics

Navigate:

```
Namespace

↓

Event Hub

↓

Metrics
```

These metrics are filtered specifically for one Event Hub.

---

# Sending Events Using Azure Logic Apps

The instructor also demonstrates sending events without writing code.

---

## Create Logic App

```
Create Resource

↓

Logic App
```

---

## Trigger

Use:

```
When HTTP Request is Received
```

This becomes the starting point.

---

## Add Action

Search:

```
Event Hubs
```

Choose:

```
Send Event
```

---

# Configure Connection

The connector asks for:

* Namespace
* Event Hub
* Shared Access Policy

The instructor temporarily uses the administrative policy for simplicity.

> **Production Recommendation:** Create dedicated Shared Access Policies with only the required permissions.

---

# Event Content

Example payload:

```
Hello World

+

Random Number
```

The random number is generated using a Logic Apps expression.

Example output:

```
Hello World 5821
```

---

# Save and Run

After saving the Logic App:

```
Run

↓

HTTP Trigger

↓

Event Hub

↓

Success
```

The event is delivered successfully.

---

# Automatic Encoding

Unlike the .NET SDK example, Logic Apps automatically handles encoding.

No manual UTF-8 conversion is required.

---

# Should Logic Apps Be Used for High-Volume Streaming?

The instructor's recommendation:

❌ Generally **No**.

Reason:

Logic Apps can become expensive at very high event volumes.

Instead, consider:

* Azure Functions
* Custom applications using the Event Hubs SDK
* Other scalable compute services

Logic Apps are excellent for low-volume integrations and automation but are not the preferred choice for large-scale streaming.

---

# Event Hubs Endpoint (FQDN)

When an Event Hubs Namespace is created, Azure also provisions a Fully Qualified Domain Name (FQDN).

Format:

```
<namespace>.servicebus.windows.net
```

Example:

```
am-demo.servicebus.windows.net
```

> **Important Note:** Although the service is called Event Hubs, the endpoint uses the **servicebus.windows.net** domain because Event Hubs is built on the same underlying messaging infrastructure as Azure Service Bus.

This FQDN is used within connection strings and client SDKs to connect producers and consumers to the Event Hubs Namespace.

---

# Key Takeaways (Quick Revision)

| Concept                    | Key Points                                                                                                            |
| -------------------------- | --------------------------------------------------------------------------------------------------------------------- |
| **Namespace**              | First Azure resource created; logical container for Event Hubs.                                                       |
| **Pricing Tiers**          | Basic: 1 Consumer Group, 1-day retention. Standard: 20 Consumer Groups, up to 7-day retention, Event Capture support. |
| **Throughput Units (TU)**  | Performance units controlling event ingestion capacity (1–20 by default, up to 40 via support).                       |
| **Auto Inflate**           | Automatically scales Throughput Units based on traffic for cost-effective scaling.                                    |
| **Message Retention**      | Temporary storage for events; 1–7 days (Standard), 1 day (Basic).                                                     |
| **Shared Access Policies** | Grant Send, Listen, or Manage permissions at the Namespace or Event Hub level.                                        |
| **Producer SDK**           | `EventHubProducerClient` sends events, preferably in batches for better performance.                                  |
| **Monitoring**             | Metrics are available at both Namespace and individual Event Hub levels.                                              |
| **Logic Apps**             | Easy no-code integration for sending events, but not ideal for high-volume streaming due to cost.                     |
| **FQDN**                   | `<namespace>.servicebus.windows.net` is the endpoint used in connection strings.                                      |

---

# Azure Event Hubs – Detailed Study Notes (Part 3)

## Receiving Events, Consumer Groups, Event Consumers, Offsets, Checkpointing, Azure Blob Storage Integration & .NET Event Processor SDK

*(Continuation of Part 2)*

---

# Receiving Events from Azure Event Hubs

Sending events is only half of the Event Hub architecture.

The other half consists of **Event Consumers**.

While **Producers** continuously send data into Event Hubs, **Consumers** continuously read and process those events.

```text
Producer
     │
     ▼
Azure Event Hub
     │
     ▼
Consumer
```

Unlike Azure Storage Queue or Service Bus Queue, **reading an event does NOT remove it immediately**.

Instead:

* Event Hub retains events for the configured retention period.
* Multiple consumers can independently read the same events.
* Each consumer tracks its own progress.

---

# Event Consumer

## Definition

An **Event Consumer** is any application or service that reads events from an Event Hub.

Examples include:

* Azure Functions
* .NET Applications
* Java Applications
* Python Applications
* Spark
* Databricks
* Stream Analytics
* Custom Services

Consumers retrieve events using the **AMQP protocol**.

---

# Consumer Group

One of the most important Event Hub concepts.

## Definition

A **Consumer Group** is an independent view of the Event Hub event stream.

Think of it as a logical copy of the event stream for a specific application.

Each application can read the entire stream without affecting other applications.

---

## Why Consumer Groups Exist

Imagine three different applications need the same telemetry.

Example:

```text
IoT Devices
      │
      ▼
Azure Event Hub
      │
 ┌────┼─────┐
 │    │     │
 ▼    ▼     ▼
Analytics
Dashboard
Archive Service
```

If they all shared the same read position, they would interfere with each other.

Instead, each application gets its own Consumer Group.

---

## Architecture

```text
Event Hub

        │

────────────────────────

Consumer Group A

Analytics App

Reads All Events

────────────────────────

Consumer Group B

Reporting App

Reads All Events

────────────────────────

Consumer Group C

Archiving App

Reads All Events
```

Each Consumer Group has:

* Independent position
* Independent checkpoints
* Independent processing

---

# Consumer Group Limits

Depends on pricing tier.

## Basic

```text
1 Consumer Group
```

---

## Standard

```text
20 Consumer Groups
```

---

# Consumers Inside a Consumer Group

Another important distinction.

A Consumer Group can contain one or more Consumer Processes.

Example

```text
Consumer Group

        │

───────────────

Consumer 1

Consumer 2

Consumer 3
```

These are separate instances of the same application.

---

# Consumers and Partitions

The recommended architecture is:

> One Consumer per Partition.

Example

```text
4 Partitions

↓

4 Consumers
```

```text
Partition 0

↓

Consumer A

-------------------

Partition 1

↓

Consumer B

-------------------

Partition 2

↓

Consumer C

-------------------

Partition 3

↓

Consumer D
```

Benefits

* Better scalability
* Better throughput
* Parallel processing
* No duplicate processing

---

# More Consumers than Partitions

Technically possible.

Example

```text
2 Partitions

↓

5 Consumers
```

Result

```text
Partition 0

↓

Consumer A

Consumer B

Consumer C

-------------------

Partition 1

↓

Consumer D

Consumer E
```

Problem

Multiple consumers may receive the same events.

This creates duplicate processing.

The application must handle duplicates itself.

The instructor specifically notes:

> Possible but **NOT recommended**.

---

# Offset

One of the most important concepts in Event Hubs.

## Definition

An **Offset** is the position of an event inside a partition.

Think of it as the event's address.

---

Example

```text
Partition 0

Offset 0

↓

Offset 1

↓

Offset 2

↓

Offset 3

↓

Offset 4
```

Every event has its own offset.

---

# Why Offsets Matter

Imagine millions of events.

```text
Event 1

Event 2

Event 3

...

Event 5,000,000
```

The consumer must remember:

> "Which event have I already processed?"

Offsets solve this problem.

---

# Offset is Per Partition

Every partition has its own offset sequence.

Example

```text
Partition 0

Offset

0

1

2

3

4
```

```text
Partition 1

Offset

0

1

2

3

4
```

Notice

Offset numbers are independent.

Offset 3 in Partition 0 is unrelated to Offset 3 in Partition 1.

---

# Consumer Progress

Example

```text
Partition

Offset

0

1

2

3

4

5

6
```

Consumer has processed up to

```text
Offset 4
```

Next time

Start reading from

```text
Offset 5
```

---

# Checkpointing

Checkpointing is one of the most important reliability features.

## Definition

Checkpointing means

Saving the latest successfully processed offset.

This allows processing to resume after failures.

---

Example

Consumer processes

```text
Offset

0

1

2

3

4
```

Checkpoint saved at

```text
Offset 4
```

Application crashes.

After restart

Consumer resumes from

```text
Offset 5
```

Instead of starting again from Offset 0.

---

# Why Checkpointing Exists

Imagine processing

```text
500 Million Events
```

Application crashes.

Without checkpointing

```text
Restart

↓

Read

500 Million Events

Again
```

Very inefficient.

---

With checkpointing

```text
Restart

↓

Continue

Exactly where processing stopped
```

---

# Client-side Checkpointing

Very important interview point.

Checkpointing is **NOT managed by Event Hubs itself**.

It is managed on the **Client Side**.

The consumer application is responsible for saving offsets.

The transcript emphasizes:

> "Checkpointing is done on the client side."

---

# SDK Support

Fortunately,

Microsoft SDKs implement checkpointing automatically.

Developer responsibilities:

* Provide Blob Storage connection
* Call UpdateCheckpoint()

The SDK manages everything else.

---

# Blob Storage for Checkpoints

Checkpoint data must be stored somewhere.

The Event Hub SDK uses Azure Blob Storage.

Architecture

```text
Consumer

↓

SDK

↓

Blob Storage

↓

Checkpoint
```

Only offsets are stored.

Not the events themselves.

---

# Blob Container

A Blob Container is required.

Example

```text
Storage Account

↓

Container

↓

checkpoints
```

The SDK creates blobs inside this container.

---

# Multiple Consumer Groups

Each Consumer Group has independent checkpoints.

Example

```text
Consumer Group A

Checkpoint

Offset 100
```

```text
Consumer Group B

Checkpoint

Offset 350
```

```text
Consumer Group C

Checkpoint

Offset 800
```

Each application progresses independently.

---

# Message Retention Reminder

Remember

Events remain in Event Hub only for the configured retention period.

Example

```text
Retention

7 Days
```

Consumers must finish reading within that time.

Otherwise

Older events disappear permanently.

---

# Receiving Events using .NET SDK

The instructor demonstrates receiving events using the Azure SDK.

---

# Create Console Application

```bash
dotnet new console
```

---

# Install Packages

```bash
dotnet add package Azure.Messaging.EventHubs

dotnet add package Azure.Messaging.EventHubs.Processor

dotnet add package Azure.Storage.Blobs

dotnet restore
```

---

## Why Azure.Storage.Blobs?

Because checkpointing requires Blob Storage.

The SDK writes checkpoint information into Blob Storage automatically.

---

# Required Configuration

The receiver application needs four configuration values.

```text
Event Hub Connection String

Event Hub Name

Blob Storage Connection String

Blob Container Name
```

---

# Required SDK Classes

The transcript uses three important SDK classes.

## EventProcessorClient

Main class responsible for:

* Receiving events
* Managing partitions
* Load balancing
* Checkpointing

Think of it as the heart of the Event Hub consumer application.

---

## BlobContainerClient

Responsible for connecting to Azure Blob Storage.

The Event Processor uses it internally to save checkpoints.

---

## EventHubConsumerClient

Represents the Consumer Group that will read events.

The demo uses

```text
Default Consumer Group

$Default
```

Every Event Hub automatically contains a Consumer Group named

```text
$Default
```

---

# Azure Portal

Consumer Groups are configured here.

```text
Namespace

↓

Event Hub

↓

Consumer Groups
```

Default

```text
$Default
```

You can create additional Consumer Groups if needed.

---

# Event Processing Flow

The SDK creates an Event Processor.

```text
BlobContainerClient

+

Consumer Group

+

Connection String

↓

EventProcessorClient
```

---

# Event Handlers

Two handlers are registered.

## ProcessEventHandler

Called whenever an event arrives.

Responsibilities

* Receive event
* Decode data
* Process event
* Update checkpoint

---

## ProcessErrorHandler

Called whenever an error occurs.

Responsibilities

* Log errors
* Handle failures
* Continue processing

---

# Processing an Event

The ProcessEventHandler receives

```text
ProcessEventArgs
```

The application then

* Reads EventData
* Decodes UTF-8 bytes
* Displays message
* Updates checkpoint

---

# UpdateCheckpoint()

One of the most important SDK methods.

```text
UpdateCheckpointAsync()
```

Purpose

Save latest processed offset.

---

# Demo Behavior

The instructor updates the checkpoint

After **every single event**.

Example

```text
Receive Event

↓

Process Event

↓

UpdateCheckpoint
```

---

# Production Recommendation

Updating checkpoints after every event is **not always recommended**.

Why?

Checkpoint operations require storage writes.

Better approach

Update periodically.

Examples

* Every 5 minutes
* Every 100 events
* Every 1000 events

Depends entirely on business requirements.

---

# Blob Storage Setup

Create

```text
Storage Account
```

Inside it

```text
Blob Container

↓

checkpoints
```

The application stores offsets here.

---

# Connection Strings

Receiver requires

## Event Hub Connection String

Must include

```text
Listen Permission
```

---

## Blob Storage Connection String

Retrieved from

```text
Storage Account

↓

Access Keys

↓

Connection String
```

---

# Common Demo Error

Initially,

The receiver application fails.

Reason

The connection string belongs to

```text
my-sender
```

That policy only has

```text
Send
```

permission.

Receiving events requires

```text
Listen
```

permission.

---

# Fix

Create another Shared Access Policy.

Example

```text
my-receiver
```

Permissions

```text
Listen
```

Copy its connection string.

Replace

```text
Sender Connection String
```

with

```text
Receiver Connection String
```

Run application again.

---

# Successful Output

The demo successfully receives

* Events sent by the .NET Producer
* Events sent by Logic Apps

Example output

```text
Hello World 5832

Hello World 7419

Event 1

Event 2

Event 3
```

This proves

* Producer works
* Consumer works
* SDK receives asynchronously
* Checkpointing works correctly

---

# Receiving Flow Summary

```text
Producer

↓

Azure Event Hub

↓

Consumer Group ($Default)

↓

EventProcessorClient

↓

ProcessEventHandler

↓

Decode Event

↓

Business Logic

↓

UpdateCheckpoint()

↓

Blob Storage
```

---

# Best Practices

### Use one Consumer per Partition

Provides optimal parallel processing.

---

### Always Enable Checkpointing

Without checkpoints,

Consumers restart from earlier offsets, leading to duplicate processing.

---

### Store Checkpoints in Blob Storage

This is the recommended Azure architecture and is supported directly by the SDK.

---

### Avoid Updating Checkpoints Too Frequently

Checkpointing every event increases storage operations.

Choose an interval appropriate for your workload.

---

### Use Separate Consumer Groups for Different Applications

Each application should have its own independent view of the event stream.

---

### Apply Least Privilege

Use a **Listen** Shared Access Policy for consumers and a **Send** policy for producers.

Avoid using the administrator key (`RootManageSharedAccessKey`) in production.

---

# Key Takeaways (Quick Revision)

| Concept                     | Key Points                                                                                           |
| --------------------------- | ---------------------------------------------------------------------------------------------------- |
| **Event Consumer**          | Application or service that reads events from an Event Hub.                                          |
| **Consumer Group**          | Independent view of the event stream; each application should typically have its own Consumer Group. |
| **Consumers vs Partitions** | Ideally, one consumer per partition for maximum scalability.                                         |
| **Offset**                  | Unique position of an event within a partition; tracked independently per partition.                 |
| **Checkpointing**           | Saves the latest processed offset so consumers can resume after failures.                            |
| **Checkpoint Storage**      | Managed by the client SDK and typically stored in Azure Blob Storage.                                |
| **EventProcessorClient**    | Main SDK class for receiving events, partition management, and checkpointing.                        |
| **BlobContainerClient**     | Connects to Blob Storage where checkpoints are stored.                                               |
| **UpdateCheckpointAsync()** | Saves processing progress; avoid calling it too frequently in production.                            |
| **Receiver Permissions**    | Consumer connection strings must include **Listen** permission.                                      |

---

# Azure Event Hubs – Detailed Study Notes (Part 4)

## Event Capture, Auto Inflate, Geo Disaster Recovery, Additional Features, Best Practices, Exam Tips & Final Revision

*(Continuation of Parts 1–3)*

---

# Additional Features of Azure Event Hubs

Up to this point, we have learned how to:

* Create an Event Hub Namespace
* Create Event Hubs
* Configure partitions
* Send events
* Receive events
* Use Consumer Groups
* Implement Checkpointing

Now let's explore the advanced features available in Azure Event Hubs.

---

# Event Capture

One of the most powerful features of Azure Event Hubs.

## Definition

**Event Capture** automatically captures incoming events from an Event Hub and stores them in Azure Storage for long-term retention.

Instead of events disappearing after the retention period (1–7 days), Event Capture saves them permanently.

---

## Why Event Capture?

Normally, Event Hubs only stores events temporarily.

Example:

```text
Retention = 7 Days
```

After seven days:

```text
Old Events
      ↓
Deleted Automatically
```

If your organization wants to:

* Keep historical data
* Perform analytics later
* Archive all incoming events
* Meet compliance requirements

then Event Capture is the ideal solution.

---

# Normal Event Flow

Without Event Capture:

```text
Applications
      │
      ▼
Azure Event Hub
      │
      ▼
Consumers
```

After the retention period:

```text
Events Deleted
```

---

# Event Capture Flow

With Event Capture enabled:

```text
Applications
      │
      ▼
Azure Event Hub
      │
      ├────────────► Consumers
      │
      ▼
Azure Blob Storage

(Long-Term Storage)
```

The same event can:

* Be processed immediately by consumers
* Be permanently stored for future use

---

# Where is Event Capture Configured?

Navigate to:

```text
Event Hub

↓

Capture
```

The instructor also points out:

When creating the Event Hub, Azure asks whether Capture should be enabled.

During the demo, Capture was initially disabled and configured later.

---

# Enabling Event Capture

Turn

```text
Capture

ON
```

Azure then asks for several configuration settings.

---

# Capture Window

Azure determines when to create files based on:

## Time Window

Example:

```text
1 Minute
```

Every minute, Azure writes captured events into storage.

---

## Size Window

Example:

```text
100 MB
```

If captured data reaches the specified size before the time interval expires, Azure creates the file immediately.

---

## Important Rule

Capture works using **either** condition.

Whichever occurs first.

Example:

```text
1 Minute

OR

100 MB
```

If:

* One minute passes → Capture file is created.
* 100 MB is reached first → Capture file is created immediately.

---

# Empty Files

Azure provides an option:

```text
Do Not Emit Empty Files
```

Meaning:

If no events arrive during the configured time window:

Without this option:

```text
Empty Capture File Created
```

With this option enabled:

```text
No File Created
```

This helps avoid unnecessary empty files in storage.

---

# Capture Provider

Captured events can be stored in:

* Azure Blob Storage
* Azure Data Lake Storage Gen1 (as mentioned in the transcript)

The demo uses:

```text
Azure Blob Storage
```

---

# Selecting Storage

Configuration includes:

```text
Storage Account

↓

Blob Container
```

Example:

```text
Storage Account

↓

Container

↓

demo
```

---

# Folder Structure

Azure automatically organizes captured files.

Example hierarchy:

```text
Namespace

↓

Event Hub

↓

Year

↓

Month

↓

Day

↓

Hour

↓

Minute

↓

Capture File
```

The naming pattern is configurable.

---

# File Format

Captured data is stored in:

```text
Apache Avro
```

---

# What is Avro?

Avro is an Apache data serialization format designed for:

* Big Data
* Efficient storage
* Fast processing
* Distributed systems

Advantages:

* Compact binary format
* Schema support
* High performance
* Works well with analytics tools

---

# Why Avro?

Compared to plain text formats:

Advantages:

* Smaller file sizes
* Faster reading
* Faster writing
* Better compression
* Optimized for analytical workloads

---

# Event Capture Architecture

```text
Applications

↓

Azure Event Hub

↓

Capture

↓

Azure Blob Storage

↓

Avro Files
```

---

# Analytics on Captured Data

Once events are stored in Blob Storage, many Azure services can process them.

Examples:

* Azure Data Factory
* Azure Databricks
* Azure Synapse Analytics
* Apache Spark
* Custom ETL Pipelines

The instructor specifically mentions Azure Data Factory support for Avro.

---

# Long-Term Retention

Without Capture:

```text
1–7 Days
```

With Capture:

```text
Years

(if storage allows)
```

Retention now depends on your storage lifecycle policies rather than Event Hubs.

---

# Auto Inflate

Previously introduced during Namespace creation.

Let's examine it in more detail.

---

## Definition

Auto Inflate automatically increases Throughput Units as traffic grows.

Think of it as automatic performance scaling.

---

# Without Auto Inflate

```text
Traffic Increases

↓

Throughput Unit Still = 1

↓

Possible Bottleneck
```

---

# With Auto Inflate

```text
Traffic Increases

↓

Azure Detects Load

↓

Throughput Units Increase

↓

Application Continues Processing
```

---

# Benefits

* Automatic scaling
* Cost optimization
* No manual intervention
* Handles temporary spikes

---

# Example

Morning:

```text
1 TU
```

Afternoon traffic spike:

```text
5 TU
```

Night:

```text
1 TU
```

Azure adjusts capacity based on demand.

---

# When to Use Auto Inflate

Ideal for:

* Variable workloads
* IoT devices
* Web applications
* Seasonal traffic
* Event-driven systems

---

# When Fixed Throughput is Better

Choose fixed Throughput Units when:

* Performance must remain predictable.
* Dedicated capacity is required.
* Applications have strict latency requirements.

---

# Geo Disaster Recovery

Another enterprise feature.

---

## Purpose

Protect Event Hubs from regional outages.

If one Azure region becomes unavailable, another region can take over.

---

# Example

Primary Region

```text
North Europe
```

Secondary Region

```text
West Europe
```

If North Europe fails:

```text
Applications

↓

Secondary Region

↓

Continue Running
```

---

# Benefits

* High availability
* Disaster recovery
* Business continuity
* Reduced downtime

---

# Monitoring

Azure Monitor provides metrics at two levels.

---

## Namespace Metrics

Monitor:

* Incoming Requests
* Throughput
* Messages
* Overall activity

---

## Event Hub Metrics

Monitor a specific Event Hub.

Useful for:

* Troubleshooting
* Performance tuning
* Capacity planning

---

# Security

Authentication uses:

```text
Shared Access Signatures (SAS)
```

Permissions:

* Send
* Listen
* Manage

---

# Best Practice

Create separate policies.

Example:

```text
Producer

↓

Send Only
```

```text
Consumer

↓

Listen Only
```

Avoid:

```text
RootManageSharedAccessKey
```

for production applications.

---

# Azure SDK Advantages

The instructor repeatedly emphasizes how easy Microsoft SDKs make Event Hubs.

SDK features include:

* Automatic retries
* Batch sending
* Checkpointing
* Partition management
* Event processing
* Error handling
* Blob Storage integration

This allows developers to focus on business logic rather than infrastructure.

---

# Logic Apps Integration

Logic Apps can send events with minimal configuration.

Advantages:

* No coding
* Easy integration
* Built-in connectors

Limitation:

For high-volume streaming, Logic Apps may become expensive.

For large-scale ingestion, consider:

* Azure Functions
* Custom SDK applications
* Other scalable compute services

---

# End-to-End Architecture

```text
                    Producers
      (Apps, APIs, IoT Devices, Logic Apps)
                        │
                        ▼
              Azure Event Hubs Namespace
                        │
            ┌───────────┴───────────┐
            ▼                       ▼
      Event Hub A              Event Hub B
            │
      Partitions (1–32)
            │
      ┌─────┼─────┬─────┐
      ▼     ▼     ▼     ▼
 Consumer Consumer Consumer Consumer
            │
     Consumer Groups
            │
     Checkpointing
            │
      Azure Blob Storage
            │
            ▼
      Analytics / Dashboards
      Data Factory / Databricks
            │
            ▼
      Long-Term Storage (Event Capture)
```

---

# Azure Event Hubs Workflow Summary

### Step 1

Create an Event Hubs Namespace.

↓

### Step 2

Create one or more Event Hubs.

↓

### Step 3

Configure partitions.

↓

### Step 4

Applications send events using:

* AMQP
* HTTP
* Kafka

↓

### Step 5

Events are stored temporarily.

↓

### Step 6

Consumers read events using Consumer Groups.

↓

### Step 7

Consumers save checkpoints in Azure Blob Storage.

↓

### Step 8

(Optional)

Enable Event Capture for permanent storage.

↓

### Step 9

Analytics platforms process captured data.

---

# Interview Questions

### Q1. What is Azure Event Hubs?

A fully managed **Big Data event streaming platform** capable of ingesting millions of events per second.

---

### Q2. Difference between Event Hub and Namespace?

**Namespace**

* Logical container
* Holds multiple Event Hubs
* Shared throughput, pricing, authentication, networking

**Event Hub**

* Represents a single stream of events.

---

### Q3. What is a Partition?

A subdivision of an Event Hub that enables parallel processing and scalability while maintaining event order within that partition.

---

### Q4. Can partition count be changed?

❌ No.

It must be selected when creating the Event Hub.

---

### Q5. What is a Consumer Group?

An independent view of the event stream, allowing different applications to read the same events without affecting each other.

---

### Q6. What is an Offset?

The position of an event within a partition.

---

### Q7. What is Checkpointing?

Saving the latest processed offset so processing can resume after failures without rereading all events.

---

### Q8. Where are checkpoints stored?

Typically in **Azure Blob Storage**, managed by the Event Hubs SDK.

---

### Q9. What is Event Capture?

A feature that automatically writes incoming events to Azure Blob Storage (or supported storage) in **Apache Avro** format for long-term retention.

---

### Q10. What is Auto Inflate?

Automatic scaling of Throughput Units based on traffic.

---

# Best Practices

* Plan the partition count carefully—it cannot be changed later.
* Use **Partition Keys** whenever event ordering matters.
* Prefer **one consumer per partition**.
* Assign **one Consumer Group per application**.
* Store checkpoints in **Azure Blob Storage**.
* Update checkpoints periodically rather than after every event unless your workload requires it.
* Use **least-privilege Shared Access Policies** (`Send` for producers, `Listen` for consumers).
* Avoid using `RootManageSharedAccessKey` in production.
* Enable **Event Capture** if events must be retained longer than the Event Hub retention period.
* Use **Auto Inflate** for workloads with fluctuating traffic.

---

# Memory Tricks (Quick Recall)

| Topic              | Memory Aid                                            |
| ------------------ | ----------------------------------------------------- |
| **Namespace**      | 📁 Folder that contains Event Hubs                    |
| **Event Hub**      | 🌊 One stream of events                               |
| **Partition**      | 🚦 Lanes on a highway for parallel traffic            |
| **Partition Key**  | 🏷️ Keeps related events in the same lane             |
| **Producer**       | 📤 Sends events                                       |
| **Consumer**       | 📥 Reads events                                       |
| **Consumer Group** | 👥 Separate "view" of the same stream                 |
| **Offset**         | 📍 Bookmark showing an event's position               |
| **Checkpoint**     | 💾 Save progress so you can resume later              |
| **Blob Storage**   | 🗄️ Stores checkpoint information                     |
| **Event Capture**  | 📦 Permanently archives events as Avro files          |
| **Auto Inflate**   | 📈 Automatically increases throughput when load grows |
| **Geo Recovery**   | 🌍 Fail over to another Azure region                  |

---

# Final Exam Revision Table

| Feature                    | Purpose                                                            |
| -------------------------- | ------------------------------------------------------------------ |
| **Azure Event Hubs**       | Real-time event ingestion and streaming platform                   |
| **Namespace**              | Logical container for Event Hubs                                   |
| **Event Hub**              | Single event stream                                                |
| **Partitions**             | Parallel processing and scalability                                |
| **Partition Key**          | Preserves ordering by routing related events to the same partition |
| **Throughput Units**       | Defines ingestion and processing capacity                          |
| **Auto Inflate**           | Automatically scales Throughput Units                              |
| **Producer**               | Sends events                                                       |
| **Consumer**               | Reads events                                                       |
| **Consumer Group**         | Independent read position for each application                     |
| **Offset**                 | Position of an event within a partition                            |
| **Checkpoint**             | Saves consumer progress                                            |
| **Blob Storage**           | Stores checkpoint data                                             |
| **Message Retention**      | Temporary storage of events (1–7 days depending on tier)           |
| **Event Capture**          | Archives events to Blob Storage in Avro format                     |
| **Geo Recovery**           | Protects against regional failures                                 |
| **Shared Access Policies** | Controls Send, Listen, and Manage permissions                      |

---

## 🎉 Complete Azure Event Hubs Study Guide Finished
