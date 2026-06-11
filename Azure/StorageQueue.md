# Azure Queue Storage: Reference Notes

## Overview & Architecture
<img width="1024" height="1536" alt="StorageQueue" src="https://github.com/user-attachments/assets/386dcbd7-3198-42d8-b664-a781805cb09a" />

Azure Queue Storage is a service designed for storing and processing large numbers of messages. It exists as a sub-service within an **Azure Storage Account**. If you already use Azure Blob Storage, you automatically have access to Queue Storage.

### Hierarchy & Scale Limits

```
[Storage Account] 
       └── [Queues] (e.g., incoming, outgoing, returns)
                └── [Messages] (JSON, Text, Binary, etc.)

```

* **Storage Account Level**
* Inherits built-in security and high scalability.
* **Max Throughput:** 20,000 messages per second (assumes a standard 1 KB message size). This is a hard limit across the *entire* storage account.


* **Queue Level**
* A storage account can contain multiple queues, typically separated by business logic (e.g., `incoming-orders`, `returns`).
* **Capacity:** Up to 500 TB of data per queue (virtually limitless scalability).
* **Max Throughput:** 2,000 messages per second per individual queue.
* *Scale Strategy:* If you need to exceed 2,000 msgs/sec, partition your workload across multiple queues or multiple storage accounts.


* **Message Level**
* **Format:** Supports any data format (JSON, binary, text, CSV, etc.).
* **Size Limit:** Maximum **64 KB** per message.
* *Best Practice:* Keep messages lightweight. Send key identifiers/metadata in the message, and pull heavy data payloads directly from a database.



---

## Core Features & Behavior

### Time to Live (TTL)

* **Default TTL:** Messages remain in the queue for **7 days**. If not processed within this timeframe, they automatically expire and are deleted.
* **Infinite TTL:** You can configure messages to never expire by setting the TTL value to `-1` (use with caution).

### The "Hidden & Retry" Mechanism (Visibility Timeout)

To ensure reliable processing and prevent data loss, queues use a specific visibility lifecycle:

1. **De-queue & Hide:** When a client application requests a message, the queue service marks that message as **hidden** from all other clients and returns it along with a **pop receipt**.
2. **Processing:** * **Success:** The client finishes processing and uses the pop receipt to permanently delete the message from the queue.
* **Failure:** If the client crashes or encounters an error, it fails to delete the message.


3. **Visibility Timeout:** After a predefined timeout period, the hidden message automatically becomes **visible again** in the queue, allowing it to be retried by the same or a different client instance.

---

## Architecture Patterns & Use Cases

### 1. Load-Leveling (Flattening Spikes)

* **The Problem:** High traffic periods (e.g., 100+ auto-scaled web instances) can overwhelm and crash a backend database or API.
* **The Solution:** Place a queue between the web applications and the database. Applications dump requests into the queue instantly. A backend function handler then pulls messages at a steady, manageable rate that the database can comfortably handle.

### 2. Fan-Out & Competing Consumers

* **The Concept:** Multiple backend instances (like Azure Functions) read from the same queue simultaneously.
* **Behavior:** Scale your backend processing instances dynamically based on the queue size. Instances will pull messages independently and process them in parallel, safely accelerating throughput without duplicating work.

---

## Security & Authorization

Azure Queue Storage supports three primary methods of authentication:

* **Azure Active Directory (Azure AD / Entra ID):** *Recommended Best Practice.* Allows assigning fine-grained Role-Based Access Control (RBAC) roles to users or Managed Identities/service accounts.
* **Shared Access Signatures (SAS):** Generates delegated, time-limited access tokens for specific queues.
* **Account Key:** Functions like a root password for the entire storage account. Provides full access and should be handled with extreme care.
