<img width="1149" height="1369" alt="ChatGPT Image Jun 2, 2026, 12_14_33 AM" src="https://github.com/user-attachments/assets/47c8e049-62fc-4d23-9a64-5e0f715f75ce" />


## What is an API?
API stands for Application Programming Interface.
An API is a contract that allows one Application/ system to communicate with another.
it lets them share data and functionality without knowing how each other works internally

## Example
1) The Restaurant Analogy: > Imagine you are at a restaurant. You are the user, and the kitchen is the system/database that prepares your food. How do you get your order to the kitchen? You use a waiter.
The waiter takes your order (Request).
The waiter goes to the kitchen (Server).
The waiter brings the food back to you (Response).
waiter=API

2) Payment App → API → Bank System

## what is REST
REST stands for REpresentational State Transfer.
It is not a piece of software, but rather a style of architecture (a set of design rules) for creating web services.
REST is an architectural style that uses stateless communication, resource-based URLs, standard HTTP methods, and uniform interfaces to build scalable distributed systems.

### Key characteristics of REST:
- Uses standard HTTP methods: GET, POST, PUT, DELETE
- Stateless: each request contains all information needed
- Client-server architecture with clear separation
- Scalable and flexible

## What is RESTful?
RESTful describes an API that follows REST architectural principles

The difference between REST and RESTful is purely grammatical:
- REST is the architectural style (the noun).
- RESTful describes an API that successfully follows those REST rules (the adjective).

If a developer says, "We built a RESTful API," it just means their API adheres to the constraints of REST (like being stateless, using HTTP methods, and separating the client from the server).

## What Was Before APIs?
Before Web APIs (like REST) took over the internet, systems connected using older, heavier protocols:
- SOAP (Simple Object Access Protocol): Before REST, SOAP was the king. It is a strict, highly secure protocol that uses XML data formatting. It is powerful but very slow, complex, and rigid compared to REST.
- RPC (Remote Procedure Call): An older method where one computer execution program makes a code run on another computer without the developer explicitly coding the details for that remote interaction.
- Direct Database Connections / File Sharing: In the very early days, if two systems needed to share data, they literally had to write data to a file (like a CSV) and send it to the other system, or give external systems direct, unsafe access to their databases.

## Current API Trends
REST is still the workhorse of the internet, the current state of APIs features highly optimized alternatives:
- GraphQL: Developed by Facebook, this is the biggest rival to REST. Instead of hitting multiple REST URLs to get data, GraphQL allows the client to ask for exactly what they need in a single request, saving bandwidth.
- gRPC: Developed by Google, this is used for ultra-fast, high-performance communication between internal microservices, using HTTP/2 and Protocol Buffers instead of JSON text.
- AI-Native APIs: The newest feature in the API world is the massive shift toward LLM (Large Language Model) integrations. Modern APIs now frequently include built-in vector search capabilities and streaming responses (getting data token-by-token rather than waiting for a massive bulk download)."""



<img width="1149" height="1369" alt="ChatGPT Image Jun 2, 2026, 12_14_33 AM" src="https://github.com/user-attachments/assets/29a45a44-0cd2-42fa-862e-2b63213a366a" />

# HTTP Verbs (Methods)

HTTP verbs define what action you want to perform on a resource.

## Common HTTP Methods

| Verb        | Purpose                        | Example                                                          |
| ----------- | ------------------------------ | ---------------------------------------------------------------- |
| **GET**     | Retrieve data (read-only)      | `GET /api/users/123` - Get user 123                              |
| **POST**    | Create new resource            | `POST /api/users` - Create a new user                            |
| **PUT**     | Replace/update entire resource | `PUT /api/users/123` - Update user 123 completely                |
| **PATCH**   | Partial update to resource     | `PATCH /api/users/123` - Update only email field                 |
| **DELETE**  | Remove resource                | `DELETE /api/users/123` - Delete user 123                        |
| **HEAD**    | Get headers only (no body)     | `HEAD /api/users/123` - Check if user exists                     |
| **OPTIONS** | Get allowed methods            | `OPTIONS /api/users` - Returns allowed methods such as GET, POST |
| **CONNECT** | Create tunnel (for HTTPS)      | Used for HTTPS through proxies                                   |
| **TRACE**   | Echo request (debugging)       | Used to check if request was modified                            |

---

# What is Idempotent?

**Idempotent** means:

> Making the same request multiple times has the same effect as making it once.

In other words, whether you send the same request **1 time** or **10 times**, the server ends up in the same state.

## Idempotent Methods ✅

* GET
* PUT
* DELETE
* HEAD
* OPTIONS
* TRACE

### Example

```http
DELETE /api/users/123
DELETE /api/users/123
DELETE /api/users/123
```

After the first request, user `123` is deleted.

The second and third requests do not change the final state.

Result = Same state → **Idempotent**

---

## Non-Idempotent Methods ❌

* POST
* PATCH *(typically considered non-idempotent)*

### Example

```http
POST /api/orders
```

Sending this request multiple times may create multiple orders.

Result = Different state → **Non-Idempotent**

---

# Why Idempotency Matters in REST APIs

## 1. Network Reliability

If a request times out, clients can safely retry idempotent methods without worrying about unintended side effects.

Example:

```http
PUT /api/users/123
```

If the response is lost, the client can resend the request safely.

---

## 2. Prevents Duplicates

Critical for systems such as:

* Payment APIs
* Order Management Systems
* Banking Transactions

You do not want:

```text
1 Payment Request
      ↓
Charged Twice
```

Idempotency helps prevent duplicate processing.

---

## 3. Better Caching

Safe and idempotent methods can be cached by:

* Browsers
* CDNs
* Reverse Proxies

Especially:

```http
GET /api/products
```

This improves performance and reduces server load.

---
# How to Prevent Multiple Calls for Idempotent Operations

## 1. Idempotency Keys (Most Important)
  
  * Client generates a unique key (UUID) for each request
  * Sends it in a header: Idempotency-Key: abc-123-xyz
  * Server stores the key + response in cache/database
  * If same key arrives again → return cached response instead of processing

## 2.Client-Side Protections

  | Technique                  | How It Works                                                   |
  | -------------------------- | -------------------------------------------------------------- |
  | Disable button after click | Prevent user clicking "Submit" twice in UI dev                 |
  | Debounce rapid clicks      | Wait 300ms before allowing next submission                     |
  | Generate key once          | Generate idempotency key when page loads, reuse on retry zuplo |
  | Track request state        | Don't retry if you got a response (even if it was 500) stripe  |

## 3.Distributed Locks (For High Concurrency)
  For critical operations (payments, orders), use a distributed lock on the request ID

## 4.Unique Constraints in Database
  Add a unique constraint on request ID to prevent duplicate records at the database level

---
# HTTP Status Codes

| Situation                                 | Status Code | Status Name           |
| ----------------------------------------- | ----------- | --------------------- |
| GET succeeds                              | 200         | OK                    |
| POST creates resource                     | 201         | Created               |
| DELETE succeeds (no response body)        | 204         | No Content            |
| Resource exists but not changed           | 304         | Not Modified          |
| Bad request (invalid JSON, missing field) | 400         | Bad Request           |
| Not logged in / token expired             | 401         | Unauthorized          |
| Logged in but no permission               | 403         | Forbidden             |
| Resource doesn't exist                    | 404         | Not Found             |
| Rate limited                              | 429         | Too Many Requests     |
| Your code crashed                         | 500         | Internal Server Error |
| Database down / service overloaded        | 503         | Service Unavailable   |

---

# Status Code Categories

| Range | Category      | Meaning                                 |
| ----- | ------------- | --------------------------------------- |
| 1xx   | Informational | Request received, continue processing   |
| 2xx   | Success       | Request completed successfully          |
| 3xx   | Redirection   | Further action required                 |
| 4xx   | Client Error  | Problem with the request sent by client |
| 5xx   | Server Error  | Problem occurred on the server          |

---

---

### Difference Between 401 and 403

**401 Unauthorized**

* User is not authenticated.
* Missing/invalid/expired token.

Example:

```http
GET /api/users
Authorization: InvalidToken
```

Response:

```http
401 Unauthorized
```

---

**403 Forbidden**

* User is authenticated.
* User does not have permission.

Example:

```http
DELETE /api/admin/users/123
```

Response:

```http
403 Forbidden
```

---

### Difference Between 200, 201, and 204

| Code           | Meaning                                      |
| -------------- | -------------------------------------------- |
| 200 OK         | Request succeeded and response body returned |
| 201 Created    | New resource created                         |
| 204 No Content | Request succeeded but no response body       |

Example:

```http
GET /api/users/123
→ 200 OK

POST /api/users
→ 201 Created

DELETE /api/users/123
→ 204 No Content
```

---
