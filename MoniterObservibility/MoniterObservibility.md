# Observability vs Monitoring
<img width="1024" height="1536" alt="MoniterObservibility" src="https://github.com/user-attachments/assets/39a56543-d2dd-447f-ab90-188ecc12a9b8" />

## Why They Matter

* Bugs can happen **even with good code**.
* Goal: **Detect & fix issues before customers notice them.**
* Better reliability → Better user experience → Business growth.

---

# Monitoring

## Definition

Monitoring keeps track of predefined metrics and **alerts** when something goes wrong.

> **Monitoring = Detect + Alert**

### Example

E-commerce Application

```
Search Product
      ↓
 Add to Cart
      ↓
   Checkout
      ↓
    Payment
```

If the **Search Service** becomes slow because of a poor database query:

✅ Monitoring detects high response time.

✅ Sends an alert before customers complain.

---

## Benefits

* Detect issues early
* Reduce downtime
* Improve application performance
* Better customer experience
* Monitor infrastructure health

---

## Common Monitoring Tools

* Prometheus
* Grafana

---

# What Should We Monitor?

## Four Golden Signals

| Signal         | Meaning                               |
| -------------- | ------------------------------------- |
| **Latency**    | Response time                         |
| **Traffic**    | Number of requests                    |
| **Error Rate** | % of failed requests (404, 500, etc.) |
| **Saturation** | CPU, Memory, Disk utilization         |

---

## 1. Latency

Measures how long a request takes.

```
Client
   ↓
Server
   ↓
Response
```

Lower latency = Better UX

Example:

* Slow product search
* Customers switch to competitors

---

## 2. Traffic

Number of incoming requests.

Example:

Flash Sale

```
100 Users
   ↓↓↓↓↓
10,000 Users
```

Monitoring traffic helps:

* Scaling
* Load handling

---

## 3. Error Rate

Percentage of failed requests.

Examples:

* 404 Not Found
* 500 Internal Server Error

High error rate = System instability

---

## 4. Saturation

Resource utilization:

* CPU
* Memory
* Disk

Example:

```
CPU Usage = 90%
```

High saturation causes:

* Slow processing
* Performance degradation

---

## Monitoring Best Practices

* Start monitoring as early as possible.
* Decide carefully what to monitor.
* Always monitor the **Four Golden Signals**.
* Keep dashboards simple.
* Prioritize alerts.
* Avoid alert fatigue (too many alerts).

---

# Observability (o11y)

> **o11y = Observability**
>
> (11 letters between **O** and **Y**)

## Definition

Observability provides enough data to **find the root cause** of problems.

> **Observability = Understand WHY**

Monitoring tells us **something is wrong**.

Observability tells us **why it happened**.

---

# Three Pillars of Observability

```
          Observability
         /      |       \
      Logs   Metrics   Traces
```

---

## 1. Logs

Chronological record of events.

Answer:

* What happened?
* When did it happen?

Example:

* Find slow SQL query
* Application exceptions

### Log Tools

* Elasticsearch
* Logstash
* Loki

---

## 2. Metrics

Numeric measurements over time.

Examples:

* Response Time
* Error Rate
* CPU Usage
* Memory Usage

Can trigger alerts using thresholds.

### Metrics Tool

* Prometheus

Collects metrics from:

* Nodes
* Kubernetes Services
* Pods

---

## 3. Traces

Track an entire request across multiple services.

Example

```
User
  ↓
Search Service
  ↓
Cart Service
  ↓
Payment Service
```

Helps identify:

* Slow service
* Communication delays
* Bottlenecks

### Tracing Tools

* Jaeger
* Zipkin
* Tempo

---

# Observability Best Practices

* Control log volume (reduce storage cost).
* Remove unnecessary logs.
* Generate enough context for troubleshooting.
* Use Logs + Metrics + Traces together.

---

# Monitoring vs Observability

| Monitoring                   | Observability                    |
| ---------------------------- | -------------------------------- |
| Detects issues               | Finds root cause                 |
| Sends alerts                 | Explains why                     |
| Uses predefined metrics      | Uses Logs, Metrics & Traces      |
| Answers **"What happened?"** | Answers **"Why did it happen?"** |

---

## Workflow

```
Issue Happens
      ↓
 Monitoring
      ↓
 Alert Generated
      ↓
 Observability
      ↓
 Logs + Metrics + Traces
      ↓
 Root Cause Analysis
      ↓
 Permanent Fix
```

---

# Real-world Example

### Monitoring

Alert:

```
Application Response Time ↑
```

↓

Developer knows there is a problem.

---

### Observability

Investigate:

* Logs
* Metrics
* Traces

↓

Find:

```
Payment Service
      ↓
Slow Database Query
      ↓
Root Cause Found
```

↓

Apply permanent fix.

---

# Medical Analogy

### Monitoring

Patient's heart rate suddenly increases.

↓

System sends an alert.

---

### Observability

Doctor reviews:

* Medication history
* Sleep
* Activities
* Medical records

↓

Finds allergic reaction caused by medicine.

↓

Treats the actual cause.

---

# Key Takeaways

### Monitoring

* Detects problems
* Generates alerts
* Uses predefined metrics
* Helps maintain application health

### Observability

* Explains why problems occur
* Uses **Logs + Metrics + Traces**
* Enables faster root cause analysis
* Helps implement permanent fixes

---

# One-Line Summary

> **Monitoring tells you *that* something is wrong; Observability tells you *why* it is wrong and how to fix it.**
