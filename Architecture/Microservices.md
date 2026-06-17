# Microservices
Microservices means building one application as a set of small, autonomous services, where each service owns a specific business capability, runs in its own process, and can be deployed independently.

<img width="1024" height="1536" alt="Microservices" src="https://github.com/user-attachments/assets/5473d470-34e0-41ac-8f10-e4feaea79be0" />

Monolithic Architecture 
A monolith is an application built as a single, unified codebase, deployed and scaled as one component.

**Advantages**  

- [ ] Ease of Development: All code is in one place, simplifying testing and onboarding.
- [ ] Simple Deployment: Requires only one CI/CD pipeline and infrastructure.
- [ ] Debugging: Troubleshooting is easier because there is only one application to trace.
- [ ] Performance: Negligible latency between internal components.
      
**Disadvantages**  

- [ ] Bloat: Can become hard to maintain as features accumulate.
- [ ] Release Bottlenecks: Even minor changes require a full deployment of the entire application.
- [ ] Scaling Limitations: You must scale the entire application, which is inefficient and costly

## **modular monolith **
is a single application that is built as one deployable unit but organized into clearly separated modules with well-defined boundaries, where each module owns a specific business capability.

Unlike a traditional “spaghetti” monolith where everything is tightly coupled, a modular monolith enforces separation of concerns inside the same codebase, making it easier to understand, test, and even evolve into microservices later if needed.

`A modular monolith is the ‘Goldilocks’ architecture: simpler than microservices but more structured than a plain monolith. It’s often the right starting point for new or mid-sized systems, and a modular monolith can be incrementally extracted into microservices later using patterns like Strangler Fig`

where Microservices
`Microservices break an application into independent, self-contained components, each handling specific business logic with its own infrastructure and database.`



## **Microservices Communication Methods:**
**API/HTTP**: Best for synchronous calls; often uses gRPC or compression to reduce latency

**Message Brokers**: Best for asynchronous tasks, like sending emails; uses tools like RabbitMQ or AWS SQS

**Service Mesh**: Manages complex service-to-service communication, discoverability, and reliability

## Advantages

**Reliability**: Failure in one service is less likely to crash the entire system

**Technological Flexibility**: Teams can choose the best stack for each service's specific needs

**Efficient Scaling** : You can scale only the components under heavy load, saving on costs

## Disadvantages

**Development Complexity**: Testing and running the system locally is more difficult

**Operational Overhead**: Requires managing multiple CI/CD pipelines, monitoring, and debugging across services

**Infrastructure Costs**: Can be more expensive initially due to the need for separate environments for each service

## Strategic Recommendation 
**Start with a Monolith**: Ideal for new applications and startups focused on reaching the market quickly.

**Transition to Microservices**: Once the application reaches a scale where monolith limitations impede growth, break out specific high-load or critical components into services 


# API Gateway, Bulkhead, Sidecar, Strangler Fig 
 a large online retail platform (like Amazon or a major e-commerce company) that currently runs a 12-year-old legacy monolith handling Orders, Inventory, Billing, User Authentication and more

 The company wants to:

Modernize to microservices

Avoid a risky “big bang” rewrite

Enable daily releases instead of biweekly cycles

Reduce incidents by ~40%

**API Gateway**
What it is:
`A smart entry point that sits in front of your system and routes, aggregates, and manages requests. It handles authentication, rate limiting, routing, and sometimes response aggregation`
In the retail example
All client traffic (web, mobile, third-party) first hits the API Gateway.

The gateway is configured as a façade that intercepts every request.

Initially, the gateway just forwards everything to the legacy monolith (zero change for users).

Later, as new microservices are built, the gateway routes specific paths (like /auth, /billing, /inventory) to the new services, while everything else still goes to the monolith.

**Strangler Fig Pattern**  

The name “Strangler Fig” comes from a tree that grows around another tree and eventually replaces it
`A migration pattern that gradually replaces a legacy system by wrapping it with new services and routing traffic through a façade (the API Gateway). Over time, more and more functionality is moved to new services until the old monolith is “strangled” and can be removed.`

Step 1 – API Gateway Interceptor

Place the API Gateway in front of the legacy monolith.

All traffic goes through the gateway, which forwards to the monolith.

Step 2 – Extract a Single Service

Pick one manageable feature, e.g., User Authentication.

Build a new, modern Authentication Microservice in ASP.NET Core (C#).

Test it thoroughly.

Step 3 – Route the Traffic

Configure the gateway:

Requests to /auth/** → new Authentication service

Everything else → legacy monolith

Authentication is now modernized with zero downtime.

Step 4 – Strangle the Monolith

Repeat for Billing, Inventory, Orders, etc.

Over months/years, more traffic goes to new microservices.

Eventually, the legacy monolith handles zero traffic and can be safely turned off.


**Bulkhead Pattern**

`A fault-isolation pattern that separates resources (threads, connections, pools) for different parts of the system so that if one part fails, it doesn’t exhaust all resources and bring down the entire application. Think of ship bulkheads: if one compartment floods, the whole ship doesn’t sink.`

The API Gateway or a central service handles requests for multiple capabilities: Auth, Orders, Inventory, Billing, Notifications.

Without bulkhead: if the Inventory service is slow or leaking connections, it could exhaust all gateway threads/connections, causing Auth and Orders to fail too.

**With bulkhead**:

The gateway maintains separate thread pools / connection pools for each downstream service or group of services.

If Inventory fails or is slow, only the Inventory pool is affected. Auth, Orders, and Billing still have their own pools and continue working


**Sidecar Pattern**
`A pattern where helper components (logging, monitoring, proxying, TLS, configuration) are deployed as a separate container or process next to the main service, rather than being embedded in the service code. The sidecar “rides along” with the service and provides common capabilities without changing the app.`

Each microservice (Auth, Orders, Inventory, Billing) runs as a container in Kubernetes or Azure Container Apps.

Alongside each service, a sidecar container is deployed, for example:

An Envoy proxy or similar for:

TLS termination

Request routing

Metrics collection

Logging

A logging agent that collects logs and forwards to Azure Monitor / Log Analytics

A metrics collector that exposes Prometheus-style metrics


## Microservice Example with azure


Core Architecture Components
1. Front-End (UI)
Customer Website: Built using Angular, this is the interface where users upload documents and provide personal information.
Admin UI: A separate portal restricted to company employees for reviewing, approving, or rejecting loan applications.
2. Microservices (Web APIs)
The system is broken down into independent services, each adhering to the Single Responsibility Principle:

Collection API: Responsible for ingesting initial customer data.
Validation API: Handles data and document verification.
Verification API: Manages final background checks (credit scores, tax reports, defaulter status).
3. Data Storage & Security
Azure SQL Database: Used for storing structured relational data. While microservices typically have their own databases, a shared database can be used based on specific requirements.
Azure Blob Storage: Dedicated to storing non-relational files, such as customer-uploaded documents (e.g., JPG images).
Azure Key Vault: Centralized storage for sensitive information like database connection strings and passwords. This prevents developers from accessing hardcoded secrets in configuration files.
4. Communication & Orchestration
Azure Service Bus: Acts as the message broker enabling asynchronous communication between APIs. It uses the Pub-Sub (Publish/Subscribe) model to pass data/events between services without tight coupling.
API Management (APIM): Acts as an API Gateway, providing a centralized authentication layer and security for all internal APIs.
Key Design Benefits
Fault Isolation: If one API fails, it does not necessarily crash the entire system.
Independent Scaling & Deployment: Updates, bug fixes, or enhancements to one service do not require the entire application to be taken offline.
Improved Maintainability: By decoupling services, teams can work on different functional areas without stepping on each other's toes.
