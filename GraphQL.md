# 1. What is GraphQL?

      GraphQL is an open-source query language for APIs and a server-side runtime that lets clients request exactly the data they need — nothing more, nothing less
<img width="1408" height="768" alt="q4takrq4takrq4ta" src="https://github.com/user-attachments/assets/67714bb8-7311-44e6-b358-4b71b867f4b9" />
<img width="1024" height="1536" alt="ChatGPT Image Jun 3, 2026, 01_52_53 PM" src="https://github.com/user-attachments/assets/37dc4ff0-56f5-4746-8f8a-cc637df308c2" />

# Main Components of GraphQL

- Schema — The core component; defines the data structure, types, and allowed operations (contract between client/server)
- Types — Define what objects/data you can fetch (e.g., User, Post)
- Queries — For reading/retrieving data
- Mutations — For writing/updating data
- Subscriptions — For real-time data streams
- Resolvers — Functions that fetch data for each field in the type system      


## 1. Schema — The Blueprint/Menu
- What it is: Defines all data types and operations available in your API
- Real-life analogy: Think of it like a restaurant menu — tells customers what they can order and what each dish contains

Example (E-commerce):

```
graphql
schema {
  query: Query
  mutation: Mutation
  subscription: Subscription
}

type Product {
  id: ID!
  name: String!
  price: Float!
  stock: Int!
}
```
The schema says: "You can fetch Products with id, name, price, and stock"

## 2. Types — Data Structure Definitions

-What it is: Defines the shape of objects you can work with
-Real-life analogy: Like product categories in a store (Electronics, Clothing, Books)

Example:

```graphql
type User {
  id: ID!
  name: String!
  email: String!
  orders: [Order!]!
}

type Order {
  id: ID!
  product: Product!
  quantity: Int!
  status: String!
}
```
- User type: has id, name, email, and their orders

- Order type: has id, product, quantity, status
  
## 3. Fields — Individual Properties
- What it is: Specific properties within a type that you can request

- Real-life analogy: Like individual items on a product label (price tag, weight, color)

Example:

```graphql
# Fields in Product type: id, name, price, stock
# Fields in User type: id, name, email, orders
```
When you request name, you're asking for just the name field


## 4. Queries — Reading Data (GET)
- What it is: Fetches data from the server without modifying it
- Real-life analogy: Like looking at products on a shelf — you're just viewing, not buying

```graphql
query GetProduct {
  product(id: "123") {
    name
    price
    stock
  }
}
```
Response:
```
{
  "product": {
    "name": "iPhone 15",
    "price": 799.99,
    "stock": 50
  }
}
```

You asked only for name, price, stock — nothing extra

    Read-only operation — doesn't change database

## 5. Mutations — Writing Data (POST/PUT/DELETE)
What it is: Creates, updates, or deletes data on the server
```
Real-life analogy: Like placing an order at checkout — you're modifying the system (reducing stock, creating order record
```

Example
```
mutation PlaceOrder {
  createOrder(productId: "123", quantity: 2) {
    id
    status
    total
  }
}
```
Response:

```
json
{
  "createOrder": {
    "id": "order-456",
    "status": "pending",
    "total": 1599.98
  }
}
```
Creates a new order record
Modifies the database (stock reduced, order created)

### 6. Subscriptions — Real-time Updates
What it is: Listens for events and receives automatic updates

Real-life analogy: Like getting SMS notifications when your order ships — you subscribe once, then get pushed updates automatically

Example:

```graphql
subscription OrderUpdates {
  orderStatusChanged(orderId: "order-456") {
    status
    updatedTime
  }
}
```
Server pushes updates automatically:

```json
// First update
{
  "orderStatusChanged": {
    "status": "shipped",
    "updatedTime": "2026-06-03T13:05:00Z"
  }
}

// Later update
{
  "orderStatusChanged": {
    "status": "delivered",
    "updatedTime": "2026-06-05T10:30:00Z"
  }
}
```
Client subscribes once, server sends updates automatically when events occur

Used for real-time features like chat, live tracking, notifications

## .NET Framework 4.8 calling GraphQL
 you can call a GraphQL API using normal HttpClient 
by sending an HTTP POST request whose JSON body contains a query field, and optionally variables

- A GraphQL endpoint is usually a single URL such as /graphql, 
- and you post a JSON payload like { "query": "...", "variables": { ... } } to that endpoint.
- This works fine from .NET Framework 4.8 as long as you send the request body as JSON and set the content type correctly.

### Query example
Suppose your GraphQL API supports fetching a product by id, and the query asks only for id, name, and price, which is one of GraphQL’s main benefits.

```graphql
query GetProduct($id: ID!) {
  product(id: $id) {
    id
    name
    price
  }
}
```
The JSON body you send from .NET would look like this, where query contains the GraphQL text and variables contains the value for $id.

```
json
{
  "query": "query GetProduct($id: ID!) { product(id: $id) { id name price } }",
  "variables": {
    "id": "101"
  }
}
```
### Mutation example
A mutation is used when you want to change data, such as creating a customer or placing an order. The mutation can take input values and return the fields you want back, such as the new record id and status.
```
graphql
mutation CreateCustomer($name: String!, $email: String!) {
  createCustomer(name: $name, email: $email) {
    id
    name
    email
  }
}
```
Its JSON body would be structured the same way, with the mutation text in query and values in variables.
```
json
{
  "query": "mutation CreateCustomer($name: String!, $email: String!) { createCustomer(name: $name, email: $email) { id name email } }",
  "variables": {
    "name": "Ali",
    "email": "ali@example.com"
  }
}
```

- If your API requires authentication, add headers like Authorization: Bearer <token> before sending the request.
- Also, GraphQL responses commonly return JSON with a data object and may include an errors array,
- so your code should check both instead of assuming success only from HTTP status code


