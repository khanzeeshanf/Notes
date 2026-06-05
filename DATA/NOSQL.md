# NoSQL 
NoSQLdatabases are designed to manage large amounts of structured, semi-structured, and unstructured data with flexible schemas and high scalability.
<img width="1408" height="768" alt="nosql" src="https://github.com/user-attachments/assets/63698c65-576c-4cce-99f9-06dfb16ec8cc" />

- Do not rely on fixed tables or predefined schemas.
- Support flexible data models for diverse data types.
- Enable horizontal scaling for high performance.
- Well-suited for modern, data-intensive applications

## Challenges of NoSQL Databases
- Lack of standardization: Different NoSQL systems use different models and query languages.
- Relaxed ACID compliance: Some NoSQL databases follow eventual consistency, though many (like MongoDB) now support ACID transactions.
- Limited complex queries: Complex queries and joins are less efficient or handled differently compared to SQL databases.
- Narrow focus: Optimized for scalability and performance, but traditionally weaker in transaction-heavy systems.
- Management complexity: Distributed architecture (sharding, replication) can be difficult to manage.
- Maturity varies: Some systems may lack advanced enterprise features compared to relational databases.
- GUI tools: Tools exist but may not be as standardized as those for relational databases.

## Popular NoSQL Databases
NoSQL databases are designed to handle large-scale, flexible, and high-performance data storage for modern applications.
- `MongoDB`: Document-based database storing JSON-like documents, used for content management and product catalogs.
- `Redis`: In-memory key-value store for fast access, used for caching, real-time analytics, and session storage.
- `Cassandra`: Column-family store built for scalability and high availability, used for big data systems.
Neo4j: Graph database optimized for relationships, used for fraud detection and social networks.


## What is MongoDB?
- Open-source, document-oriented NoSQL database that stores data in BSON/JSON-like documents
- Schema-less design with dynamic schemas
- Uses collections (like tables) and documents (like rows)
- Popular for flexibility, horizontal scaling via sharding, and strong community support

## What is Azure Cosmos DB?

- Microsoft's globally distributed, multi-model NoSQL database service
- Offers multiple APIs: MongoDB, Core (SQL), Cassandra, Gremlin, Table
- Key differentiator: Guaranteed single-digit millisecond latency at any scale, 99.999% availability SLA
- Built for global distribution with automatic multi-region replication
| Aspect              | MongoDB                                 | Azure Cosmos DB                                                            |
| ------------------- | --------------------------------------- | -------------------------------------------------------------------------- |
| Provider            | MongoDB Inc. (open-source)              | Microsoft Azure                                                            |
| Global Distribution | Manual setup with replica sets          | Native, automatic multi-region replication scribd                          |
| SLA Coverage        | Database only (excludes infrastructure) | Full stack: database + infrastructure learn.microsoft                      |
| Consistency Models  | Eventually consistent                   | 5 tunable consistency levels (strong to eventual) scribd                   |
| Scaling             | Manual sharding required                | Automatic scaling and partitioning scribd+1                                |
| MongoDB API         | Native                                  | Emulates MongoDB wire protocol (not actual MongoDB engine) learn.microsoft |
| Cost                | More cost-effective                     | Premium pricing for enterprise features blog.everpuredata                  |


``In my production system, I chose Cosmos DB over MongoDB because we needed global distribution with users in India, US, and Europe. The automatic multi-region replication eliminated the complexity of managing MongoDB replica sets manually. The partition key strategy using /customerId gave us even distribution and avoided hot partitions.``

## MongoDB Structure
┌─────────────────────────────────────────┐
│  MongoDB Server (mongod)                │
│  (runs on localhost:27017 or Atlas)     │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  DATABASE (e.g., "ClinicDB")            │
│  Logical container, no physical boundary │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  COLLECTION (e.g., "Users")             │
│  Equivalent to SQL TABLE                │
│  Stores documents (no schema enforcement)│
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  DOCUMENT (e.g., single user record)    │
│  Equivalent to SQL ROW                  │
│  BSON format (JSON-like)                │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  FIELD (e.g., name, email, age)         │
│  Equivalent to SQL COLUMN               │
└─────────────────────────────────────────┘

MongoDB Storage Details
| Aspect        | How It Works                                                   |
| ------------- | -------------------------------------------------------------- |
| File Format   | .bson (Binary JSON) on disk                                    |
| Files         | <database>.0, <database>.1, etc. (2GB per file)                |
| Indexing      | B-Tree indexes stored separately                               |
| Sharding      | Data split into chunks (default 64MB) across shards            |
| Grouping      | By shard key (e.g., city, age) - manual setup                  |
| Embedded Data | Nested objects/arrays stored inside document (no joins needed) |

### Azure Cosmos DB Structure

┌─────────────────────────────────────────┐
│  Cosmos DB ACCOUNT                      │
│  (e.g., "myclinic-cosmos-account")      │
│  Global namespace, multi-region ready   │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  DATABASE (e.g., "ClinicDB")            │
│  Logical container (like MongoDB)       │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  CONTAINER (e.g., "Users")              │
│  Equivalent to MongoDB COLLECTION       │
│  ⚠️ REQUIRES partition key definition   │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  ITEM (e.g., single user record)        │
│  Equivalent to MongoDB DOCUMENT         │
│  JSON format                             │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  PROPERTY (e.g., name, email, age)      │
│  Equivalent to MongoDB FIELD            │
└─────────────────────────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│  PARTITION (physical storage unit)      │
│  ⚠️ Auto-created based on partition key │
│  Max 10GB per partition                 │
└─────────────────────────────────────────┘

## CURD
```
// Install packages
// MongoDB.Driver for MongoDB
// Microsoft.Azure.Cosmos for Cosmos DB
```
## MongoDB CRUD in C#
```c#
// Setup
var client = new MongoClient("mongodb://localhost:27017");
var database = client.GetDatabase("MyDatabase");
var collection = database.GetCollection<Product>("Products");

// CREATE - InsertOne
var product = new Product { Id = "1", Name = "Laptop", Price = 999 };
await collection.InsertOneAsync(product);

// CREATE - InsertMany
var products = new List<Product> 
{ 
    new Product { Id = "2", Name = "Phone", Price = 599 },
    new Product { Id = "3", Name = "Tablet", Price = 399 }
};
await collection.InsertManyAsync(products);

// READ - Find with FirstOrDefault
var singleProduct = await collection.Find(p => p.Id == "1")
    .FirstOrDefaultAsync();

// READ - Find with ToList
var allProducts = await collection.Find(p => p.Price > 300)
    .ToListAsync();

// UPDATE - updateOne
var updateDef = Builders<Product>.Update.Set(p => p.Price, 899);
await collection.UpdateOneAsync(p => p.Id == "1", updateDef);

// UPDATE - updateMany
var multiUpdate = Builders<Product>.Update.Inc(p => p.Price, 10);
await collection.UpdateManyAsync(p => p.Price < 500, multiUpdate);

// DELETE - deleteOne
await collection.DeleteOneAsync(p => p.Id == "1");

// DELETE - deleteMany
var deleteResult = await collection.DeleteManyAsync(p => p.Price < 200);
```

## Azure Cosmos DB CRUD in C#

```c#
// Setup
var client = new CosmosClient("connection-string");
var database = client.GetDatabase("MyDatabase");
var container = database.GetContainer("Products");

// CREATE
var product = new Product { Id = "1", PartitionKey = "Electronics", Name = "Laptop" };
await container.CreateItemAsync(product, new PartitionKey("Electronics"));

// READ
var response = await container.ReadItemAsync<Product>(
    "1", new PartitionKey("Electronics"));

// QUERY (SQL-like)
var query = $"SELECT * FROM c WHERE c.Price > 300";
var queryDefinition = new QueryDefinition(query);
var iterator = container.GetItemQueryIterator<Product>(queryDefinition);
var results = await iterator.ToListAsync();

// UPDATE
var updatedProduct = response.Resource;
updatedProduct.Price = 899;
await container.ReplaceItemAsync(
    updatedProduct, 
    updatedProduct.Id, 
    new PartitionKey("Electronics"));

// DELETE
await container.DeleteItemAsync<Product>(
    "1", 
    new PartitionKey("Electronics"));
```

MongoDB Context
MongoDB doesn't have traditional stored procedures like SQL Server. Instead, it uses:

Aggregation Pipeline (primary alternative)

Atlas Triggers (serverless functions)

JavaScript functions on server (limited use)

```
var pipeline = collection.Aggregate()
    .Match(p => p.Price > 100)
    .Group(p => p.Category, g => new 
    { 
        Category = g.Key, 
        Total = g.Sum(p => p.Price),
        Count = g.Count()
    })
    .SortByDescending(x => x.Total);

var results = await pipeline.ToListAsync();
```

Cosmos DB supports JavaScript stored procedures executed server-side:
```js
// Stored Procedure: createOrder
function createOrder(orderId, customerId, products) {
    var context = getContext();
    var collection = context.getCollection();
    var doc = {
        id: orderId,
        customerId: customerId,
        products: products,
        createdAt: new Date().toISOString()
    };
    
    var accepted = collection.createDocument(
        collection.getSelfLink(), 
        doc,
        callback);
        
    if (!accepted) throw new Error('Could not create document');
}
```
Invoke from C#
```
var response = await container.Scripts
    .ExecuteStoredProcedureAsync<string>(
        "createOrder", 
        new PartitionKey("Electronics"),
        new object[] { "order123", "user456", products });
```

## Transactions
### MongoDB Transactions
Single Document: Atomic by default (no explicit transaction needed)
```
using (var session = await client.StartSessionAsync())
{
    session.StartTransaction();
    
    try
    {
        // Operation 1
        await collection1.InsertOneAsync(session, product1);
        
        // Operation 2
        await collection2.UpdateOneAsync(session, 
            filter, update);
        
        // Operation 3
        await collection3.DeleteOneAsync(session, filter2);
        
        await session.CommitTransactionAsync();
    }
    catch (Exception)
    {
        await session.AbortTransactionAsync();
        throw;
    }
}
```

### Azure Cosmos DB Transactions
```
using (var transaction = await container.BeginTransactionAsync())
{
    try
    {
        // Create
        var response1 = await transaction.CreateItemAsync(
            new Product { Id = "1", PartitionKey = "A" });
        
        // Update
        var response2 = await transaction.ReplaceItemAsync(
            "2", new PartitionKey("A"), updatedProduct);
        
        // Delete
        await transaction.DeleteItemAsync("3", new PartitionKey("A"));
        
        await transaction.CommitAsync();
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```



