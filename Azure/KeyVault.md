# What is Azure Key Vault?
Azure Key Vault is a secure cloud service that safeguards cryptographic keys, secrets, and certificates used by cloud applications and services.  
It's backed by `Hardware Security Modules (HSM)` and provides centralized management for sensitive information, keeping it out of your source code

Key Vault is not just a storage — it's a `cryptographic control plane` that controls how secrets, keys, and certificates are used. Most importantly, keys never leave the vault.

<img width="1024" height="1536" alt="Azure Key Vault" src="https://github.com/user-attachments/assets/a13b747e-1ab7-4fe1-a962-da8adef042d7" />



## What Type of Data Do We Store in Key Vault?
You can store three main types of data:

| Type         | Examples                                                                             |
| ------------ | ------------------------------------------------------------------------------------ |
| Secrets      | Passwords, API keys, connection strings, tokens, license keys  |
| Keys         | Cryptographic keys for encryption/decryption, signing keys         |
| Certificates | SSL/TLS certificates, public key certificates                       |


`Common examples: Database connection strings, Azure storage account keys, authentication tokens, SSH private keys, email SMTP credentials`


## What is Security in Key Vault?
Security in Key Vault refers to:

- [ ] **Encryption at rest**: All data is encrypted using FIPS 140-validated keys  
- [ ] **Access control**: RBAC (Role-Based Access Control) or access policies  
- [ ] **Network security**: Private endpoints, firewalls, virtual network rules  
- [ ] **Audit logging**: All access is logged for complianc  
- [ ] **HSM protection**: Keys are generated and protected by hardware security modules  

## What is FIPS?
FIPS = Federal Information Processing Standards
FIPS are security standards developed by NIST (National Institute of Standards and Technology) for U.S. government computer systems



## What is HSM Protection
HSM = Hardware Security Module
- An HSM is a physical hardware device (like a specialized computer chip) that:

- Stores cryptographic keys in a tamper-resistant, hardened enclosure

- Performs cryptographic operations (encryption, decryption, signing) inside the hardware

- Never exposes keys to the outside world — keys stay inside the HSM

  In Azure Key Vault Terms
**Software-backed keys (Standard tier):**

```text
Key stored encrypted in database → When you encrypt, key is loaded into memory
⚠️ Key is in memory (can be accessed by attacker)
```

**HSM-backed keys (Premium tier):**

```text
Key stored inside HSM hardware → When you encrypt, data sent TO HSM, HSM encrypts it
✅ Key NEVER leaves HSM, never in your server memory
```


| Question             | Answer                                                                                               |
| -------------------- | ---------------------------------------------------------------------------------------------------- |
| What is HSM?         | Hardware Security Module — physical device storing keys, operations happen inside, keys never exposed|
| Why HSM better?      | Keys never in server memory, tamper-resistant, single-tenant, physical security                      |
| What is FIPS?        | Federal Information Processing Standards — NIST security certification for crypto modules            |
| FIPS 140-3 Level 3?  | Highest crypto security: HSM, tamper-resistant, government-grade                                     |
| Standard vs Premium? | Standard = software (FIPS 140 Level 1), Premium = HSM (FIPS 140-3 Level 3)                           |

`Would you use Standard or Premium Key Vault for encrypting customer banking data?"`

## Two Types of Containers in Key Vault?
| Container Type    | What It Stores                                      | HSM Support    |
| ----------------- | --------------------------------------------------- | -------------- |
| Vaults            | Software and HSM-backed keys, secrets, certificates | Yes (both)     |
| Managed HSM Pools | Only HSM-backed keys                                | Yes (HSM only) |

## Pricing Tiers?
| Tier     | Encryption                         | HSM Protection | Best For                              |
| -------- | ---------------------------------- | -------------- | --------------------------------------|
| Standard | Software (FIPS 140 Level 1)        | No             | Most applications, cost-effective     |
| Premium  | HSM-protected (FIPS 140-3 Level 3) | Yes            | High-security, compliance-heavy apps  |




## Why Use Key Vault Over Local Settings?

| Aspect         | Local Settings                         | Key Vault                                       |
| -------------- | -------------------------------------- | ----------------------------------------------- |
| Security       | Secrets in code/config files (exposed) | Encrypted, HSM-backed, never in code  |
| Access Control | Limited                                | RBAC, managed identity, access policies  |
| Rotation       | Manual, error-prone                    | Automated secret/key rotation   |
| Audit          | No tracking                            | Complete audit logs              |
| Scalability    | Limited                                | Global, enterprise-scale       |
| Compliance     | Hard to meet standards                 | Built-in compliance (FIPS 140)   |

```
┌─────────────────────────────────────────────────────────────┐
│  AUTO-ROTATION WORKFLOW                                     │
└─────────────────────────────────────────────────────────────┘

Day 0:     Secret created with 60-day expiry
           Stored in Key Vault as "sql-server-password"

Day 30:    ⚠️ 30 days before expiry → Event Grid triggers
           Event: "Secret Near Expiry"
           
Day 30:    Azure Function executes:
           1. Generates new random password
           2. Creates new version in Key Vault
           3. Updates SQL Server with new password
           4. Previous version marked as deprecated

Day 31-60: Application uses NEW password (version 2)
           OLD password (version 1) still valid (overlap period)

Day 60:    Old password expires and is purged
           Only new password active
```

## Real-Life Example
Scenario: Your .NET application needs to connect to an Azure SQL Database.

Without Key Vault:

```csharp
// BAD: Password in code
string connectionString = "Server=mydb;User ID=admin;Password=secretpass123";
```
With Key Vault:

```csharp
// GOOD: Fetch secret at runtime
string secret = await keyVaultClient.GetSecretAsync("sql-connection-string");
```

- our React frontend needs an API key for a third-party service. Store it in Key Vault, fetch via Azure backend with managed identity, never expose to frontend.


## Key Features of Azure Key Vault

Centralized secrets management - Single place for all secrets

HSM-backed keys - Premium tier with FIPS 140-3 Level 3 validation

Automated rotation - Auto-rotate secrets/certificates

Managed Identity integration - No credentials in code

RBAC access control - Azure RBAC or access policies

Private endpoints - Network isolation

Soft delete & purge protection - Recovery from accidental deletion

Audit logging - Full access tracking via Azure Monitor

Certificate management - Import, create, and manage certificates

Multi-tier support - Standard (software) and Premium (HSM)


## How Authentication and Authorization Done in Key Vault?

### Authentication
**Managed Identity (most common)**: Azure resources authenticate without credentials

**Service Principal**: Application uses client ID + secret/certificate

**Azure AD**: User authentication via Azure Active Directory


### Authorization

| Method          | How It Works                                         | Best For                         |
| --------------- | ---------------------------------------------------- | -------------------------------- |
| RBAC            | Azure RBAC roles (e.g., "Key Vault Secrets Officer") | Enterprise, Azure AD integration |
| Access Policies | Fine-grained permissions per secret/key/certificate  | Legacy, granular control         |

## How Do We Monitor and Logs in Key Vault?

- [ ] **Azure Monitor**: All access logs sent to Azure Monitor

- [ ] **Audit Logs**: Tracks who accessed what, when, and from where

- [ ] **Log Analytics**: Query logs, create dashboards, set alerts

- [ ] **Azure Activity Log**: Vault creation/deletion events

- [ ] **Diagnostic Settings**: Export logs to Storage Account, Event Hub, or Log Analytics

## Soft Delete vs Day to Retain vs Purge Protection

| Feature          | What It Is                                                 | Purpose                           |
| ---------------- | ---------------------------------------------------------- | --------------------------------- |
| Soft Delete      | Deletes item but keeps it recoverable for retention period | Recover from accidental deletion  |
| Retention Period | Number of days (7-90) item stays in soft-delete state      | Define recovery window            |
| Purge Protection | Prevents permanent deletion during retention period        | Prevent malicious/forced purge    |


