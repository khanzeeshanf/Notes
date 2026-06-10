# Study Notes: Azure API Management Fundamentals

## Overview
*Azure API Management* (APIM) is a comprehensive service designed to help organizations **create, manage, secure, and analyze** APIs at scale. It acts as a gateway between backend services and API consumers.

## Key Capabilities

### 1. API Lifecycle & Integration
* **Multi-Protocol Support:** APIM supports various API types, including *HTTP, WebSockets,* and *GraphQL*.
* **Easy Registration:** APIs can be registered quickly by importing *OpenAPI* definitions.
* **Versioning and Revisions:** Facilitates smooth transitions and continuous improvements by managing different iterations of an API without disrupting existing consumers.
* **First-Party Support:** Deep integration with Azure services like *App Service, Azure Functions,* and *Logic Apps*.

### 2. Management & Configuration
* **Testing Console:** Includes a built-in testing console in the *Azure Portal* for real-time verification of API calls.
* **Policies:** A set of over 60 configurable rules used to modify API behavior, such as:
    * Authentication
    * Rate limiting
    * Caching
    * Data transformation
* **Co-pilot Integration:** Assists in writing and iterating on policies with AI-driven support.

### 3. Security & Governance
* **Credential Management:** Essential for securing third-party API calls (e.g., GitHub APIs) by properly applying necessary authentication tokens.
* **Workspaces:** Allows for isolation between different API teams, enabling autonomy while maintaining **central governance**.
* **Microsoft Defender for APIs:** Provides advanced security features to detect and mitigate potential threats to API infrastructure.

### 4. Monitoring & Analytics
* **Usage Metrics:** Offers detailed analytics to provide insights into API traffic and usage patterns, enabling informed business and technical decisions.


  <img width="1079" height="576" alt="image" src="https://github.com/user-attachments/assets/74c37b5e-e929-459e-a91f-378e7af9de67" />

  1. Core concepts & building blocks
What is Azure API Management (APIM)?
APIM is a fully managed service that sits in front of your backend APIs and provides a unified gateway for publishing, securing, transforming, and monitoring them.

Think of it as the “front door” for all your internal, partner, and public APIs, regardless of whether they run in Azure, on‑prem, or other clouds.

Main components

API gateway: Executes policies, exposes endpoints, and routes to backend services.

Developer portal: Self‑service portal for developers to discover APIs, read docs, test, and get keys.

Management plane: Where admins define APIs, products, policies, users, and automation (ARM/Bicep/Terraform).

Key APIM objects

API: Logical wrapper around one or more backend services, exposing operations.

Operation: Individual endpoint (e.g., GET /orders/{id}).

Product: Bundle of APIs with a usage plan (quotas, rate limits), which developers subscribe to.

Subscription: Grants a consumer access to products via subscription key.

2. Tiers, scaling, and FAANG‑style choices
Pricing tiers and use cases

Developer: Single‑node, non‑SLA, for dev/test only.

Basic/Standard: Production use, scale‑out by adding units, but limited features vs Premium.

Premium: Multi‑region deployment, VNet integration (external/internal), high scale, self‑hosted gateway.

Consumption: Serverless, pay‑per‑call, good for low/variable traffic or event‑driven use.

Scaling model

Scale by increasing the number of units (scale out) or moving to a higher tier.

Premium supports deploying the same APIM instance to multiple regions for global scale and proximity.

When to choose APIM vs just an API Gateway (e.g., App Gateway/NGINX)

APIM gives full API lifecycle (portal, versioning, products, analytics, policies), not just L7 routing.

For microservices behind AKS, common pattern is: Client → APIM → (optional App Gateway/Ingress) → AKS.

3. API design, versioning & revisions
Versioning

APIM supports versions (e.g., v1, v2) for an API via path (/v1), header, or query string.

Lets you evolve APIs without breaking existing consumers; both versions can coexist.

Revisions

Revisions are for non‑breaking internal changes and testing before publishing new config to consumers.

You can test a revision privately and then make it current without changing the public version contract.

Products and plans

Group APIs into products (e.g., “Public API”, “Partner API”) with different quotas, rate limits, and approval flows.

4. Policies: the real power of APIM
Policies are XML‑based building blocks that run in pipeline stages (inbound, backend, outbound, on-error).

4.1 Security & access control policies
Subscription key / key‑based access

Require subscription key in header or query string to call APIs; keys linked to products.

OAuth 2.0 / JWT validation

validate-jwt policy validates access tokens from Azure AD, B2C, or other identity providers.

You can enforce scopes, audiences, issuers, and claims for authorization.

IP filtering & client certs

Use check-header, check-headers, and ip-filter‑style logic to only allow specific client IP ranges.

For mutual TLS, APIM can validate client certificates.

4.2 Rate limiting, quota, and spike control
Rate limiting

rate-limit or rate-limit-by-key to limit number of calls per interval per client/subscription.

Prevents abuse and protects backend from traffic bursts.

Quota

quota-by-key to enforce daily/monthly call volumes for a key (e.g., 10k calls/month).

4.3 Transformation & routing
Header & query manipulation

set-header, set-query-parameter to add/override headers/params before calling backend.

Body transformation

set-body and xml-to-json / json-to-xml to change payload formats so clients and backends can be decoupled.

URL rewrite & backend selection

set-backend-service to route requests to different backends based on conditions (A/B testing, canary, region routing).

4.4 Caching and performance
Response caching

cache-lookup / cache-store or the simplified cache policy to cache responses at the gateway.

Reduces latency, load on backend, and bandwidth usage for GET/Idempotent operations.

5. Networking: public, VNet, internal, self‑hosted gateway
APIM network modes (Premium)

External: Public IP, can also integrate with VNet for backend access.

Internal: APIM is only reachable via an internal load balancer in your VNet; no public endpoint.

VNet integration for backend access

Internal VNet mode lets APIM call private backends (VMs, App Service with private endpoint, on‑prem via VPN/ExpressRoute).

Important for compliance scenarios where backends are not exposed publicly.

Self‑hosted gateway

APIM’s gateway component can run as a container on‑prem or in other clouds, connected to the central APIM management plane.

Great for hybrid: central governance + local gateway near legacy systems with low latency.

6. Security best practices (FAANG‑style discussion points)
Identity & auth

Front APIs with OAuth2/OIDC via Azure AD/B2C; APIM validates tokens with validate-jwt.

Use different products and policies for public vs internal vs partner consumers.

mTLS and IP restrictions

For highly sensitive APIs, require client certificates and restrict IP ranges at APIM + network layer.

Backend protection

Keep backends private (VNet, private endpoints, NSGs); only APIM and internal networks can call them.

APIM becomes the only public surface (or even that is private in internal mode).

Secrets & configuration

Store backend credentials and keys in Key Vault, referenced by APIM named values (variables).

Use managed identities for APIM to fetch secrets from Key Vault.

7. Observability: logging, metrics, and analytics
Built‑in analytics

APIM provides analytics on calls, success/failure rates, latency per API/operation, and consumer usage.

Useful for identifying hot APIs, abusive clients, and capacity planning.

Integration with Application Insights

APIM can send gateway logs to Application Insights for richer querying, correlation, and alerting.

You can log request/response details (careful with PII), correlation IDs, and custom events.

Log destinations

Send diagnostics to Log Analytics, Event Hub, or Storage for SIEM integration and long‑term retention.

KQL queries

Use KQL in Log Analytics or App Insights to analyze traffic patterns, error spikes, and latency trends.

8. CI/CD and automation
Infrastructure as Code

APIM can be fully defined with ARM/Bicep/Terraform: APIs, operations, policies, products, users.

Recommended for enterprise so that changes are versioned and repeatable across environments.

Dev → Test → Prod promotion

Common patterns:

Use source control for API definitions (OpenAPI), policies, and scripts.

Deploy APIM config via pipelines to each environment (or use multiple APIM instances per environment).

Blue‑green at API level

Use versions/revisions + routing policies to gradually shift traffic to new backend versions.

9. Typical FAANG‑style scenario questions you should be ready for
Examples of how above topics come together (you can prepare answers using these headings):

“Design a secure public API platform for mobile apps with throttling, versioning, and monitoring.”

“Expose on‑premises APIs to partners with strict IP whitelisting and no public backend exposure.”

“Migrate monolith API to microservices behind APIM, with gradual rollout and backward compatibility.”

“Implement multi‑tenant API where each tenant has quotas and isolated analytics.”


