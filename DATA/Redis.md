## What is Redis?
Redis (Remote Dictionary Server) is an open-source, in-memory key-value data store used as a database, cache, and message broker.  
It stores data in RAM instead of disk, making it extremely fast with sub-millisecond latency  
<img width="1024" height="1536" alt="redis" src="https://github.com/user-attachments/assets/eec0b3fe-43e8-4178-b720-031dd6ca4b7d" />

Redis prevents data loss from system crashes or restarts by writing its in-memory data to non-volatile storage (like SSDs/HDDs) using persistence options.  
Without these enabled, all volatile data in RAM is indeed lost  
**RDB (Redis Database) Snapshots** : Periodically takes a compact, point-in-time binary snapshot of your entire dataset and saves it to a .rdb file on disk.  

**AOF (Append Only File)** : Logs every single write operation received by the server to a log file. On restart, Redis replays these commands to completely rebuild your data state.  

## Why Use Redis Over Other Caching Options?

    Redis is better because it's not just a cache—it provides rich data structures, persistence, high availability, and messaging capabilities

| Aspect            | Redis                                                          | Other Caches (Memcached, etc.) |
| ----------------- | -------------------------------------------------------------- | ------------------------------ |
| Data Structures   | Strings, Lists, Sets, Sorted Sets, Hashes, Streams, Geospatial | Only key-value strings         |
| Performance       | Sub-ms latency, 100k+ writes/sec                            | Fast but limited structures    |
| Persistence       | RDB snapshots + AOF logging                     | Typically no persistence       |
| Replication       | Master-slave + Sentinel for HA                  | Limited or none                |
| Pub/Sub           | Built-in messaging                              | Not available                  |
| Atomic Operations | Yes (Lua scripting, transactions)                 | Limited                        |


## Can Redis Be Used for Other Purposes Than Cache?

**Session storage**-  User sessions in web apps

**Rate limiting** - Token bucket rate limiters

**Leaderboards** - Sorted sets for ranking

**Message queues** - Lists & Streams

**Pub/Sub messaging **- Real-time communication

**Distributed locking** - Coordination across services

**Real-time analytics** - Live metrics tracking

**Geospatial indexing** - Location-based queries


## Advantages and Disadvantages of Redis

| Advantage            | Description                                           |
| -------------------- | ----------------------------------------------------- |
| Blazing Fast         | In-memory = microsecond latency                    |
| Reduces DB Load      | Caching hot data reduces database hits             |
| Rich Data Structures | Strings, lists, hashes, sets, streams           |
| TTL Support          | Auto-removes stale dat                          |
| Scalability          | Clustering + replication for horizontal scaling |
| Real-Time Use Cases  | Sessions, leaderboards, live metrics               |


| Disadvantage               | Description                                              |
| -------------------------- | -------------------------------------------------------- |
| Memory Intensive           | RAM is expensive for large datasets                 |
| Potential Data Loss        | Without persistence (RDB/AOF), crashes lose data    |
| Limited Query Capabilities | No joins or advanced filtering                     |
| Cache Management Required  | Must handle invalidation & TTL correctly              |
| Single-Threaded Commands   | Can't scale command execution horizontally  |


```
Redis is not entirely single-threaded
```
But its core command execution engine is strictly single-threaded. This means that while Redis uses background threads for heavy tasks like deleting large keys, saving data to disk, or handling network I/O (starting in Redis 6.0), every database query and command executes sequentially on a single main thread


If 100 users send requests to Redis at the exact same moment, Redis does not process them in parallel. Instead, it achieves massive concurrency through Asynchronous Non-blocking I/O Multiplexing and a high-speed Event Loop

Here is the exact step-by-step mechanism of how it handles those 100 users:  
**The Gathering (I/O Multiplexing):** All 100 user requests arrive at the server's network socket. Instead of assigning a thread to each user (which causes massive CPU slowdowns), Redis uses operating system primitives like epoll (Linux) or kqueue (macOS) to monitor all 100 connections simultaneously using just its single thread  

**The Queue (The Event Loop):** As network packets arrive, the operating system groups the active connections and passes them to Redis's Event Loop. Think of this like a fast-moving queue where incoming requests are lined up sequentially.  

**Execution (One-by-One): **The main thread picks up the first user's command from the queue, executes it, and moves to the next. Because Redis stores all its data directly in RAM, finding or updating a key takes less than a microsecond. There are no slow disk reads to wait for


# What is Azure Redis Cache?

Azure Cache for Redis is a fully managed Redis service on Microsoft Azure, based on open-source Redis. It provides:

- Secure, dedicated Redis instances

- Full Redis API compatibility

- High throughput + low latency

- Managed by Microsoft on Azure

## Why Use Azure Redis Over Others?
Use Azure Redis for production reliability without managing infrastructure.


| Feature         | Azure Redis                                                  | Self-Managed Redis             |
| --------------- | ------------------------------------------------------------ | ------------------------------ |
| SLA             | 99.9% (Basic/Standard), 99.999% (Enterprise) linkedin        | You manage HA                  |
| Management      | Fully managed, no O&M (Operations and Maintenance)           | You handle updates, monitoring |
| Security        | TLS, Azure AD integration, private endpoints learn.microsoft | Manual setup                   |
| Scaling         | Easy scale-up/down in portal learn.microsoft                 | Manual cluster setup           |
| Geo-Replication | Active geo-replication (Enterprise) linkedin                 | Complex to implement           |
| Integration     | Works with Azure apps seamlessly redis                       | Cross-cloud complexity         |

## Azure Redis Plans/Tiers
| Tier       | Memory       | Connections | SLA     | Features                                                                    |
| ---------- | ------------ | ----------- | ------- | --------------------------------------------------------------------------- |
| Basic      | Up to 256 GB | ~4K         | 99.9%   | Single node, no HA                                          |
| Standard   | Up to 12 GB  | ~4K         | 99.9%   | Master + replica, HA                                              |
| Premium    | Up to 120 GB | ~40K        | 99.9%   | Clustering, private endpoints                                     |
| Enterprise | Up to 13 TB  | ~2M         | 99.999% | Active geo-replication, Redis modules, time series, Redis on Flash  |


## How to Connect Azure Redis with C# 
Step  0: Create new Redis Cache in Azure Porta  
Go to Azure portal search for Redis cache and click on new , Select subscription, Resource group DSN name ,Location and Cache Type.
Once Redis cache is successfully created, Go to Access Key and Copy `Primary Connecting` string for further user. Primary Connecting string is required to connect to Azure Redis cache from code. 


Step 1: Install NuGet Package
```bash
dotnet add package StackExchange.Redis
```

Step 2: Connect & Perform Operations  

```csharp
using StackExchange.Redis;
using System;

public class RedisCacheService : IDisposable
{
    private readonly ConnectionMultiplexer _redisConnection;
    private readonly IDatabase _database;

    public RedisCacheService(string connectionString)
    {
        _redisConnection = ConnectionMultiplexer.Connect(connectionString);
        _database = _redisConnection.GetDatabase();
    }

    // Save data with expiry
    public void WriteToCache(string key, string value, TimeSpan? expiresIn = null)
    {
        if (expiresIn.HasValue)
        {
            _database.StringSet(key, value, expiresIn); // Sets TTL [web:13][web:16]
        }
        else
        {
            _database.StringSet(key, value);
        }
    }

    // Fetch data
    public string ReadFromCache(string key)
    {
        return _database.StringGet(key); // Returns null if key doesn't exist [web:16]
    }

    // Delete data
    public bool DeleteFromCache(string key)
    {
        return _database.KeyDelete(key);
    }

    // Refresh expiry
    public void RefreshExpiry(string key, TimeSpan newExpiration)
    {
        if (_database.KeyExists(key))
        {
            _database.KeyExpire(key, newExpiration); // Updates TTL [web:13]
        }
    }

    public void Dispose()
    {
        _redisConnection?.Dispose();
    }
}
```

use
```c#
using (var cacheService = new RedisCacheService(redisConnectionString))
        {
            // Write to cache with 30-min expiry
            cacheService.WriteToCache(cacheKey, cacheValue, cacheDuration);
        }
```


### How to Handle Expiry?
Redis handles expiry via TTL (Time To Live):
| Method                     | C# Code                                         | Redis Command          |
| -------------------------- | ----------------------------------------------- | ----------------------|
| Set with expiry            | StringSet(key, value, TimeSpan.FromMinutes(30)) | SETEX key 1800 value  |
| Set expiry on existing key | KeyExpire(key, TimeSpan.FromMinutes(30))        | EXPIRE key 1800       |
| Get remaining TTL          | KeyTimeToLive(key)                              | TTL key                 |
| Remove expiry              | KeyExpire(key, TimeSpan.FromSeconds(-1))        | PEXPIRE key -1          |



### How to Store Sensitive Data?
⚠️ Redis is NOT secure for sensitive data by default! Follow these practices:
| Security Measure       | How to Implement                                            |
| ---------------------- | ----------------------------------------------------------- |
| TLS/SSL                | Always use ssl=True in connection string    |
| Encryption at Rest     | Azure Redis encrypts disk data by default            |
| Client-Side Encryption | Encrypt data before storing, decrypt after retrieving  |
| Authentication         | Use password + Azure AD (Enterprise tier)              |
| RBAC                   | Enable role-based access control                       |
| Private Endpoints      | Use Azure Private Link (Premium/Enterprise)         |


### Other points

- In Redis, Least Recently Used (LRU) is a cache eviction strategy that automatically removes the keys that haven't been accessed for the longest period of time
- The Redis EXPIRE command sets a timeout (in seconds) on a key, after which the key is automatically deleted from the database.
- Redis hashes are native data structures that store collections of field-value pairs under a single unique key. You can think of them as a "dictionary inside a dictionary", making them conceptually identical to objects in JavaScript, dictionaries in Python, or HashMaps in Java
- you cannot have duplicate keys within the same Redis database. Redis operates as a key-value store with a flat, single global namespace per database, meaning every key must be completely unique
- If you attempt to write data to an existing key using a standard command like SET, Redis will simply overwrite the old value with the new one
- for multiple values we can use HSET <key> <field> <value> [<field2> <value2> ...]

```
    string hashKey = "user:1001";
    // HSET: Store multiple fields at once (replaces the older HMSET command)
    HashEntry[] profileFields = new HashEntry[]
    {
        new HashEntry("name", "Alice Smith"),
        new HashEntry("email", "alice@example.com"),
        new HashEntry("age", "30"),
        new HashEntry("role", "developer")
    };
    await db.HashSetAsync(hashKey, profileFields);
```

 
- Redis Sentinel is the official distributed system designed to provide high availability (HA) for Redis deployments through automated monitoring, notifications, and primary-replica failover
- You don't need to manually deploy or configure Redis Sentinel in Azure. Instead, you should use Azure Managed Redis (or Azure Cache for Redis).
- Redis is not the appropriate choice for storing massive datasets that exceed a server's physical memory (RAM) when budget constraints are tight.

