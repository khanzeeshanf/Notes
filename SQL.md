# DATA BASE

A database is an organized collection of data stored in a computer system, managed by a database management system (DBMS). 
It lets multiple users and applications store, retrieve, update, and secure data efficiently, often using languages like SQL'


## What is RDBMS and DBMS?
DBMS (Database Management System)
- Software to store, manage, and retrieve data.
- Can be hierarchical, network, or relational.
- Examples: MySQL, PostgreSQL, SQL Server, Oracle.

RDBMS (Relational DBMS)
- A DBMS that stores data in tables with rows and columns, enforcing relations via keys.
- Supports ACID properties, constraints, and SQL.
- Based on E.F. Codd’s relational model.
- Key difference: RDBMS enforces relationships and integrity; generic DBMS may not


## Based on Usage Database divided into two type
### 1- OLTP DB
```
OLTP (Online Transaction Processing) is a class of systems optimized for handling a very large number of small, short, real‑time transactions like inserts, updates, and deletes of operational data.
```
Example: ATM withdrawals, e‑commerce order placement, ticket booking, POS billing, banking transfers
- Very fast response time (typically milliseconds).
- High concurrency: thousands/millions of users acting at the same time.
- Strong ACID guarantees: data must always be consistent and correct.

```
These are systems like banking or e‑commerce where you execute lots of small, short transactions—insert/update/delete of operational data—with strict ACID guarantees and very low latency. They typically use normalized relational schemas and indexes to support high‑concurrency workloads, in contrast to OLAP systems which are optimized for long‑running analytical queries over large volumes of historical data
```
### 2-OLAP DB

```
Online Analytical Processing
OLAP systems are designed for analytics, not day‑to‑day transactional operations.
```
Dashboards, reporting, BI, trends: revenue by month, cohort analysis, churn, product performance, etc.
- Fewer, complex, long‑running queries, data warehouses, columnar stores,
- Heavy use of GROUP BY, aggregates (SUM, COUNT, AVG), joins over large datasets, time‑series, drill‑downs.

```
OLTP runs your business (transactions, orders, payments) while OLAP helps you understand your business (reports, analytics, trends). OLTP is normalized, low‑latency, ACID‑heavy. OLAP is denormalized/columnar, optimized for large scans and aggregations
```


## What are ACID Properties?
ACID ensures reliable transactions:

Property	Meaning
* **Atomicity**	All steps in a transaction succeed or all fail (all-or-nothing).
* **Consistency**	Transaction brings DB from one valid state to another, respecting rules.
* **Isolation**	Concurrent transactions don’t interfere; each appears serial.
* **Durability**	Once committed, changes persist even after power loss/crash.


## What are Constraints?
Rules on columns to enforce data integrity:

- PRIMARY KEY: Unique + NOT NULL; identifies each row.

- FOREIGN KEY: References PK in another table; enforces referential integrity.

- UNIQUE: All values different (allows one NULL typically).

- NOT NULL: Column cannot be NULL.

- CHECK: Custom condition (e.g., age >= 18).

- DEFAULT: Default value if none provided.

- PRIMARY + FOREIGN are critical for schema design and joins

```
Both PK and UNIQUE enforce uniqueness. But a table can have only one primary key, it cannot contain NULLs, and it represents the main identifier. Unique keys can be many, usually allow a NULL, and are used to enforce additional uniqueness rules like unique email or username
```

## What is a View?
- A view is a virtual table defined by a SELECT query.
- It doesn’t store data itself (for normal views); it shows data from underlying tables.

      You can query it like a table: SELECT * FROM MyView.

### Common uses:

- Security: expose only certain columns/rows to certain users.
- Simplification: hide complex joins and calculations behind a simple name.
- Consistency: standardize complex queries used across the app

### Can we insert data through views?
Short answer: Sometimes yes, but with rules and limitations.

You can generally INSERT/UPDATE/DELETE through a view if:
- The view is based on a single base table.
- It does not use DISTINCT, GROUP BY, HAVING, aggregates, UNION, etc.
- All non-nullable, non-default columns in the base table are handled

```sql
CREATE VIEW dbo.vwActiveCustomers
AS
SELECT 
    CustomerId,
    CustomerName,
    Email
FROM dbo.Customers
WHERE IsActive = 1;
```

### What is an Indexed View?
Terminology varies a bit by vendor, but at high level:

    An indexed view (often called a materialized view in some systems) is a view whose result is physically stored and indexed.

**Normal view**: Virtual, computed on demand each time you query it. No separate storage for the result set.

**Indexed / materialized view** :
- The result of the view’s query is materialized (stored like a table).
- The DB maintains an index on it.
- Great for expensive aggregations or joins that are queried frequently.
- Data must be kept in sync when underlying tables change (handled by the engine, but there is write overhead).

## What is a trigger?
a trigger is a special kind of stored procedure that runs automatically in response to specific events like INSERT, UPDATE, DELETE or DDL changes (e.g., CREATE TABLE).
Typical uses:

- Auditing (log who changed what and when)
- Enforcing complex business rules that are hard to express with constraints
- Synchronizing data between tables

### Types of triggers in MS SQL Server
At a high level SQL Server has 3 trigger categories:

- DML triggers (Data Manipulation Language)

- DDL triggers (Data Definition Language)

- Logon triggers

### DML triggers
      Fire when data changes: INSERT, UPDATE, DELETE on a table or view.

Two main kinds:

1- AFTER triggers (most common)
  - Run after the DML statement succeeds but before the transaction commits.
  - Can roll back the transaction if some condition fails.
  - Example: after INSERT into Orders, insert an audit record into OrderAudit.
```sql
CREATE TRIGGER dbo.trg_Customers_AfterUpdate
ON dbo.Customers
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.CustomerAudit
    (
        CustomerId,
        OldEmail,
        NewEmail,
        ChangedOn,
        ChangedBy
    )
    SELECT
        d.CustomerId,
        d.Email AS OldEmail,
        i.Email AS NewEmail,
        GETDATE() AS ChangedOn,
        SUSER_SNAME() AS ChangedBy
    FROM deleted d
    JOIN inserted i
        ON d.CustomerId = i.CustomerId
    WHERE ISNULL(d.Email, '') <> ISNULL(i.Email, '');
END;
GO
```

2- INSTEAD OF triggers

- Run instead of the DML operation on a table or view.
- Common on views to control how inserts/updates/deletes propagate to underlying base tables.
- Example: an INSTEAD OF trigger on a view that joins two tables splits an INSERT into two separate inserts.

  Within DML triggers you use the special pseudo‑tables:
- **inserted** – rows affected by the operation (new values).
- **deleted** – rows affected by the operation (old values).

```sql
CREATE TRIGGER dbo.trg_vwSimpleCustomers_Insert
ON dbo.vwSimpleCustomers
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Customers (CustomerName, Email)
    SELECT
        i.CustomerName,
        i.Email
    FROM inserted i;
END;
GO
```
### DDL triggers

Fire on schema changes, not data changes.
    
    Events: CREATE TABLE, ALTER TABLE, DROP TABLE, CREATE INDEX, etc.

- Prevent dropping critical tables or altering schema without logging.

- Auditing schema changes for compliance.

### Logon triggers
    Fire in response to the LOGON event when a user session is created.

Uses:

- Enforce custom login policies (e.g., block logins outside business hours).

- Limit concurrent sessions per user.

- Audit logon activity.

## What is Magic Table
In SQL Server, “magic table” is an informal term people use for the special virtual tables available inside DML triggers: inserted and deleted

