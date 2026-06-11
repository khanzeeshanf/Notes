# Azure Storage Services Notes

## Introduction
In this session, we explore the core storage services available in Microsoft Azure, focusing on options for unstructured and semi-structured data.
<img width="1024" height="1536" alt="Azure storage service-and blob" src="https://github.com/user-attachments/assets/cb8281a1-892f-446c-9399-522abc58c862" />

## Data Classification
To understand storage, we first classify data into three categories:
* **Structured Data:** Highly organized, follows a specific schema, and typically used in relational databases where relationships between tables can be defined.
* **Semi-structured Data:** Lacks a strict schema. Rows within a table do not need identical properties, though they often share a common key (like an ID). These are often referred to as NoSQL databases.
* **Unstructured Data:** Does not follow any structure. Examples include images, movies, application binary files, and text files.

* **Storage Tiers:** Optimized based on access frequency:
    * **Hot:** For frequently accessed data (best performance).
    * **Cool:** For less frequently accessed data (lower performance/availability, but cost-effective).
    * **Archive:** For long-term backups (lowest price, but retrieval may take hours).


1- Tier transition rules (auto-tiering with policies)
2- Archive tier requires rehydration (Cool → Hot) before read (5-15 hours)
3- Cost optimization: Use Azure Storage Analytics + tiering policies
4- Lifecycle management policies for automated tiering
5- Read access pricing differences across tiers



## Azure Storage Services

### 1. Azure Blob Storage
* **Purpose:** Designed for storing unstructured data (blobs = Binary Large Objects).
  
| Aspect     | Details                                                                            |
| ---------- | ---------------------------------------------------------------------------------- |
| What it is | Object store for text and binary data                                 |
| Access     | HTTP/HTTPS from anywhere globally                                     |
| Data Type  | Massive amounts of unstructured data                                  |
| Blob Types | Block blobs (documents, media), Page blobs (random access), Append blobs (logging) |

## Use Cases
* Images/documents served directly to browser
* Streaming video/audio files
* Distributed access for text/binary files
* Backup data storage
* Data for analysis

* **Organization:** Blobs are stored in containers (buckets).

## Blob Hierarchy: Storage Account → Container → Blob
```
Storage Account
    └── Container 1
        ├── Blob A (file1.jpg)
        ├── Blob B (file2.pdf)
        └── Blob C (file3.mp4)
    └── Container 2
        ├── Blob D (data1.json)
        └── Blob E (data2.csv)
```
| Level           | Purpose                                                       | Key Details                                                                                                                                                                                                                 |
| --------------- | ------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Storage Account | Top-level namespace for all storage resources learn.microsoft | -  Unlimited containers per account logicmonitor-  Provides unified authentication (account key)-  Global unique name (<accountname>.blob.core.windows.net)-  Defines access tier, encryption, networking settings          |
| Container       | Logical grouping/organization for blobs        | -  Unlimited blobs per container -  500 TB max per container [FAANG note]-  Set access level (private/public)-  Apply blob policies at container level-  Namespace: <account>.blob.core.windows.net/<container> |
| Blob            | Individual file/object stored                  | -  Max 500 GB per blob (block blobs)-  Three types: Block, Page, Append-  URL: <account>.blob.core.windows.net/<container>/<blob>-  Metadata (name-value pairs)-  ETag for versioning/concurrency                           |

## What is a Lease?
A lease is a lock-like status that prevents anybody except the lease holder from writing to a blob. It implements pessimistic concurrency for distributed locking
| Lease Type     | Duration      | Use Case                                                  |
| -------------- | ------------- | --------------------------------------------------------- |
| Finite Lease   | 15–60 seconds | Temporary exclusive access, auto-renew required  |
| Infinite Lease | Indefinite    | Exclusive lock until explicitly released       |


##  CDN Integration for Global Delivery

Azure CDN caches static content from Blob Storage at edge locations worldwide, reducing latency and handling high traffic load

## Immutable Storage (WORM – Write Once Read Many)
WORM = Write Once, Read Many. Data written to storage is immutable – no changes can occur.
Critical: Even account administrators cannot modify or delete immutable data.

`mmutable storage prevent ransomware?`
Data cannot be encrypted/modified even if attacker has admin credentials



### 2. Azure Queue Storage
* **Purpose:** Stores small messages to enable scalable, asynchronous application processing.
* **Function:** Offloads front-end applications by allowing background services to process tasks at their own pace.

### 3. Azure Table Storage
* **Purpose:** A NoSQL database for semi-structured data.
* **Key Features:** No schemas, no joins, and no foreign keys. It is highly scalable, capable of serving petabytes of data with millisecond access times using compound keys.

| Aspect     | Details                                                                    |
| ---------- | -------------------------------------------------------------------------- |
| What it is | Messaging store for async communication between applications  |
| Capacity   | Stores large number of messages                               |
| Access     | HTTP/HTTPS from anywhere                                      |
| Pattern    | Producer-Consumer, Load Leveling                              |



### 4. Azure File Storage
* **Purpose:** Provides fully managed file shares in the cloud accessible via the SMB protocol.
* **Use Cases:** Ideal for extending on-premise file shares or "lift-and-shift" scenarios where existing applications need to move to the cloud without redesigning for blob storage.

### 5. Azure Disk Storage
* **Purpose:** Provides persistent, high-performance disk storage for virtual machines (Windows or Linux).
* **Options:** Available in HDD or SSD types with different performance tiers. Disks can be **unmanaged** (managed by the customer as a file in blob storage) or **managed** (fully managed by Microsoft).

## Azure Storage Account
* An **Azure Storage Account** is a centralized container that hosts all the services mentioned above (Blob, File, Queue, Table). 
* It offers high durability (up to 11 nines of data durability) and is highly scalable for large-scale data storage needs.

## Summary
* **Blob Storage:** General-purpose file storage.
* **File Storage:** Shared file access via SMB.
* **Queue Storage:** Asynchronous message processing.
* **Table Storage:** Scalable NoSQL for semi-structured data.
* **Disk Storage:** Persistent storage for VMs.
