# Lab Notes: Deep Dive into Azure Table Storage

## 1. Overview & Architecture

**Azure Table Storage** is a highly scalable, schema-less NoSQL key-value/attribute store optimized for large-scale, unstructured datasets. It operates as a budget-friendly managed sub-service within an Azure Storage Account.
<img width="1024" height="1536" alt="Storage table" src="https://github.com/user-attachments/assets/4e01c199-9fc7-4949-abbc-62dbe6fb9a2b" />

### Structural Hierarchy

```
[Storage Account]
       └── [Tables] (Collections of entities, e.g., 'users', 'demo')
                └── [Entities] (Rows of data, max 1MB per entity)
                         └── [Properties] (Key-Value pairs, max 255 columns)

```

### Scalability & Boundaries

* **Storage Account Capacity:** Can store up to 500 TB of semi-structured data globally.
* **Account Throughput Limit:** 20,000 operations per second across the *entire* account (assuming a baseline 1 KB row size).
* **Table Throughput Limit:** 2,000 operations per second per individual table.

### System Mandatory Fields

Every entity inserted into Table Storage requires three default system properties:

1. **PartitionKey:** Defines the logical partition or shard to group similar data. Crucial for scaling.
2. **RowKey:** Unique string identifier for the entity *within* its specific partition.
3. **Timestamp:** Automatically added and maintained by Azure for version auditing (does not allow manual user modification).

> ⚠️ **The 255-Column Limit:** An entity can support a maximum of 255 properties (columns). Because the three system properties count against this threshold, you have a maximum of **252 user-defined properties** remaining.

---

## 2. NoSQL Philosophy: Schema-less Engineering

Azure Table Storage enforces no formal structure beyond requiring a `PartitionKey` and `RowKey`.

### Key Behaviors

* **Row Heterogeneity:** Row A can have `Name`, `Surname`, and `Age`. Row B can omit `Age` completely and introduce `Country` or `Address`.
* **Null Attributes:** When columns diverge across rows, missing data is simply treated as empty or null rather than breaking table integrity.
* **No Table Joins:** Cross-table relational joins do not exist. Data structures must be generalized or denormalized.

### Indexing and Optimization (The Full Scan Danger)

* The combination of **`PartitionKey` + `RowKey**` acts as a clustered index.
* Point queries utilizing both keys are highly optimized and instantaneous.
* **Warning:** Querying by any custom property outside the primary keys forces a **Full Table Scan**, drastically lowering execution performance and inflating processing charges on vast datasets.

---

## 3. Azure Table Storage vs. Cosmos DB (Table API)

Microsoft markets the **Azure Cosmos DB for Table** as the premium tier upgrade over standard Azure Table Storage.

| Feature / Metric | Azure Table Storage | Azure Cosmos DB (Table API) |
| --- | --- | --- |
| **Latency** | Fast, but provides no SLA guarantees. | Guaranteed single-digit millisecond latency (reads/writes). |
| **Throughput Caps** | 20k ops/sec per account / 2k per table. | Variable / Scale-on-demand past 10+ million ops/sec. |
| **Global Distribution** | Limited to 1 primary region (+ 1 read-only secondary). | Fully turn-key multi-region write replication. |
| **Indexing** | Limited exclusively to `PartitionKey` and `RowKey`. | Automatic profiling index on all data attributes. |
| **Cost Profile** | **Ultra-cheap.** Pay purely for storage and metrics used. | **Premium.** Billed on a reserved capacity or autoscale RU/s model. |

---

## 4. Multi-Platform Practical Integrations

### A. Low-Code Integration: Azure Logic Apps

Logic Apps utilize standard connectors to build serverless workflows over data.

* **Target Action:** `Insert or Merge Entity` (An "Upsert" pattern). It safely updates an entity if matching primary keys exist, or creates a new entry if they are absent.
* **Payload Format:** Accepts a standard flat JSON dictionary representing custom columns:

```json
{
  "name": "Adam",
  "surname": "Doe",
  "age": 30
}

```

---

### B. Automation Scripting: PowerShell

PowerShell relies on the contextual link of a Storage Account to automate resource metadata tables.

```powershell
# 1. Store configuration metadata definitions
$rg = "tablestorage-intro"
$storageName = "amdemostorage1"

# 2. Extract and establish storage structural context
$storageAccount = Get-AzStorageAccount -ResourceGroupName $rg -Name $storageName
$ctx = $storageAccount.Context

# 3. Deploy new storage structures and reference objects
New-AzStorageTable -Name "users" -Context $ctx
$table = Get-AzStorageTable -Name "users" -Context $ctx

# 4. Insert data using custom properties
$infraProperties = @{"Username"="Chris"; "ID"=1042; "State"="Active"}
Add-AzTableEntity -Table $table -PartitionKey "Partition1" -RowKey "Row001" -Property $infraProperties

# 5. Extract specific targeted queries (Efficient Point Lookup)
Get-AzTableEntity -Table $table -PartitionKey "Partition1" -RowKey "Row001"

```

---

### C. Application Code: .NET Console Implementation

Modern applications use unified SDKs (`Azure.Data.Tables`) that support targeting either standard Table Storage or Cosmos DB with identical logic.

```csharp
using System;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;

namespace TableStorageSample
{
    // Define custom entities by implementing ITableEntity
    public class CustomerEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // Map to Last Name
        public string RowKey { get; set; }       // Map to First Name
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        
        // Custom domain properties
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }

    class Program
    {
        private const string ConnectionString = "DefaultEndpointsProtocol=https;AccountName=...";
        private const string TableName = "demothree";

        static async Task Main(string[] args)
        {
            // Establish the unified service client object
            TableServiceClient serviceClient = new TableServiceClient(ConnectionString);
            TableClient tableClient = serviceClient.GetTableClient(TableName);
            await tableClient.CreateIfNotExistsAsync();

            // Instantiate object details
            CustomerEntity newCustomer = new CustomerEntity()
            {
                PartitionKey = "Harp",
                RowKey = "Walter",
                Email = "walter.h@example.com",
                PhoneNumber = "555-0199"
            };

            // Execution Step 1: Upserting data safely
            await tableClient.UpsertEntityAsync(newCustomer, TableUpdateMode.Merge);
            Console.WriteLine("Entity action completed successfully.");

            // Execution Step 2: High-performance reading back
            Response<CustomerEntity> response = await tableClient.GetEntityAsync<CustomerEntity>("Harp", "Walter");
            CustomerEntity customer = response.Value;
            Console.WriteLine($"Retrieved Record: {customer.RowKey} {customer.PartitionKey}, Email: {customer.Email}");
        }
    }
}

```
