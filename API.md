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
