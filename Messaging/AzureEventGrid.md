# Study Notes: Introduction to Azure Event Grid

---
<img width="1408" height="768" alt="Gemini_Generated_Image_agxl3cagxl3cagxl" src="https://github.com/user-attachments/assets/1274c75e-05c2-43c1-8dc4-e8e5521afa00" />

## 1. Overview of Azure Event Grid

Azure Event Grid is a **fully managed, highly scalable, and reliable event routing service**. It is designed for building real-time or near-real-time applications that need to react immediately to events happening within Azure or from non-Azure (custom) services.

---

## 2. Core Concepts & Architecture

To understand Event Grid, you must know its five foundational components:

* **Event:** The actual description or notification of what just happened.
* **Event Source:** The location or service where the event took place.
* *Examples:* Azure Blob Storage, Resource Groups, Azure Subscriptions, Event Hubs, Media Services, and IoT Hubs.


* **Topic:** A RESTful endpoint where event sources (especially custom applications) send events.
* **Event Subscription:** The configuration or routing mechanism that defines which events a subscriber wants to receive.
* **Event Handler:** The application, service, or endpoint that receives and processes the event from the subscription.
* *Serverless:* Azure Functions.
* *Integration:* Logic Apps, Azure Data Factory (e.g., triggering ETL workflows when files arrive).
* *Buffering/Queues:* Event Hubs, Storage Queues.
* *Generic:* Webhooks (any custom HTTP endpoint).



---

## 3. Key Scenarios, Benefits, & Capabilities

### Common Scenarios

* **Serverless Architectures:** Instantly react to infrastructure changes, such as processing an image the exact millisecond it hits an Azure Blob Storage container.
* **Ops Automation:** Monitor events at the Resource Group or Subscription level to trigger automated diagnostic or infrastructure scripts via Azure Automation.
* **Application Integration:** Connect disparate applications seamlessly by publishing custom events to specialized Event Grid topics.

### Key Benefits & Capabilities

| Feature | Details |
| --- | --- |
| **Simplicity** | Set up routing with just a few clicks in the Azure Portal; no complex plumbing required. |
| **Advanced Filtering** | Filter by event type, prefix, or suffix out of the box so handlers only process relevant data. |
| **Fan-Out Capability** | A single event can be broadcast to multiple distinct subscribers simultaneously. |
| **High Throughput** | Capable of routing millions of events per second with virtually zero delay. |
| **Reliability (Dead-Letter/Retries)** | If an event handler fails, Event Grid will retry sending the event for up to **24 hours using an exponential back-off strategy**. |
| **Cost-Effective** | Pay-per-event pricing model. Extremely inexpensive at roughly **$0.60 per 1 million operations**. |

---

## 4. Step-by-Step Technical Demos

### Demo 1: Consuming Built-in Azure Events (Blob Storage to Logic App)

This demo shows how to capture native Azure infrastructure events without writing code to poll the resource.

1. **Prerequisite Check (Crucial):** Before using Event Grid, verify it is enabled at the subscription level.
* Go to **Subscriptions** $\rightarrow$ Select your Subscription $\rightarrow$ **Resource Providers** $\rightarrow$ Find `Microsoft.EventGrid` $\rightarrow$ Ensure it is **Registered**. If not registered globally, you will not receive events.


2. **Resource Setup:** Create an Azure Storage Account and an Azure Logic App.
3. **Logic App Trigger Configuration:**
* Use the built-in Event Grid trigger: **"When a resource event occurs"**.
* Authenticate via user account or Service Principal.
* Define parameters: Select Subscription, Resource Type (`Microsoft.Storage.StorageAccounts`), Resource Name, and Event Type (`Microsoft.Storage.BlobCreated`).


4. **Testing Execution:** Uploading a file into a storage container triggers the Logic App instantly.

> ⚠️ **Critical Architecture Warning: Circular Dependencies**
> By default, an unfiltered storage event trigger fires on *any* container in that storage account. If your Logic App processes a file and writes an output file back to the same storage account, it will fire an infinite loop, burning through execution costs.
> **Solution:** Always implement a **Prefix Filter** in the trigger settings (e.g., limiting the scope strictly to `/blobServices/default/containers/demo2`) to ensure you only track a single dedicated container.

---

### Demo 2: Publishing Custom Events to a Custom Topic

This demo outlines how to push events from a custom application scenario into Event Grid using REST endpoints.

1. **Create an Event Grid Topic:** Create a new custom topic (e.g., `newcars`) in your resource group and region. This generates a unique **Topic Endpoint URL**.
2. **Authentication:** Access the **Access Keys** blade of your custom topic to copy the Shared Access Signature (SAS) token / key.
3. **Publishing via Client (Logic App Example):**
* Create a Logic App initialized by an HTTP request trigger.
* Add an action step: **Azure Event Grid Publish** $\rightarrow$ **Publish Event**.
* Provide the **Topic Endpoint URL** and the **Access Key**.
* Construct the JSON payload containing the mandatory fields:
* `ID` (typically generated dynamically via a GUID expression).
* `Subject` (e.g., `newcar`).
* `Event Type`.
* `Data` (The custom object payload, e.g., `{"car": "Audi"}`).





---

### Demo 3: Implementing Event Subscriptions & Fan-Out

This demo illustrates how to distribute a single event to multiple independent downstream consumers.

1. **Subscriber 1 (Webhook/Logic App):**
* Create a destination Logic App utilizing an HTTP trigger. Copy its unique webhook URL.
* Go to your custom Event Grid Topic, click **+ Event Subscription**, choose **Web Hook** as your endpoint type, and paste the URL.


2. **Subscriber 2 (Storage Queue - Fan-Out Scenario):**
* Create an Azure Storage Queue (e.g., `newcars`).
* Go back to the same custom Event Grid Topic and add a *second* subscription.
* Select **Storage Queue** as the endpoint type, point it to your storage account, and select the queue.


3. **Result:** When the custom app publishes a single event to the topic endpoint, Event Grid automatically duplicates and routes it to both the Webhook Logic App and the Storage Queue instantaneously.
