# What is Kubernetes?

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

