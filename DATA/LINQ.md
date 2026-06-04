# What is LINQ?
LINQ (Language Integrated Query) is a feature in .NET that lets you query data (collections, DB, XML, etc.) using C# syntax similar to SQL, with type safety and IntelliSense.
<img width="1024" height="1536" alt="LINQ" src="https://github.com/user-attachments/assets/da1ec251-29a1-4f14-b8eb-2fb212769291" />


- A uniform way to filter, sort, project, join, group data.

- Works over IEnumerable<T>/IQueryable<T> (LINQ to Objects, LINQ to SQL, EF, etc.).

## Why use ToList() in LINQ?
LINQ queries are usually deferred: they don’t run until you iterate them. ToList():

- Forces immediate execution of the query.

- Materializes results into a List<T> so you can:

- Enumerate multiple times without re-executing the query.

- Modify the list independently of the original source.

- Pass it to APIs expecting List<T>.

      You’d mention:
      “I call ToList() when I want to execute the query now and cache the results, not keep a lazy query that hits DB or remote source every time.”

## Two ways to write LINQ


LINQ has two main syntaxes:

### 1) Query syntax (SQL-like)
```csharp
    var highPaid =
    from e in employees
    where e.Salary > 100000
    orderby e.Salary descending
    select new { e.Name, e.Salary };
```

### 2) Method syntax (fluent)
```csharp
var highPaid = employees
    .Where(e => e.Salary > 100000)
    .OrderByDescending(e => e.Salary)
    .Select(e => new { e.Name, e.Salary });
```

Both compile to the same thing; method syntax is more general (needed for many operators).

## How Linq Work
LINQ to SQL / EF / remote (IQueryable<T>)
If employees is IQueryable<Employee> (EF DbSet, LINQ to SQL, etc.):

The methods used are extension methods on IQueryable<T> in System.Linq.Queryable.

Instead of taking a Func<T,bool>, they take an expression tree: Expression<Func<T,bool>>.

The compiler builds an expression tree that represents your lambda as data (an AST).

Example:

```csharp
Expression<Func<Employee, bool>> expr = e => e.Salary > 100000;
This is not executable code but an object tree:
Lambda (Parameter e) -> BinaryExpression (e.Salary > 100000).
```
The LINQ provider (e.g., EF Core) then:

Walks the expression tree for the entire query (Where, Select, OrderBy, etc.).

Translates it into the target query language (SQL, OData, REST calls, etc.).

Sends it to the backend (database, web service).

Materializes the results back into .NET objects.

So internally, LINQ to SQL/EF is expression tree → translation → SQL → DB → materialization

## operators /methods

### Projection operators: 
**Select**
Projects one result per source element.

Here: list of lists.
```csharp
var ordersLists = customers
    .Select(c => c.Orders); // IEnumerable<List<string>>
```
Count = number of customers (2). Result is [[O1,O2], [O3]]

SelectMany
Projects and flattens nested sequences into one sequence.

Here: all orders in one flat list.
      
      Interview line:
      “Select keeps structure (e.g., list of lists), SelectMany flattens a collection-of-collections into one sequence.”

### Filter operators: Where, OfType
```csharp
var adults = people.Where(p => p.Age >= 18);

var stringsOnly = mixedList.OfType<string>(); // filters by runtime type

```
Where filters by predicate.
OfType<T> filters by type, useful with ArrayList or IEnumerable<object>.

### Sorting: OrderBy, OrderByDescending, ThenBy, ThenByDescending, Reverse
csharp
```sql
var sorted = employees
    .OrderBy(e => e.Department)          // primary key
    .ThenByDescending(e => e.Salary);    // secondary key

var descByName = employees
    .OrderByDescending(e => e.Name);

var reversed = employees
    .Reverse(); // just reverses current order, doesn’t sort
```
**OrderBy/OrderByDescending**: initial sort.

**ThenBy/ThenByDescending**: additional sort keys.

**Reverse()**: reverse sequence order as-is.


###Quantifier: All, Any, Contains
```csharp
bool allAdults = people.All(p => p.Age >= 18);
bool anyMinors = people.Any(p => p.Age < 18);
bool hasAli   = names.Contains("Ali");
All: every element satisfies the predicate.
```
**Any:** at least one element (or any element at all if no predicate).

**Contains:** sequence contains a specific value (optionally with custom comparer).

### Set operations: Distinct, Except, Intersect, Union

```csharp
var numbers1 = new[] { 1, 2, 3, 3 };
var numbers2 = new[] { 3, 4, 5 };

var distinct = numbers1.Distinct();         // {1,2,3}
var except   = numbers1.Except(numbers2);   // {1,2}
var intersect= numbers1.Intersect(numbers2);// {3}
var union    = numbers1.Union(numbers2);    // {1,2,3,4,5}
```
All of these use equality semantics (Equals/GetHashCode or comparer).


### Partitioning: Take, TakeWhile, Skip, SkipWhile
```csharp
var first5 = numbers.Take(5);
var after5 = numbers.Skip(5);

var smallPrefix = numbers.TakeWhile(n => n < 10);
var skipSmall   = numbers.SkipWhile(n => n < 10);
```
**Take(n):** first n elements.

**Skip(n):** skip first n elements.

**TakeWhile**: take from start while condition is true.

**SkipWhile**: skip from start while condition is true, then return rest.

## Join: Join and GroupJoin (group join)

Inner join (Join)
```csharp
var customerOrders = customers
    .Join(orders,
          c => c.Id,
          o => o.CustomerId,
          (c, o) => new { c.Name, o.Amount });
```
Group join (GroupJoin) – like left join + grouping
```csharp
var customersWithOrders = customers
    .GroupJoin(
        orders,
        c => c.Id,
        o => o.CustomerId,
        (c, os) => new { c.Name, Orders = os }
    );
```

### Element operators: ElementAt, First, Last, FirstOrDefault, LastOrDefault, Single, SingleOrDefault
```csharp
var third = numbers.ElementAt(2); // zero-based

var firstAdult = people.First(p => p.Age >= 18);
var firstOrNull = people.FirstOrDefault(p => p.Age >= 18);

var lastAdult = people.Last(p => p.Age >= 18);
var lastOrNull = people.LastOrDefault(p => p.Age >= 18);

var uniqueById = people.Single(p => p.Id == 42);
var uniqueOrNull = people.SingleOrDefault(p => p.Id == 42);
```
First/Last: require at least one match; throw if none.

FirstOrDefault/LastOrDefault: return default (null for ref types) if none.

Single: requires exactly one matching element; throws if none or more than one.

SingleOrDefault: returns default if none, throws if >1.


