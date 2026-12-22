# eShopMicroservices

A cloud-native, event-driven microservices reference architecture built with **.NET 9 / ASP.NET Core**. This project demonstrates the progressive evolution of a distributed system—from running locally on bare metal, to containerization with Docker Compose, and finally to full orchestration in Kubernetes (Docker Desktop & Azure Kubernetes Service).

---

## 🌿 Repository Branch Structure

This repository is organized into progressive branches so you can explore each stage of the architecture independently:

| Branch | Execution Environment | Description |
| :--- | :--- | :--- |
| **`master`** | **Local Host (Bare Metal)** | Runs the .NET microservices and API Gateway directly on your local machine via Kestrel/Visual Studio, connecting to local database and broker instances. |
| **`feature/docker-containers`** | **Docker Compose** | Containerizes all microservices, gateways, databases, message brokers, and observability tools into an isolated multi-container network via `docker-compose.yml`. |
| **`feature/kubernetes`** | **Kubernetes (K8s / AKS)** | Full cloud-native orchestration using Kubernetes manifests (`Deployments`, `StatefulSets`, `Services`, `ConfigMaps`, and `Secrets`) for local Docker Desktop K8s and Azure Kubernetes Service (AKS). |

---

## 🏗️ System Architecture

The solution implements **Polyglot Persistence**, **Event-Driven Communication**, **API Gateway Routing**, and **Distributed Tracing**:

```text
                        [ Client / Postman / Frontend ]
                                       │
                                       ▼
                        ┌─────────────────────────────┐
                        │    Eshop.Gateway (YARP)     │
                        └──────────────┬──────────────┘
                                       │
         ┌─────────────────────────────┼─────────────────────────────┐
         ▼                             ▼                             ▼
┌─────────────────┐           ┌─────────────────┐           ┌─────────────────┐
│   Catalog.API   │           │  Ordering.API   │           │   Payment.API   │
│ (ASP.NET Core)  │           │ (ASP.NET Core)  │           │ (ASP.NET Core)  │
└────────┬────────┘           └────────┬────────┘           └────────┬────────┘
         │                             │                             │
         ▼                             ▼                             │
┌─────────────────┐           ┌─────────────────┐                    │
│   PostgreSQL    │           │     MongoDB     │                    │
│   (EF Core)     │           │ (Mongo Driver)  │                    │
└─────────────────┘           └────────▲────────┘                    │
                                       │                             │
                                       │ (Subscribes)                │ (Publishes)
                        ┌──────────────┴──────────────┐              │
                        │    RabbitMQ (MassTransit)   │◄─────────────┘
                        │     Event-Driven Broker     │
                        └──────────────┬──────────────┘
                                       │
                                       ▼
                        ┌─────────────────────────────┐
                        │  OpenTelemetry & Jaeger UI  │
                        │    (Distributed Tracing)    │
                        └─────────────────────────────┘
```

### Core Services & Tech Stack
* **API Gateway (`Eshop.Gateway`)**: Built with **YARP (Yet Another Reverse Proxy)** to provide a single unified entry point (`localhost:5000`) and internal cluster routing.
* **Catalog Service (`Catalog.API`)**: Manages product data using **PostgreSQL** and **Entity Framework Core**.
* **Ordering Service (`Ordering.API`)**: Handles order fulfillment using **MongoDB** (Polyglot Persistence) and consumes asynchronous payment/order events.
* **Payment Service (`Payment.API`)**: Stateless microservice that processes payment requests and publishes `PaymentConfirmed` integration events to **RabbitMQ** via **MassTransit**.
* **Event-Driven Messaging**: Asynchronous inter-service communication powered by **MassTransit** and **RabbitMQ** using a shared contracts library.
* **Distributed Observability**: Centralized structured logging and end-to-end request tracing using **OpenTelemetry**, **Serilog**, and **Jaeger**.

---

## 🚀 Getting Started

### Prerequisites
* [.NET 9.0 SDK](https://microsoft.com ".NET 9.0 SDK download")
* [Docker Desktop](https://docker.com "Docker Desktop download")
* [kubectl](https://kubernetes.io "kubectl install") *(for the `feature/kubernetes` branch)*
* [Azure CLI](https://microsoft.com "Azure CLI install") *(optional, for AKS cloud deployment)*

---

### 1️⃣ Running on `master` (Direct Local Execution)
1. Switch to the `master` branch:
   ```bash
   git checkout master
   ```
2. Ensure local instances of **PostgreSQL**, **MongoDB**, and **RabbitMQ** are running and match the connection strings in each service's `appsettings.Development.json`.
3. Run the microservices and `Eshop.Gateway` simultaneously using Visual Studio Multiple Startup Projects or via CLI:
   ```bash
   dotnet run --project src/Gateways/Eshop.Gateway
   dotnet run --project src/Services/Catalog.API
   dotnet run --project src/Services/Ordering.API
   dotnet run --project src/Services/Payment.API
   ```

---

### 2️⃣ Running on `feature/docker-containers` (Docker Compose)
1. Switch to the Docker feature branch:
   ```bash
   git checkout feature/docker-containers
   ```
2. Build and spin up the entire stack from the root directory:
   ```bash
   docker compose up -d --build
   ```
3. **Endpoints:**
   * **API Gateway:** `http://localhost:5000`
   * **RabbitMQ Management UI:** `http://localhost:15672` (`guest` / `guest`)
   * **Jaeger Tracing Dashboard:** `http://localhost:16686`

---

### 3️⃣ Running on `feature/kubernetes` (Local K8s & Azure AKS)
1. Switch to the Kubernetes feature branch:
   ```bash
   git checkout feature/kubernetes
   ```
2. Enable Kubernetes in **Docker Desktop** and set your context:
   ```bash
   kubectl config use-context docker-desktop
   ```
3. Build the local Docker images from the root directory:
   ```bash
   docker build -t eshop-gateway:latest -f src/Gateways/Eshop.Gateway/Dockerfile .
   docker build -t eshop-catalog-api:latest -f src/Services/Catalog.API/Dockerfile .
   docker build -t eshop-ordering-api:latest -f src/Services/Ordering.API/Dockerfile .
   docker build -t eshop-payment-api:latest -f src/Services/Payment.API/Dockerfile .
   ```
   > **Note on Local Image Pull (`imagePullPolicy: Never`):**
   > * **Using `kubeadm` (Recommended):** Ensure **Use containerd for pulling and storing images** is **unchecked** in *Docker Desktop → Settings → General* so `docker build` shares its image store directly with Kubernetes.
   > * **Using `kind` (`desktop-control-plane`):** Newer Docker Desktop versions default to a `kind` node with an isolated `containerd` store. If you see `ErrImageNeverPull`, import the built images into the node before applying manifests:
   >   ```bash
   >   docker save eshop-gateway:latest | docker exec -i desktop-control-plane ctr --namespace=k8s.io images import -
   >   docker save eshop-catalog-api:latest | docker exec -i desktop-control-plane ctr --namespace=k8s.io images import -
   >   docker save eshop-ordering-api:latest | docker exec -i desktop-control-plane ctr --namespace=k8s.io images import -
   >   docker save eshop-payment-api:latest | docker exec -i desktop-control-plane ctr --namespace=k8s.io images import -
   >   ```
4. Apply the Kubernetes manifests in order:
   ```bash
   kubectl apply -f config-and-secrets.yaml
   kubectl apply -f infrastructure.yaml
   kubectl apply -f catalog.yaml
   kubectl apply -f ordering.yaml
   kubectl apply -f payment.yaml
   kubectl apply -f gateway.yaml
   ```
5. Verify all pods are `Running`:
   ```bash
   kubectl get pods -n eshop-local
   ```
6. Forward the API Gateway port to access the cluster from your host machine:
   ```bash
   kubectl port-forward service/eshop-gateway-service 5000:5000 -n eshop-local
   ```

---

## ☁️ Cloud Deployment (Azure AKS)

The `feature/kubernetes` branch also includes production patterns for migrating to **Azure**:
* **Compute:** Azure Kubernetes Service (**AKS**) & Azure Container Registry (**ACR**)
* **Managed Databases:** Azure Database for PostgreSQL (Flexible Server) and Azure Cosmos DB (MongoDB API)
* **Messaging:** RabbitMQ cluster deployed via Helm / StatefulSets inside AKS

---

## 🧪 API Gateway Routes

Once running, send requests through the **YARP API Gateway** (`http://localhost:5000`):

* **Catalog Service:** `GET / POST / PUT / DELETE` → `http://localhost:5000/api/catalog`
* **Ordering Service:** `GET / POST` → `http://localhost:5000/api/orders`
* **Payment Service:** `POST` → `http://localhost:5000/api/payments/process`
