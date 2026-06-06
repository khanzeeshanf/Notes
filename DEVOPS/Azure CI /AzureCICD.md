
# What is CI/CD and Azure Pipelines?

`Definition`

**CI (Continuous Integration)**: Practice where developers frequently merge code to a shared repo, triggering automated builds and tests to catch issues early.

**CD (Continuous Delivery / Deployment)**: Automated process that delivers built artifacts to environments (dev/QA/stage/prod), optionally with approvals or full auto‑deploy.

`Azure DevOps service that automates build, test, and deployment for many languages and platforms, forming your CI/CD pipeline.`


`Every commit triggers a pipeline that builds, tests and produces an artifact; then another (or same) pipeline deploys that artifact to environments with proper gates/approvals and rollbacks`

## Pipeline types: Build vs Release vs Multi‑stage
### Build (CI) pipeline

Focus: compile, unit tests, static analysis, create an artifact (.zip, container image, etc.).
Output: versioned build artifact stored (e.g., in Azure Artifacts or pipeline artifacts).

### Release (CD) pipeline
Focus: take artifact and deploy to environments (dev → QA → prod) with approvals and gates.

### Modern approach multi‑stage

Use multi‑stage YAML: CI + CD in a single YAML with stages (build, test, deploy_dev, deploy_prod etc.)



## Pipeline agents, pools, and runners
-  Agent: Machine that runs your pipeline jobs (hosted by Microsoft or self‑hosted).
-  Agent pool: Logical grouping of agents; pipeline selects a pool, pool assigns an agent

### stages, jobs, steps, tasks
**Stage**: High‑level phase (Build, Test, Deploy). Can have approvals and checks.

**Job**: Runs on a single agent; can be parallelized.

**Step**: Single task or script (e.g., script: dotnet test).

**Task**: Pre‑built step type (e.g., DotNetCoreCLI@2, AzureWebApp@1).

### Variables, parameters, and templates
**Variables**
Store values like environment names, versions, flags.
Can be set in YAML, variable groups, or key vault.

**Parameters**
Used at template compile time; good for reusable templates (common in large orgs).

