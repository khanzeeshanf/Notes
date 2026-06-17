# Microservices

A microservice is a component or piece of code that performs one specific task exceptionally well, while communicating with other services through a defined communication protocol.

# Monoliths vs. Microservices

## Monoliths
Typically consist of a single codebase. Even if modularized, they often share a single database and are deployed as a single application, making them difficult to scale or update independently.

## Microservices
Architectures where each service acts as an independent component with its own dedicated database. An API Gateway often manages routing for client applications.

# Five Key Concepts of Microservices

## High Cohesion and Low Coupling

### Cohesion
All functionality, business logic, and features related to a specific domain should reside within that service.

### Coupling
Services should be independent. They should avoid sharing databases or having internal knowledge of other services' implementation details. Using decoupled contracts (e.g., standardizing data fields for communication) minimizes dependencies.

## Business Domain Modeling

Services are structured around business features (e.g., Orders, Payments, Invoices, Notifications). Each service manages its own domain, improving clarity and ownership.

## Independent Deployability

Each microservice has its own build and deployment pipeline. This allows teams to release updates for one service without needing to redeploy or retest the entire application.

## Observability

Because the system is distributed, monitoring, logging, and tracing are essential to identify system health and diagnose issues effectively.

## Team Organization

Microservices enable smaller, focused teams to own specific services. This structure increases ownership, allows for parallel development, and eases team communication.

# Advantages of Microservices

## Autonomy of Tech Stack

Teams can select the best programming language or database for their specific service requirements.

## Robustness and Resilience

If one service fails, it does not necessarily bring down the entire system, provided proper fault tolerance is in place.

## Independent Scaling

Resources can be allocated to specific services experiencing high demand without scaling the entire infrastructure.

## Reusability

Individual services can be repurposed across different business models or use cases.

## Development Speed

Parallel workflows and reduced code conflicts lead to faster feature delivery.

# Downsides of Microservices

## Increased Costs

The overhead of managing multiple databases, extra storage, network traffic, and necessary infrastructure tools is higher than in a monolith.

## Complexity in Maintenance

Managing a distributed system requires significant investment in logging, tracing, and specialized team skills.

## Data Consistency

Distributed state management is a significant challenge. Ensuring that all services reflect the same data state (e.g., order status) can lead to intermittent discrepancies that are difficult to troubleshoot.


<img width="705" height="665" alt="image" src="https://github.com/user-attachments/assets/910ff247-f5d9-4d29-8471-9e1f6dc9c44e" />
