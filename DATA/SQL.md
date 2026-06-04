# DATA BASE

<img width="1024" height="1536" alt="bb1094da-e5c6-4345-9033-f87c10eddcbc" src="https://github.com/user-attachments/assets/7f8ce6f5-dfee-4e79-86b2-6a36de931fe6" />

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



<img width="1024" height="1536" alt="sasewwef" src="https://github.com/user-attachments/assets/72d93e2c-2774-4c90-9d20-db0809fdd28a" />

## what is CTE

       A CTE (Common Table Expression) is a named, temporary result set defined with WITH that exists only for the duration of a single statement.

```
WITH HighSalaryEmployees AS (
    SELECT EmployeeId, Name, Salary
    FROM dbo.Employees
    WHERE Salary > 100000
)
SELECT *
FROM HighSalaryEmployees
ORDER BY Salary DESC;
```

## Temp tables

      Temporary tables are real tables stored in tempdb, used for intermediate data.
## Types in SQL Server:

### Local temp table: #TempName

      Visible only in current session/connection.

CREATE TABLE #TopCustomers (
    CustomerId INT,
    TotalAmount DECIMAL(18,2)
);
```
INSERT INTO #TopCustomers (CustomerId, TotalAmount)
SELECT CustomerId, SUM(Amount)
FROM dbo.Orders
GROUP BY CustomerId
HAVING SUM(Amount) > 10000;

SELECT * FROM #TopCustomers;
```
### Global temp table: ##TempName

Visible to all sessions until last session using it disconnects.

```
CREATE TABLE ##GlobalCache (...);
```
## Table variable

A table variable is a variable of type TABLE that holds rows temporarily.

- Declared with DECLARE @t TABLE (...).
- Scope: current batch / stored procedure.
- Good for small to medium result sets; limited indexing/statistics

DECLARE @TopCustomers TABLE (
    CustomerId INT PRIMARY KEY,
    TotalAmount DECIMAL(18,2)
);
```
INSERT INTO @TopCustomers (CustomerId, TotalAmount)
SELECT CustomerId, SUM(Amount)
FROM dbo.Orders
GROUP BY CustomerId
HAVING SUM(Amount) > 10000;

SELECT * FROM @TopCustomers;
```

### Can we create a view on a temp table?
      no, not in a useful way.

### when to use Table variable ,CTE and local temp table??
- **CTE**: single statement, read-only “subquery with a name”.

- **Table variable**: small, within one batch/proc, no complex indexing.

- **Local temp table**: bigger data, reuse across multiple queries, indexing, complex processing.
```
table variable can be queried multiple times within its scope.

A CTE can also be referenced multiple times, but only within a single statement, and it is logically re-evaluated on each reference.

A table variable (and temp table) behaves more like a real table: materialized once, and you can reuse it across multiple statements in the batch/proc
```


## RANK, DENSE_RANK, ROW_NUMBER

       These are window functions that assign numbers to rows based on ordering

```sql
SELECT
    EmployeeName,
    SalesAmount,
    RANK()       OVER (ORDER BY SalesAmount DESC) AS RankVal,
    DENSE_RANK() OVER (ORDER BY SalesAmount DESC) AS DenseRankVal,
    ROW_NUMBER() OVER (ORDER BY SalesAmount DESC) AS RowNumVal
FROM dbo.Sales
ORDER BY SalesAmount DESC;
```

| EmployeeName | SalesAmount | RankVal | DenseRankVal | RowNumVal |
| ------------ | ----------- | ------- | ------------ | --------- |
| Ibrahim      | 3000        | 1       | 1            | 1         |
| Shez         | 3000        | 1       | 1            | 2         |
| Yusuf        | 2000        | 3       | 2            | 3         |
| Zeeshan      | 1000        | 4       | 3            | 4         |


## Functions: UDF/SDF, table-valued, scalar-valued

- S**calar-valued function (SVF)** – returns a single value (int, varchar, etc.).

- **Table-valued function (TVF)** – returns a table.

- **Inline TVF** – single SELECT as body; performance similar to views.

- **Multi-statement TVF** – uses internal table variable, can be more flexible but heavier.


```sql
CREATE FUNCTION dbo.fnGetAnnualSalary (@MonthlySalary DECIMAL(18,2))
RETURNS DECIMAL(18,2)
AS
BEGIN
    RETURN @MonthlySalary * 12;
END;
GO

SELECT Name, dbo.fnGetAnnualSalary(MonthlySalary) AS AnnualSalary
FROM dbo.Employees;
```
## What is a stored procedure (SP)
A stored procedure is a precompiled block of T‑SQL code stored in the database.
- Can have input/output parameters.
- Can contain multiple statements, transactions, error handling.
- Typically used to perform actions (insert/update/delete, business logic).

```sql
CREATE PROCEDURE dbo.usp_InsertOrder
    @CustomerId INT,
    @Amount     DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Orders (CustomerId, Amount, OrderDate)
    VALUES (@CustomerId, @Amount, GETDATE());
END;
GO

EXEC dbo.usp_InsertOrder @CustomerId = 5, @Amount = 250.00;
```
## SP vs Function
| Aspect           | Stored Procedure (SP)                     | Function (UDF)                                                   |
| ---------------- | ----------------------------------------- | ---------------------------------------------------------------- |
| Return type      | 0 or more result sets, output parameters  | Must return a value (scalar or table)                            |
| Usage in queries | Cannot be used directly in SELECT         | Can be used in SELECT, WHERE, JOIN (with care)                   |
| Side effects     | Can modify data (DML) and call procedures | Generally not allowed to modify data (except some special cases) |
| Transactions     | Can start/commit/rollback transactions    | No explicit transaction control inside UDF                       |
| Error handling   | Can use TRY...CATCH with full flexibility | More restricted                                                  |
| Intended use     | Operations / workflows                    | Computations or reusable query logic                             |


## What is an index?
An index is a data structure that lets the database find rows much faster than scanning the whole table, usually implemented as a B‑tree on one or more columns

            Analogy: like an index in a book – instead of reading every page, you jump directly to the page number for a given topic.
### Key points:

- Speeds up SELECT (especially with WHERE, JOIN, ORDER BY, GROUP BY).
- Costs extra writes (every INSERT/UPDATE/DELETE must update indexes) and storage.
- Needs to be designed based on query patterns, not just all columns.

### index types

- Clustered index
- Nonclustered index
- Unique index
- Composite (multi-column) index
- (Optionally) Filtered / Columnstore etc. if asked deeper.


### Clustered index
- Defines the physical order of rows in the table.

- The table is the clustered index (B‑tree whose leaf pages contain the actual data rows).

- One per table (because you can only sort the data one way).

- Typically on the primary key.

```sql
CREATE CLUSTERED INDEX IX_Orders_OrderId
ON dbo.Orders (OrderId);
```

If the primary key was created as clustered when defining the table, you often don’t create this manually

----------

### 2) Nonclustered index
- Separate B‑tree structure from the table.

- Leaf nodes store key + pointer to the row (cluster key or row ID).

- You can have many nonclustered indexes per table.

- Great for speeding up WHERE, JOIN, ORDER BY, GROUP BY on non-PK columns.

Syntax:

```sql
CREATE NONCLUSTERED INDEX IX_Orders_CustomerId
ON dbo.Orders (CustomerId);
```

### 3) Unique index
- Enforces uniqueness of values in one or more columns.

- Automatically created for PRIMARY KEY and UNIQUE constraints.

- Can be clustered or nonclustered.

```sql
CREATE UNIQUE NONCLUSTERED INDEX IX_Customers_Email
ON dbo.Customers (Email);
```
This ensures no two customers share the same email.

### 4) Composite (multi-column) index

- Index on multiple columns, e.g. (CustomerId, OrderDate).

- Very useful when queries commonly filter on, or order by, those columns together.

- Follows left‑prefix rule: index on (A, B) helps WHERE A = ... and WHERE A = ... AND B = ..., but not WHERE B = ... alone.

```sql
CREATE NONCLUSTERED INDEX IX_Orders_Customer_OrderDate
ON dbo.Orders (CustomerId, OrderDate);
```
Now this helps for:
```
SELECT *
FROM dbo.Orders
WHERE CustomerId = @cid
ORDER BY OrderDate DESC;
```

### 5) Filtered / partial index (SQL Server)
- Nonclustered index on a subset of rows using a WHERE predicate.

- Saves space and maintenance, great when queries hit only a specific slice of data (e.g., active orders).

Syntax:

```sql
CREATE NONCLUSTERED INDEX IX_Orders_Completed
ON dbo.Orders (OrderStatus)
WHERE OrderStatus = 'Completed';
```

### When and where to use indexes (quick mental model)
Indexes are most effective on columns used in:
- WHERE conditions with good selectivity (e.g., Email, CustomerId).

- JOIN conditions (foreign key columns).

- ORDER BY / GROUP BY for sorting/aggregation.

But:

- Don’t index low-selectivity columns (e.g., boolean IsActive) unless combined with something else or in a filtered index.

- Don’t over-index write-heavy tables; every index slows DML.


--------------------------------------

## What is a JOIN and its types

A JOIN combines rows from two tables based on a related column (usually a key).

Main logical JOIN types:

**INNER JOIN** – rows where keys match in both tables.

**LEFT JOIN (LEFT OUTER)** – all rows from left table + matching rows from right; non‑matches from right are NULL.

**RIGHT JOIN (RIGHT OUTER)** – all rows from right + matching rows from left.

**FULL OUTER JOIN** – all rows from both tables; NULL where there is no match.

**CROSS JOIN** – Cartesian product (all combinations).

**SELF JOIN** – table joined to itself.

```sql
SELECT o.OrderId, c.CustomerName, o.OrderDate
FROM dbo.Orders o
INNER JOIN dbo.Customers c
    ON o.CustomerId = c.CustomerId;
```

## What to consider to improve performance of a stored procedure

* **Check the execution plan**

      - Ensure key queries are using appropriate indexes.

      - Avoid full table scans on large tables when possible.

* **Avoid RBAR (row‑by‑row) logic**

      Replace cursors/loops with set‑based operations.

**Use proper indexes and parameters**

      Index columns used in JOIN, WHERE, ORDER BY.

      Avoid non‑sargable predicates like WHERE YEAR(DateCol) = 2024.

**Minimize temp objects and overfetching**

      Avoid SELECT *; return only needed columns.

      Use temp tables/table variables wisely, not everywhere.

**Parameter sniffing and recompiles (SQL Server)**

      Be aware of parameter sniffing; sometimes use OPTION (RECOMPILE) or local variables to handle skewed data.

**Set NOCOUNT ON**

      Avoid extra “X rows affected” messages inside procedures:

```sql
CREATE PROCEDURE dbo.usp_GetTopCustomersByAmount
    @StartDate DATE,
    @EndDate   DATE,
    @TopN      INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH OrderAgg AS
    (
        SELECT
            o.CustomerId,
            TotalAmount = SUM(o.Amount)
        FROM dbo.Orders AS o
        WHERE 
            o.OrderDate >= @StartDate
            AND o.OrderDate < DATEADD(DAY, 1, @EndDate)
        GROUP BY o.CustomerId
    )
    SELECT TOP (@TopN)
        oa.CustomerId,
        oa.TotalAmount
    FROM OrderAgg AS oa
    ORDER BY oa.TotalAmount DESC;
END;
GO
```
Why this procedure is “optimized”
If an interviewer asks, you can point out:

Uses SET NOCOUNT ON

Avoids extra “N rows affected” messages, reducing network chatter for high‑volume calls.

Sargable date filter

OrderDate >= @StartDate AND OrderDate < DATEADD(DAY, 1, @EndDate)

No function on OrderDate itself, so the optimizer can use the index on (CustomerId, OrderDate) efficiently.

Selective aggregation, no SELECT *

Only necessary columns are selected: CustomerId, Amount.

Aggregate in a CTE, then apply TOP (@TopN) with ORDER BY to limit rows returned.

Appropriate index

Nonclustered index on (CustomerId, OrderDate) INCLUDE (Amount) supports:

Filtering by date range.

Grouping by CustomerId.

Reading Amount directly from the index (covering index), avoiding extra lookups.

Parameterization and reuse

Parameters @StartDate, @EndDate, @TopN allow plan reuse and flexibility.

You could explain it to an interviewer as:

“This procedure filters by a date range with a sargable predicate, aggregates amounts by customer, and then returns only the top N. An index on (CustomerId, OrderDate) including Amount lets SQL Server satisfy the query largely from the index, minimizing scans and lookups. I also use SET NOCOUNT ON and avoid SELECT * to reduce overhead.”


--------------------------

## What is CHAR, VARCHAR, NCHAR?
These are character data types:

**CHAR(n)**
Fixed length.

Always stores exactly n characters, padding with spaces if needed.

Good for values with constant length (e.g., fixed codes).

**VARCHAR(n)**

Variable length.

Stores only the characters used (up to n).

Good for general text where length varies (names, emails, etc.).

**NCHAR(n) (and related NVARCHAR)**

Like CHAR, but Unicode (supports multiple languages).

Fixed length, 2 bytes per character (more space).

Use when you need multilingual or special characters.

Common practice:

Use VARCHAR for normal English/ASCII.

Use NVARCHAR / NCHAR for multilingual/Unicode data.

## What is IDENTITY?

In SQL Server, an IDENTITY column is an auto‑incrementing numeric column.

DB automatically generates a value when a row is inserted.

You specify seed (starting value) and increment (step).

```
CREATE TABLE dbo.Customers
(
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,  -- starts at 1, increments by 1
    CustomerName VARCHAR(100) NOT NULL,
    Email VARCHAR(200) NULL
);
```

When you insert:
```
INSERT INTO dbo.Customers (CustomerName, Email)
VALUES ('Ali Ahmed', 'ali@example.com');
```
CustomerId is automatically assigned.



##One transaction example (SQL syntax)

**Example: transfer amount between two accounts as one atomic transaction.**

```sql
BEGIN TRANSACTION;

BEGIN TRY
    UPDATE dbo.Accounts
    SET Balance = Balance - 100
    WHERE AccountId = 1;

    UPDATE dbo.Accounts
    SET Balance = Balance + 100
    WHERE AccountId = 2;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;

    -- Optionally log error:
    SELECT
        ERROR_NUMBER()   AS ErrorNumber,
        ERROR_MESSAGE()  AS ErrorMessage;
END CATCH;
```
