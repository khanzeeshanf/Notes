# What is Docker?
- Docker is a platform designed to help developers build, share, and run container applications. We handle the tedious setup, so you can focus on the code
- It packages software into standardized units called containers that include everything the application needs to run: libraries, system tools, code, and runtime
<img width="1024" height="1536" alt="Docker" src="https://github.com/user-attachments/assets/e036a6c4-c6dd-45b1-8eee-fa1636287e28" />

- Docker is an OS‑level virtualization (or containerization) platform, which allows applications to share the host OS kernel instead of running a separate guest OS like in traditional virtualization.

-   This design makes Docker containers lightweight, fast, and portable, while keeping them isolated from one another.

-   **Before Docker,** deploying applications across different environments was a nightmare. Differences in dependencies, library versions, and OS configurations led to the infamous “works on my machine” problem.

-   Docker solves this by standardizing the runtime environment. By bundling the application code with its specific dependencies into a single unit, it ensures the software runs identically whether it’s on a developer's laptop, a test server, or a cloud cluster.

-   <img width="800" height="400" alt="image" src="https://github.com/user-attachments/assets/01495c38-e323-45f8-9c09-d536fc9aeae3" />

### Docker Architecture and Working

Docker makes use of a client-server architecture.

- The Docker client talks with the docker daemon which helps in building, running, and distributing the docker containers.
- The Docker client runs with the daemon on the same system or we can connect the Docker client with the Docker daemon remotely.
- With the help of REST API over a UNIX socket or a network, the docker client and daemon interact with each other.

### Components of Docker
The following are the some of the key components of Docker:

- [ ]  Docker Engine: Docker Engine has a core part docker daemon , that handles the creation and management of containers.
- [ ]  Dockerfile: It is a file that describes the steps to create an image quickly.
- [ ]  Docker Image: Docker Image is a read only template that is used for creating containers, containing the application code and dependencies.
- [ ]  Docker Hub: It is a cloud based repository that is used for finding and sharing the container images.
- [ ]  Docker Registry: It is a storage distribution system for docker images, where you can store the images in both public and private modes.



| Aspect      | Explanation                                                                                       |
| ----------- | ------------------------------------------------------------------------------------------------- |
| Container   | A lightweight, standalone executable package containing an application + all dependencies         |
| Image       | A template/format for creating containers; containers are running instances of images             |
| Isolation   | Containers run in loosely isolated environments with OS-level virtualization docs.                |
| Portability | "Runs the same way on any computer or server" — eliminates "works on my machine" problems         |




## How to deploy web api application in Docker

## Dotnet Web API flow
- if your .NET Web API is already ready on your local machine, then Docker becomes the packaging step first, and deployment comes after that.
- The usual flow is: create a Dockerfile, build an image locally, test it locally, push it to a registry, then deploy that image either to Azure App Service or Kubernetes.

### Overall steps 
`Local code -> Docker image -> Container registry -> Azure App Service or Kubernetes.`

- [ ]  Add a Dockerfile to your Web API project.

- [ ]  Build the Docker image locally with docker build.

- [ ]  Run it locally with docker run and verify the API works.

- [ ]  Push the image to a registry such as Azure Container Registry.

- [ ]  Point Azure App Service or Kubernetes to that image.

### Step 1: Dockerize locally
In your .NET Web API project, create a Dockerfile like this production-style multi-stage
```
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln .
COPY MyApi/*.csproj ./MyApi/
RUN dotnet restore

COPY MyApi/. ./MyApi/
WORKDIR /src/MyApi
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MyApi.dll"]
```

Then build and test locally:

```bash
docker build -t myapi:1.0 .
docker run -d -p 8080:8080 --name myapi-container myapi:1.0
```

If your API opens correctly on http://localhost:8080, your image is ready for deployment.

### Step 2: Push image to registry
Azure recommends logging in to Azure and then authenticating Docker to Azure Container Registry with az acr login.

Images must be tagged with the fully qualified registry name, such as `myregistry.azurecr.io/myapi:1.0`, before pushing

```
az login
az acr login --name myregistry

docker tag myapi:1.0 myregistry.azurecr.io/myapi:1.0
docker push myregistry.azurecr.io/myapi:1.0
```
After this, your image is stored in ACR and can be consumed by App Service or Kubernetes. 

`Azure Container Registry is meant to store and manage private container images for these deployment scenarios.`

### Azure App Service path
- [ ] For Azure App Service, create a Web App with Publish = Container, choose Linux for a typical ASP.NET Core container deployment, and then select your Azure Container Registry, image, and tag in the Container tab.
- [ ] Microsoft states that App Service pulls the image from the registry each time the app starts, and if you push a new image, restarting the app triggers it to pull the updated one


### Kubernetes path
- [ ] For Kubernetes, the image must first exist in a registry, because Kubernetes deployments refer to container images rather than local source code.
- [ ] The Kubernetes docs describe a Deployment as the resource that manages Pods for an application workload, and container images are the software bundles Kubernetes runs in those Pods

### Container vs Image
| Aspect     | Docker Image                                                    | Docker Container                                                                  |
| ---------- | --------------------------------------------------------------- | --------------------------------------------------------------------------------- |
| What it is | A read-only template/blueprint (like a class in OOP)  | A running instance of an image (like an object from a class)           |
| State      | Immutable, frozen snapshot stackoverflow                        | Running (or stopped), has writable layer, can have state circleci                 |
| Contains   | Code, runtime, libraries, dependencies, config docker           | The image + a thin writable layer + process + network + filesystem state circleci |
| Analogy    | Blueprint for a house circleci                                  | The actual house you live in                                              |
| Multiple?  | Can have many images (versions)                                 | Can create many containers from one image                                 |


`One image can create many containers (e.g., 3 replicas of your Web API)`
Docker philosophy: "One process per container"

`One container = one image only — you cannot combine multiple images into a single container`

### use of CI/CD Pipeline

`Code commit → Build → Docker image → Push to registry → Deploy to App Service/Kubernetes`

ymal example

```
trigger:
  - main

pool:
  vmImage: 'ubuntu-latest'

variables:
  azureSubscription: 'your-azure-subscription'
  containerRegistry: 'myregistry'
  repository: 'myapi'
  dockerfilePath: '**/Dockerfile'
  tag: '$(Build.BuildId)'

steps:
  # Step 1: Build and push Docker image to ACR
  - task: Docker@2
    inputs:
      containerRegistry: $(azureSubscription)
      repository: $(repository)
      command: 'buildAndPush'
      dockerfile: $(dockerfilePath)
      tags: |
        $(tag)
        latest

  # Step 2: Deploy to Azure App Service
  - task: AzureRmWebAppDeployment@4
    inputs:
      ConnectionType: 'AzureRM'
      azureSubscription: $(azureSubscription)
      appType: 'webAppLinux'
      WebAppName: 'myapi-app'
      runtimeStack: 'DOCKER|myregistry.azurecr.io/myapi:$(tag)'
```

### Two CI/CD Approaches
| Approach                      | How it works                                                                                     | Pros                                                                                          | Cons                                                                                     |
| ----------------------------- | ------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| Without Docker (Code-based)   | Build .NET app → publish → deploy code directly to App Service reddit+1                          | -  Simple setup-  No Docker knowledge needed-  Faster local testing                           | -  Less portable-  Environment-specific dependencies-  Harder to replicate exact runtime |
| With Docker (Container-based) | Build .NET → Docker image → push to registry → deploy container to App Service learn.microsoft+2 | -  Fully portable-  Identical runtime everywhere-  Easy rollback-  Standard for microservices | -  Need Docker knowledge-  Slightly larger image-  More layers                           |


| No Docker                                                | With Docker                                                   |
| -------------------------------------------------------- | ------------------------------------------------------------- |
| Deploys code files (.dll, .exe, content) learn.microsoft | Deploys container image from registry learn.microsoft+1       |
| App Service runs on built-in .NET runtime                | App Service runs your container with its own runtime          |
| Environment-specific config matters                      | Everything is in the image (self-contained)                   |
| GitHub Actions can deploy directly reddit                | Must push to registry first (ACR, Docker Hub) learn.microsoft |

### when to choose docker 


**Microservices Architecture**
Real-life example:
`Your e-commerce company is building a platform with these services:`

- User Service (.NET 8)

- Product Service (.NET 6)

- Payment Service (Node.js 18)

- Order Service (Python 3.11)

- Database (SQL Server)

- Without Docker:

You need to install .NET 8, .NET 6, Node.js 18, Python 3.11 on every machine

Different versions conflict with each other

docker image run can help develper


