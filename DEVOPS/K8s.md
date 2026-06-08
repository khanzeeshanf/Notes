<img width="1406" height="726" alt="image" src="https://github.com/user-attachments/assets/b2e796d7-6502-4063-a5fa-f26c73146939" /># What is Kubernetes?

Kubernetes is an open-source container orchestration framework originally developed by Google. It is designed to manage large-scale containerized applications across various environments (physical, virtual, or cloud).

##Why is it needed? 

It solves the complexity of managing hundreds or thousands of containers (often used in microservices) by ensuring high availability (no downtime), scalability (performance), and disaster recovery (data restoration).

## Architecture

Master Node: The "brain" of the cluster. It runs critical processes like the API Server (the entry point), Scheduler (decides where containers run), Controller Manager (monitors cluster health), and etcd (the key-value storage containing the cluster's current state).
Worker Nodes: Where the actual applications run. Each node runs a kubelet process to communicate with the master and host the container workloads.
Virtual Network: Spans all nodes to allow communication between them, effectively treating the cluster as one powerful machine.

## Basic Concepts

Pods: The smallest unit in Kubernetes. A pod is a wrapper around a container; usually, one pod equals one application. If a container dies, the pod restarts it.
Services: Because pods are ephemeral (they can die and get new IPs), Services act as a stable, permanent IP address and load balancer to ensure communication remains uninterrupted between components.

## Configuration 

Users interact with the cluster via the API Server using declarative YAML or JSON configuration files.
The system uses a desired state model: you declare how many replicas you want, and Kubernetes constantly works to ensure the actual cluster state matches your declaration.


**Kubernetes (K8s) Overview**

Kubernetes is an open-source system originally developed by Google and now maintained by the Cloud Native Computing Foundation (CNCF). It automates the deployment, scaling, and management of containerized applications, ensuring they run consistently and reliably.

**Key Benefits**
* **Deployment Control:** Facilitates rolling out and rolling back application versions.
* **Service Discovery & Load Balancing:** Manages exposing applications to external traffic.
* **Storage Orchestration:** Handles data storage requirements.
* **Self-Healing:** Automatically replaces and reschedules failed containers.


**Architecture**
<img width="1267" height="451" alt="image" src="https://github.com/user-attachments/assets/dd751fa4-98e2-423c-8351-b2686dbee0ce" />

* **Master Node (Control Plane):** Manages the desired state of the cluster. Key components include:
    * **etcd:** A key-value store for cluster state and configuration.
    * **Control Manager:** Handles replication, self-healing, and storage tasks.
    * **API Server:** The primary interface for interacting with the cluster.
    * **Scheduler:** Determines which nodes should run specific workloads.
* **Worker Node:** Where containers actually run. Key components include:
    * **Kubelet:** Manages pod lifecycles and communicates with the API server.
    * **Container Runtime:** Pulls and executes container images.
    * **Kube Proxy:** Manages network connectivity and services.

**Node Pools**
* **System Node Pool:** Created by default in Azure Kubernetes Service (AKS), containing critical components like CoreDNS, the metric server, and the OMS agent.
* **User Node Pool:** Optional pools created by the user for deploying specific applications.

**Creating an AKS Cluster**
* The process involves setting up a resource group, choosing a cluster configuration (Dev/Test), selecting a Kubernetes version, and defining node sizes.
* AKS provides a managed control plane, meaning users are only charged for the worker nodes they provision.
* Connectivity is established by connecting the AKS resource to a local environment using `kubectl` commands and configuration files.
* Tools like *Lens* can be used to provide a graphical interface for managing cluster objects like pods, deployments, and stateful sets.







<img width="1406" height="726" alt="image" src="https://github.com/user-attachments/assets/c48184d7-cf89-4913-b995-363971382ca4" />




