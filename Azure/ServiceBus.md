<img width="1024" height="1536" alt="Service Bus 3" src="https://github.com/user-attachments/assets/912b8eed-0fe4-4ac5-90cc-915c1619def3" />

# Introduction to Azure Service Bus Messaging - Azure Service Bus | Microsoft Learn

Azure Service Bus is a fully managed enterprise message broker with message queues and publish-subscribe topics. Use Service Bus to decouple applications and services from each other. It provides the following benefits:
<img width="1024" height="1536" alt="ServiceBus1" src="https://github.com/user-attachments/assets/395e3780-4f97-4550-959c-23f684ddd10f" />


<img width="1122" height="1402" alt="Service Bus 2" src="https://github.com/user-attachments/assets/019c815a-c4c3-4821-8f21-1a133323aaf4" />



<img width="1024" height="1536" alt="Service Bus 3" src="https://github.com/user-attachments/assets/597d7356-7535-42de-b8d9-d8aef5545e5f" />

<img width="1149" height="1369" alt="Service bus 4" src="https://github.com/user-attachments/assets/eb54d13b-d8a6-45fc-8993-081ebaefcaa9" />

- Load-balances work across competing workers
- Safely routes and transfers data and control across service and application boundaries
- Coordinates transactional work that requires a high degree of reliability

## Overview

Applications and services transfer data between each other by using **messages**. A message is a container that holds data and is decorated with metadata. The data can be any kind of information, including structured data encoded with common formats such as JSON, XML, Apache Avro, or plain text.

Some common messaging scenarios include:

- **Messaging**. Transfer business data, such as sales or purchase orders, journals, or inventory movements.
- **Decouple applications**. Improve reliability and scalability of applications and services. Producer and consumer don't have to be online or readily available at the same time. The [load is leveled](/en-us/azure/architecture/patterns/queue-based-load-leveling) such that traffic spikes don't overtax a service.
- **Load balancing**. Allow for multiple [competing consumers](/en-us/azure/architecture/patterns/competing-consumers) to read from a queue at the same time, each safely obtaining exclusive ownership to specific messages.
- **Topics and subscriptions**. Enable 1:*n* relationships between [publishers and subscribers](/en-us/azure/architecture/patterns/publisher-subscriber), allowing subscribers to select particular messages from a published message stream.
- **Transactions**. Perform several operations, all in the scope of an atomic transaction. For example, the following operations can be done in the scope of a transaction:

    1. Obtain a message from one queue.
    2. Post results of processing to one or more different queues.
    3. Move the input message from the original queue.

    The results become visible to downstream consumers only upon success, including the successful settlement of input message, allowing for once-only processing semantics. This transaction model is a robust foundation for the [compensating transactions](/en-us/azure/architecture/patterns/compensating-transaction) pattern in the greater solution context.
- **Message sessions**. Implement high-scale coordination of workflows and multiplexed transfers that require strict message ordering or message deferral.

If you're familiar with other message brokers like Apache ActiveMQ, Service Bus concepts are similar to what you know. As Service Bus is a platform as a service (PaaS) offering, a key difference is that you don't need to worry about the following actions. Azure takes care of those chores for you.

- Worrying about hardware failures
- Keeping the operating systems or the products patched
- Placing logs and managing disk space
- Handling backups
- Failing over to a reserve machine

## Concepts

This section discusses basic concepts of Service Bus.

### Queues

You send and receive messages through **queues**. Queues store messages until the receiving application is available to receive and process them.

![Diagram that shows a Service Bus queue with a sender and a receiver sending and receiving messages.](media/service-bus-messaging-overview/about-service-bus-queue.png)

Messages in queues are ordered and timestamped on arrival. Once the broker accepts the message, it always holds the message durably in triple-redundant storage, spread across availability zones if the namespace is zone-enabled. Service Bus keeps messages in memory or volatile storage until the client reports them as accepted.

Messages are delivered in **pull** mode, so the system only delivers messages when requested. Unlike the busy-polling model of some other cloud queues, the pull operation can be long-lived and only completes once a message is available.

Note

For a comparison of Service Bus queues with Storage queues, see [Storage queues and Service Bus queues - compared and contrasted](service-bus-azure-and-service-bus-queues-compared-contrasted).

### Topics

You can also use **topics** to send and receive messages. While a queue is often used for point-to-point communication, topics are useful in publish-subscribe scenarios.

![Diagram that shows a Service Bus topic with one sender and multiple receivers.](media/service-bus-messaging-overview/about-service-bus-topic.png)

Topics can have multiple, independent subscriptions. These subscriptions attach to the topic and otherwise work exactly like queues from the receiver side. A subscriber to a topic can receive a copy of each message sent to that topic. Subscriptions are named entities. Subscriptions are durable by default, but you can configure them to expire and then be automatically deleted. Through the Java Message Service (JMS) API, Service Bus Premium also allows you to create volatile subscriptions that exist for the duration of the connection.

You can define rules on a subscription. A subscription rule has a **filter** to define a condition for the message to be copied into the subscription and an optional **action** that can modify message metadata. For more information, see [Topic filters and actions](topic-filters). This feature is useful in the following scenarios:

- You don't want a subscription to receive all messages sent to a topic.
- You want to mark up messages with extra metadata when they pass through a subscription.

Note

For more information about queues and topics, see [Service Bus queues, topics, and subscriptions](service-bus-queues-topics-subscriptions).

### Namespaces

A namespace is a container for all messaging components, such as queues and topics. A namespace can have one or more queues and topics, and it often serves as an application container.

You can compare a namespace to a server in the terminology of other brokers, but the concepts aren't directly equivalent. A Service Bus namespace is your own capacity slice of a large cluster made up of dozens of all-active virtual machines. It optionally spans three [Azure availability zones](/en-us/azure/reliability/availability-zones-overview). You get the availability and robustness benefits of running the message broker at enormous scale. And, you don't need to worry about underlying complexities. Service Bus is serverless messaging.

## Advanced features

Service Bus also has advanced features that enable you to solve more complex messaging problems. The following sections describe these key features:

### Message sessions

To realize a first-in, first-out (**FIFO**) guarantee in processing messages in Service Bus queues or subscriptions, use sessions. You can also use sessions to implement request-response patterns. The **request-response pattern** enables the sender application to send a request and provides a way for the receiver to correctly send a response back to the sender application. For more information, see [Message sessions](message-sessions).

### Autoforwarding

The **autoforwarding** feature enables you to chain a queue or subscription to another queue or topic that is part of the same namespace. When you enable autoforwarding, Service Bus automatically removes messages that are placed in the first queue or subscription (source) and puts them in the second queue or topic (destination). For more information, see [Chaining Service Bus entities with autoforwarding](service-bus-auto-forwarding).

### Dead-lettering

Service Bus queues and topic subscriptions provide a secondary subqueue, called a dead-letter queue (DLQ). The dead letter queue holds messages that can't be delivered to any receiver, or messages that can't be processed. You can then remove messages from the DLQ and inspect them. An application might, with help of an operator, correct issues and resubmit the message, log the fact that there was an error, and take a corrective action. For more information, see [Overview of Service Bus dead-letter queues](service-bus-dead-letter-queues).

### Scheduled delivery

You can submit messages to a queue or topic for delayed processing. For example, to schedule a job to become available for processing by a system at a certain time. For more information, see [Scheduled messages](message-sequencing#scheduled-messages).

### Message deferral

When a queue or subscription client receives a message that it's willing to process, but processing isn't currently possible because of special circumstances within the application, the entity can defer retrieval of the message to a later point. The message remains in the queue or subscription, but it's set aside. For more information, see [Message deferral](message-deferral).

### Transactions

A transaction groups two or more operations together into an execution scope. Service Bus supports grouping operations against a single messaging entity (queue, topic, subscription) within the scope of a transaction. For more information, see [Overview of Service Bus transaction processing](service-bus-transactions).

### Filters and actions

Subscribers can define which messages they want to receive from a topic. These messages are specified in the form of one or more named subscription rules. Each rule consists of a **filter condition** that selects particular messages, and **optionally** contains an **action** that annotates the selected message. For each matching rule condition, the subscription produces a copy of the message, which can be differently annotated for each matching rule. For more information, see [Topic filters and actions](topic-filters).

### Auto-delete on idle

By using [Auto-delete on idle](/en-us/dotnet/api/azure.messaging.servicebus.administration.queueproperties.autodeleteonidle), you can specify an idle interval after which the queue is automatically deleted. The interval resets when there's traffic on the queue. The minimum duration is five minutes.

### Duplicate detection

If an error occurs that causes the client to doubt the outcome of a send operation, duplicate detection removes doubt in these situations. The sender can resend the same message, and the queue or topic discards any duplicate copies. For more information, see [Duplicate detection](duplicate-detection).

## Batch deletion of messages

Azure Service Bus supports deletion of messages in batches. This feature is useful when messages within queues or subscriptions become expired or no longer relevant, necessitating a cleanup. For more information, see [Batch delete](batch-delete).

### Security

Service Bus supports security protocols such as [Shared Access Signatures (SAS)](service-bus-sas), [Role Based Access Control (RBAC)](service-bus-role-based-access-control), and [Managed identities for Azure resources](service-bus-managed-service-identity).

Service Bus supports standard [Advanced Message Queuing Protocol (AMQP) 1.0](service-bus-amqp-overview) and [HTTP/REST](/en-us/rest/api/servicebus/) protocols.

### Geo-Replication

When Azure regions or datacenters experience downtime, [Geo-Replication](service-bus-geo-replication) enables data processing to continue operating in a different region.

Note

For more information about these features, see [Advanced features of Azure Service Bus](advanced-features-overview).

## Compliance with standards and protocols

The primary wire protocol for Service Bus is [Advanced Messaging Queueing Protocol (AMQP) 1.0](service-bus-amqp-overview), an open ISO/IEC standard. It allows customers to write applications that work against Service Bus and on-premises brokers such as ActiveMQ or RabbitMQ. The [AMQP protocol guide](service-bus-amqp-protocol-guide) provides detailed information in case you want to build such an abstraction.

[Service Bus Premium](service-bus-premium-messaging) is fully compliant with the Java/Jakarta EE [Java Message Service (JMS) 2.0](how-to-use-java-message-service-20) API. And, Service Bus Standard supports the JMS 1.1 subset focused on queues. JMS is a common abstraction for message brokers and integrates with many applications and frameworks, including the popular Spring framework. To switch from other brokers to Azure Service Bus, you just need to recreate the topology of queues and topics, and change the client provider dependencies and configuration. For an example, see the [ActiveMQ migration guide](migrate-jms-activemq-to-servicebus).

## Client libraries

Fully supported Service Bus client libraries are available via the Azure SDK.

- [Azure Service Bus for .NET](/en-us/dotnet/api/overview/azure/service-bus?preserve-view=true)
    - Third-party frameworks providing higher-level abstractions built on top of the SDK include [NServiceBus](build-message-driven-apps-nservicebus) and [MassTransit](https://masstransit.io/documentation/transports/azure-service-bus).
- [Azure Service Bus libraries for Java](/en-us/java/api/overview/azure/servicebus?preserve-view=true)
- [Azure Service Bus provider for Java JMS 2.0](how-to-use-java-message-service-20)
- [Azure Service Bus modules for JavaScript and TypeScript](/en-us/javascript/api/overview/azure/service-bus?preserve-view=true)
- [Azure Service Bus libraries for Python](/en-us/python/api/overview/azure/servicebus?preserve-view=true)

[Azure Service Bus' primary protocol is AMQP 1.0](service-bus-amqp-overview) and it can be used from any AMQP 1.0 compliant protocol client. Several open-source AMQP clients have samples that explicitly demonstrate Service Bus interoperability. Review the [AMQP 1.0 protocol guide](service-bus-amqp-protocol-guide) to understand how to use Service Bus features with AMQP 1.0 clients directly.


# Storage queues and Service Bus queues - compared and contrasted

---
layout: Conceptual
title: Compare Azure Storage queues and Service Bus queues - Azure Service Bus | Microsoft Learn
canonicalUrl: https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-azure-and-service-bus-queues-compared-contrasted
breadcrumb_path: /azure/bread/toc.json
feedback_help_link_url: https://learn.microsoft.com/answers/tags/73/azure-service-bus/
feedback_help_link_type: get-help-at-qna
feedback_product_url: https://feedback.azure.com/d365community/forum/7c0a897d-2125-ec11-b6e6-000d3a4f0f84
feedback_system: Standard
permissioned-type: public
recommendations: true
recommendation_types:
- Training
- Certification
uhfHeaderId: azure
ms.suite: office
adobe-target: true
author: spelluru
learn_banner_products:
- azure
ms.author: spelluru
ms.service: azure-service-bus
description: Compare Azure Storage queues and Service Bus queues to determine the best fit for your application. Learn about their features, use cases, and differences.
ms.topic: article
ms.date: 2026-02-05T00:00:00.0000000Z
locale: en-us
document_id: afed582b-fb3f-30b3-b119-6c4a9218bf34
document_version_independent_id: d4cf3473-21c1-2409-e7ac-9ad93fbc5895
updated_at: 2026-02-24T23:11:00.0000000Z
original_content_git_url: https://github.com/MicrosoftDocs/azure-docs-pr/blob/live/articles/service-bus-messaging/service-bus-azure-and-service-bus-queues-compared-contrasted.md
gitcommit: https://github.com/MicrosoftDocs/azure-docs-pr/blob/4fd886e2f08810822dd60a0be747b2d1524acd7e/articles/service-bus-messaging/service-bus-azure-and-service-bus-queues-compared-contrasted.md
git_commit_id: 4fd886e2f08810822dd60a0be747b2d1524acd7e
site_name: Docs
depot_name: Azure.azure-documents
page_type: conceptual
toc_rel: toc.json
pdf_url_template: https://learn.microsoft.com/pdfstore/en-us/Azure.azure-documents/{branchName}{pdfName}
word_count: 3123
asset_id: service-bus-messaging/service-bus-azure-and-service-bus-queues-compared-contrasted
moniker_range_name: 
monikers: []
item_type: Content
source_path: articles/service-bus-messaging/service-bus-azure-and-service-bus-queues-compared-contrasted.md
cmProducts:
- https://authoring-docs-microsoft.poolparty.biz/devrel/de8ce683-cbe1-461b-bae7-77db0888ec6d
- https://authoring-docs-microsoft.poolparty.biz/devrel/68ec7f3a-2bc6-459f-b959-19beb729907d
- https://authoring-docs-microsoft.poolparty.biz/devrel/2d774b87-7dcb-40bf-a0b9-5a7a9efff0d1
spProducts:
- https://authoring-docs-microsoft.poolparty.biz/devrel/a06cf482-4ca9-4582-a142-bcf842258d42
- https://authoring-docs-microsoft.poolparty.biz/devrel/90370425-aca4-4a39-9533-d52e5e002a5d
- https://authoring-docs-microsoft.poolparty.biz/devrel/89dc5f37-0e4e-4b05-ad87-5fcd2b941a8a
platformId: a0192f8c-ebd7-4056-3b7b-9bfe9ca6ffa9
---

# Compare Azure Storage queues and Service Bus queues - Azure Service Bus | Microsoft Learn

This article analyzes the differences and similarities between the two types of queues offered by Microsoft Azure: Storage queues and Service Bus queues. By using this information, you can make a more informed decision about which solution best meets your needs.

## Introduction

Azure supports two types of queue mechanisms: **Storage queues** and **Service Bus queues**.

**Storage queues** are part of the [Azure Storage](https://azure.microsoft.com/services/storage/) infrastructure. They allow you to store large numbers of messages. You access messages from anywhere in the world via authenticated calls using HTTP or HTTPS. A queue message can be up to 64 KB in size. A queue might contain millions of messages, up to the total capacity limit of a storage account. Queues are commonly used to create a backlog of work to process asynchronously. For more information, see [What are Azure Storage queues](../storage/queues/storage-queues-introduction).

**Service Bus queues** are part of a broader [Azure messaging](https://azure.microsoft.com/services/service-bus/) infrastructure that supports queuing, publish/subscribe, and more advanced integration patterns. They're designed to integrate applications or application components that might span multiple communication protocols, data contracts, trust domains, or network environments. For more information about Service Bus queues, topics, and subscriptions, see the [Service Bus queues, topics, and subscriptions](service-bus-queues-topics-subscriptions).

## Technology selection considerations

Storage queues and Service Bus queues have a slightly different feature set. You can choose either one or both, depending on the needs of your particular solution.

When determining which queuing technology fits the purpose of a given solution, solution architects and developers should consider these recommendations.

### Consider using Storage queues

As a solution architect or developer, **consider using Storage queues** when:

- Your application must store over 80 gigabytes of messages in a queue.
- Your application wants to track progress for processing a message in the queue. This feature is useful if the worker processing a message crashes. Another worker can then use that information to continue from where the prior worker left off.
- You require server side logs of all of the transactions executed against your queues.

### Consider using Service Bus queues

As a solution architect or developer, **consider using Service Bus queues** when:

- Your solution needs to receive messages without having to poll the queue. By using Service Bus, you can achieve this goal by using a long-polling receive operation with the TCP-based protocols that Service Bus supports.
- Your solution requires the queue to provide a guaranteed first-in-first-out (FIFO) ordered delivery.
- Your solution needs to support automatic duplicate detection.
- You want your application to process messages as parallel long-running streams (messages are associated with a stream using the **session ID** property on the message). In this model, each node in the consuming application competes for streams, as opposed to messages. When a stream is given to a consuming node, the node can examine the state of the application stream state using transactions.
- Your solution requires transactional behavior and atomicity when sending or receiving multiple messages from a queue.
- Your application handles messages that can exceed 64 KB but won't likely approach the 256 KB or 1 MB limit, depending on the chosen [service tier](service-bus-premium-messaging) (although Service Bus queues can [handle messages up to 100 MB](service-bus-premium-messaging#large-messages-support)).
- You need to provide a role-based access model to the queues, and different rights and permissions for senders and receivers. For more information, see the following articles:
    - [Authenticate with managed identities](service-bus-managed-service-identity)
    - [Authenticate from an application](authenticate-application)
- Your queue size doesn't grow larger than 80 GB.
- You want to use the AMQP 1.0 standards-based messaging protocol. For more information about AMQP, see [Service Bus AMQP Overview](service-bus-amqp-overview).
- You envision an eventual migration from queue-based point-to-point communication to a publish-subscribe messaging pattern. This pattern enables integration of additional receivers (subscribers). Each receiver receives independent copies of either some or all messages sent to the queue.
- Your messaging solution needs to support the "At-Most-Once" and the "At-Least-Once" delivery guarantees without the need for you to build the additional infrastructure components.
- Your solution needs to publish and consume batches of messages.

## Compare Storage queues and Service Bus queues

The tables in the following sections provide a logical grouping of queue features. They let you compare, at a glance, the capabilities available in both Azure Storage queues and Service Bus queues.

## Foundational capabilities

This section compares some of the fundamental queuing capabilities provided by Storage queues and Service Bus queues.

| Comparison Criteria | Storage queues | Service Bus queues |
| --- | --- | --- |
| Ordering guarantee | No For more information, see the first note in the Additional Information section. | Yes - First-In-First-Out (FIFO)(by using [message sessions](message-sessions)) |
| Delivery guarantee | At-Least-Once | At-Least-Once (using PeekLock receive mode. It's the default) At-Most-Once (using ReceiveAndDelete receive mode)  Learn more about various [Receive modes](service-bus-queues-topics-subscriptions#receive-modes) |
| Atomic operation support | No | Yes |
| Receive behavior | Nonblocking(completes immediately if no new message is found) | Blocking with or without a time-out(offers long polling, or the ["Comet technique"](https://go.microsoft.com/fwlink/?LinkId=613759))Nonblocking(using .NET managed API only) |
| Push-style API | No | YesOur .NET, Java, JavaScript, and Go SDKs provide push-style API. |
| Receive mode | Peek & Lease | Peek & LockReceive & Delete |
| Exclusive access mode | Lease-based | Lock-based |
| Lease/Lock duration | 30 seconds (default)7 days (maximum) (You can renew or release a message lease using the [UpdateMessage](/en-us/dotnet/api/microsoft.azure.storage.queue.cloudqueue.updatemessage) API.) | 30 seconds (default)You can renew the message lock for the same lock duration each time manually or use the automatic lock renewal feature where the client manages lock renewal for you. |
| Lease/Lock precision | Message levelEach message can have a different time-out value, which you can then update as needed while processing the message, by using the [UpdateMessage](/en-us/dotnet/api/microsoft.azure.storage.queue.cloudqueue.updatemessage) API. | Queue level(each queue has a lock precision applied to all of its messages, but the lock can be renewed as described in the previous row) |
| Batched receive | Yes(explicitly specifying message count when retrieving messages, up to a maximum of 32 messages) | Yes(implicitly enabling a prefetch property or explicitly by using transactions) |
| Batched send | No | Yes(by using transactions or client-side batching) |

### Additional information

- Messages in Storage queues are typically first-in-first-out, but sometimes they can be out of order. For example, when the visibility timeout duration of a message expires because a client application crashed while processing a message. When the visibility timeout expires, the message becomes visible again on the queue for another worker to dequeue it. At that point, the newly visible message might be placed in the queue to be dequeued again.
- The guaranteed FIFO pattern in Service Bus queues requires the use of messaging sessions. If the application crashes while it's processing a message received in the **Peek & Lock** mode, the next time a queue receiver accepts a messaging session, it starts with the failed message after the session's lock duration expires.
- Storage queues are designed to support standard queuing scenarios, such as the following ones:
    - Decoupling application components to increase scalability and tolerance for failures
    - Load leveling
    - Building process workflows.
- You can avoid inconsistencies regarding message handling in the context of Service Bus sessions by using session state to store the application's state relative to the progress of handling the session's message sequence, and by using transactions around settling received messages and updating the session state. This kind of consistency feature is sometimes labeled *exactly once processing* in other vendor's products. Any transaction failures cause messages to be redelivered and that's why the term isn't exactly adequate.
- Storage queues provide a uniform and consistent programming model across queues, tables, and BLOBs – both for developers and for operations teams.
- Service Bus queues provide support for local transactions in the context of a single queue.
- The **Receive and Delete** mode supported by Service Bus provides the ability to reduce the messaging operation count (and associated cost) in exchange for lowered delivery assurance.
- Storage queues provide leases with the ability to extend the leases for messages. This feature allows the worker processes to maintain short leases on messages. If a worker crashes, another worker can quickly process the message. Also, a worker can extend the lease on a message if it needs to process it longer than the current lease time.
- Storage queues offer a visibility timeout that you can set upon the enqueuing or dequeuing of a message. Also, you can update a message with different lease values at run-time, and update different values across messages in the same queue. Service Bus lock timeouts are defined in the queue metadata. However, you can renew the message lock for the pre-defined lock duration manually or use the automatic lock renewal feature where the client manages lock renewal for you.
- The maximum timeout for a blocking receive operation in Service Bus queues is 24 days. However, REST-based timeouts have a maximum value of 55 seconds.
- Client-side batching provided by Service Bus enables a queue client to batch multiple messages into a single send operation. Batching is only available for asynchronous send operations.
- Features such as the 200-TB ceiling of Storage queues (more when you virtualize accounts) and unlimited queues make it an ideal platform for SaaS providers.
- Storage queues provide a flexible and performant delegated access control mechanism.

## Advanced capabilities

This section compares advanced capabilities provided by Storage queues and Service Bus queues.

| Comparison Criteria | Storage queues | Service Bus queues |
| --- | --- | --- |
| Scheduled delivery | Yes | Yes |
| Automatic dead lettering | No | Yes |
| Increasing queue time-to-live value | Yes(via in-place update of visibility time-out) | Yes(provided via a dedicated API function) |
| Poison message support | Yes | Yes |
| In-place update | Yes | Yes |
| Server-side transaction log | Yes | No |
| Storage metrics | YesMinute Metrics provides real-time metrics for availability, TPS, API call counts, error counts, and more. They're all in real time, aggregated per minute, and reported within a few minutes from what just happened in production. For more information, see [About Storage Analytics Metrics](/en-us/rest/api/storageservices/fileservices/About-Storage-Analytics-Metrics). | YesFor information about metrics supported by Azure Service Bus, see [Message metrics](monitor-service-bus-reference#message-metrics). |
| State management | No | Yes (Active, Disabled, SendDisabled, ReceiveDisabled. For details on these states, see [Queue status](entity-suspend#queue-status)) |
| Message autoforwarding | No | Yes |
| Purge queue function | Yes | [Yes](/en-us/azure/service-bus-messaging/batch-delete) |
| Message groups | No | Yes(by using messaging sessions) |
| Application state per message group | No | Yes |
| Duplicate detection | No | Yes(configurable on the sender side) |
| Browsing message groups | No | Yes |
| Fetching message sessions by ID | No | Yes |

### Additional information

- Both queuing technologies enable a message to be scheduled for delivery at a later time.
- Queue autoforwarding enables thousands of queues to autoforward their messages to a single queue, from which the receiving application consumes the message. You can use this mechanism to achieve security, control flow, and isolate storage between each message publisher.
- Storage queues provide support for updating message content. You can use this functionality for persisting state information and incremental progress updates into the message so that it can be processed from the last known checkpoint, instead of starting from scratch. By using Service Bus queues, you can enable the same scenario by using message sessions. For more information, see [Message session state](message-sessions#message-session-state).
- Service Bus queues support [dead lettering](service-bus-dead-letter-queues). It can be useful for isolating messages that meet the following criteria:
    - Messages can't be processed successfully by the receiving application.
    - Messages can't reach their destination because of an expired time-to-live (TTL) property. The TTL value specifies how long a message remains in the queue. With Service Bus, the message moves to a special queue called $DeadLetterQueue when the TTL period expires.
- To find "poison" messages in Storage queues, when dequeuing a message the application examines the [DequeueCount](/en-us/dotnet/api/microsoft.azure.storage.queue.cloudqueuemessage.dequeuecount) property of the message. If **DequeueCount** is greater than a given threshold, the application moves the message to an application-defined "dead letter" queue.
- Storage queues enable you to obtain a detailed log of all of the transactions executed against the queue, and aggregated metrics. Both of these options are useful for debugging and understanding how your application uses Storage queues. They're also useful for performance-tuning your application and reducing the costs of using queues.
- [Message sessions](message-sessions) supported by Service Bus enable messages that belong to a logical group to be associated with a receiver. It creates a session-like affinity between messages and their respective receivers. You can enable this advanced functionality in Service Bus by setting the session ID property on a message. Receivers can then listen on a specific session ID and receive messages that share the specified session identifier.
- The duplication detection feature of Service Bus queues automatically removes duplicate messages sent to a queue or topic, based on the value of the message ID property.

## Capacity and quotas

This section compares Storage queues and Service Bus queues from the perspective of [capacity and quotas](service-bus-quotas) that might apply.

| Comparison Criteria | Storage queues | Service Bus queues |
| --- | --- | --- |
| Maximum queue size | 5 PiB(limited to a [single storage account capacity](../storage/common/storage-introduction#queue-storage)) | 1 GB to 80 GB(Premium or Standard tier with partitioning) |
| Maximum message size | 64 KB(48 KB when using Base 64 encoding)Azure supports large messages by combining queues and blobs – at which point you can enqueue up to 200 GB for a single item. | 256 KB, 1 MB, or 100 MB(including both header and body, maximum header size: 64 KB).Depends on the [service tier](service-bus-premium-messaging). |
| Maximum message TTL | Infinite (api-version 2017-07-27 or later) | TimeSpan.MaxValue |
| Maximum number of queues | Unlimited | 10,000 (Standard tier)1000 / Messaging Unit (Premium tier)(per service namespace) |
| Maximum number of concurrent clients | Unlimited | 5,000 |

### Additional information

- Service Bus enforces queue size limits. The maximum queue size is specified when creating a queue. It can be between 1 GB and 80 GB. If the queue's size reaches this limit, Service Bus rejects additional incoming messages and the caller receives an exception. For more information about quotas in Service Bus, see [Service Bus Quotas](service-bus-quotas).
- In the Standard messaging tier, you can create Service Bus queues and topics in 1 (default), 2, 3, 4, or 5-GB sizes. When you enable partitioning in the Standard tier, Service Bus creates 16 copies (16 partitions) of the entity, each of the same size specified. As such, if you create a queue that's 5 GB in size, with 16 partitions the maximum queue size becomes (5 \* 16) = 80 GB. You can see the maximum size of your partitioned queue or topic in the [Azure portal](https://portal.azure.com).
- With Storage queues, if the content of the message isn't XML-safe, then it must be **Base64** encoded. If you **Base64**-encode the message, the user payload can be up to 48 KB, instead of 64 KB.
- With Service Bus queues, each message stored in a queue is composed of two parts: a header and a body. The total size of the message can't exceed the maximum message size supported by the service tier.
- When clients communicate with Service Bus queues over the TCP protocol, the maximum number of concurrent connections to a single Service Bus queue is limited to 100. This number is shared between senders and receivers. If this quota is reached, requests for additional connections will be rejected and an exception will be received by the calling code. This limit isn't imposed on clients connecting to the queues using REST-based API.
- To scale beyond 10,000 queues with Service Bus Standard tier or 1000 queues/Messaging Unit with Service Bus Premium tier, you can also create additional namespaces using the [Azure portal](https://portal.azure.com).

## Management and operations

This section compares the management features provided by Storage queues and Service Bus queues.

| Comparison Criteria | Storage queues | Service Bus queues |
| --- | --- | --- |
| Management protocol | REST over HTTP/HTTPS | REST over HTTPS |
| Runtime protocol | REST over HTTP/HTTPS | REST over HTTPSAMQP 1.0 Standard (TCP with TLS) |
| .NET API | Yes(.NET Storage Client API) | Yes(.NET Service Bus API) |
| Native C++ | Yes | Yes |
| Java API | Yes | Yes |
| PHP API | Yes | Yes |
| Node.js API | Yes | Yes |
| Arbitrary metadata support | Yes | No |
| Queue naming rules | Up to 63 characters long(Letters in a queue name must be lowercase.) | Up to 260 characters long (Queue paths and names are case-insensitive.) |
| Get queue length function | Yes(Approximate value if messages expire beyond the TTL without being deleted.) | Yes(Exact, point-in-time value.) |
| Peek function | Yes | Yes |

### Additional information

- Storage queues support arbitrary attributes that you can apply to the queue description as name/value pairs.
- Both queue technologies offer the ability to peek a message without locking it, which can be useful when implementing a queue explorer or browser tool.
- The Service Bus .NET brokered messaging APIs use full-duplex TCP connections for better performance compared to REST over HTTP, and they support the AMQP 1.0 standard protocol.
- Storage queue names can be 3-63 characters long and can contain lowercase letters, numbers, and hyphens. For more information, see [Naming Queues and Metadata](/en-us/rest/api/storageservices/fileservices/Naming-Queues-and-Metadata).
- Service Bus queue names can be up to 260 characters long and have less restrictive naming rules. Service Bus queue names can contain letters, numbers, periods, hyphens, and underscores.

## Authentication and authorization

This section discusses the authentication and authorization features supported by Storage queues and Service Bus queues.

| Comparison Criteria | Storage queues | Service Bus queues |
| --- | --- | --- |
| Authentication | [Symmetric key](../storage/common/storage-account-keys-manage) and [Role-based access control (RBAC)](../storage/queues/assign-azure-role-data-access) | [Symmetric key](service-bus-authentication-and-authorization#shared-access-signature) and [Role-based access control (RBAC)](service-bus-authentication-and-authorization#microsoft-entra-id) |
| Identity provider federation | Yes | Yes |

### Additional information

- Every request to either of the queuing technologies must be authenticated. Public queues with anonymous access aren't supported.
- By using shared access signature (SAS) authentication, you can create a shared access authorization rule on a queue that can give users a write-only, read-only, or full access. For more information, see [Azure Storage - SAS authentication](../storage/common/storage-sas-overview) and [Azure Service Bus - SAS authentication](service-bus-sas).
- Both queues support authorizing access by using Microsoft Entra ID. Authorizing users or applications by using an OAuth 2.0 token returned by Microsoft Entra ID provides superior security and ease of use over shared access signatures (SAS). When you use Microsoft Entra ID, there's no need to store the tokens in your code and risk potential security vulnerabilities. For more information, see [Azure Storage - Microsoft Entra authentication](../storage/queues/assign-azure-role-data-access) and [Azure Service Bus - Microsoft Entra authentication](service-bus-authentication-and-authorization#microsoft-entra-id).

## Conclusion

By understanding the two technologies, you can make a more informed decision about which queue technology to use and when. The decision on when to use Storage queues or Service Bus queues depends on many factors. These factors depend heavily on the individual needs of your application and its architecture.

You might prefer to choose Storage queues for reasons such as the following ones:

- Your application already uses the core capabilities of Microsoft Azure
- You require basic communication and messaging between services
- You need queues that can be larger than 80 GB in size

Service Bus queues provide many advanced features such as the following ones. So, they might be a preferred choice if you're building a hybrid application or if your application otherwise requires these features.



------------------------------------



# Autoforwarding Azure Service Bus messaging entities - Azure Service Bus | Microsoft Learn

The Service Bus *autoforwarding* feature enables you to chain a queue or subscription to another queue or topic that is part of the same namespace. When autoforwarding is enabled, Service Bus automatically removes messages that are placed in the first queue or subscription (source) and puts them in the second queue or topic (destination). It's still possible to send a message to the destination entity directly.

Note

The basic tier of Service Bus doesn't support the autoforwarding feature. For differences between tiers, see [Service Bus pricing](https://azure.microsoft.com/pricing/details/service-bus/).

The destination entity must exist at the time the source entity is created. If the destination entity doesn't exist, Service Bus returns an exception when asked to create the source entity.

## Scenarios

### Scale out an individual topic

You can use autoforwarding to scale out an individual topic. Service Bus limits the [number of subscriptions on a given topic](service-bus-quotas) to 2,000. You can accommodate more subscriptions by creating second-level topics. Even if you aren't bound by the Service Bus limitation on the number of subscriptions, adding a second level of topics can improve the overall throughput of your topic.

![Diagram of an autoforwarding scenario showing a message processed through an Orders Topic that can branch to any of three second-level Orders Topics.](media/service-bus-auto-forwarding/ic628631.gif)

### Decouple message senders from receivers

You can also use autoforwarding to decouple message senders from receivers. For example, consider an Enterprise Resource Planning (ERP) system that consists of three modules: order processing, inventory management, and customer relations management. Each of these modules generates messages that are enqueued into a corresponding topic. John Doe and Jane are sales representatives who are interested in all messages that relate to their customers. To receive those messages, John Doe and Jane Doe each create a personal queue and a subscription on each of the ERP topics that automatically forward all messages to their queue.

![Diagram of an autoforwarding scenario showing three processing modules sending messages through three corresponding topics to two separate queues.](media/service-bus-auto-forwarding/ic628632.gif)

If Alice goes on vacation, her personal queue, rather than the ERP topic, fills up. In this scenario, because a sales representative hasn't received any messages, none of the ERP topics ever reach quota.

Note

When autoforwarding is setup, the value for `AutoDeleteOnIdle` on the source entity is automatically set to the maximum value of the data type.

- On the source side, autoforwarding acts as a receive operation, so the source that has autoforwarding enabled is never really "idle" and hence it won't be automatically deleted.
- Autoforwarding doesn't make any changes to the destination entity. If `AutoDeleteOnIdle` is enabled on destination entity, the entity is automatically deleted if it's inactive for the specified idle interval. We recommend that you don't enable `AutoDeleteOnIdle` on the destination entity because if the destination entity is deleted, the source entity will continually see exceptions when trying to forward messages that destination.

## Autoforwarding considerations

- Service Bus doesn't allow creating a message receiver on a source entity with autoforwarding enabled.
- If the destination entity accumulates too many messages and exceeds the quota, or the destination entity is disabled, the source entity adds the messages to its [dead-letter queue](service-bus-dead-letter-queues) until there's space in the destination (or the entity is re-enabled). Those messages continue to live in the dead-letter queue, so you must explicitly receive and process them from the dead-letter queue.
- When chaining together individual topics to obtain a composite topic with many subscriptions, it's recommended that you have a moderate number of subscriptions on the first-level topic and many subscriptions on the second-level topics. For example, a first-level topic with 20 subscriptions, each of them chained to a second-level topic with 200 subscriptions, allows for higher throughput than a first-level topic with 200 subscriptions, each chained to a second-level topic with 20 subscriptions.
- Service Bus bills one operation for each forwarded message. For example, sending a message to a topic with 20 subscriptions, each of them configured to autoforward messages to another queue or topic, is billed as 21 operations if all first-level subscriptions receive a copy of the message.
- To create a subscription that is chained to another queue or topic, the creator of the subscription must have **Manage** permissions on both the source and the destination entity. Sending messages to the source topic only requires **Send** permissions on the source topic.
- Don't create a chain that exceeds four hops. Messages that exceed four hops are dead-lettered. The hop count of a message is incremented when a message is autoforwarded from one queue or topic to another queue or topic. The hop count of a message can also be incremented in the [send via](service-bus-transactions#transfers-and-send-via) scenario in which a message is sent via a transfer queue.
- Autoforwarding isn't supported for session-enabled queues or subscriptions.
- Source queue tries to forward messages to the destination entity in the same order it received, but the destination could be a topic that doesn't support ordering. If either the source or destination entity is a partitioned entity, order isn't guaranteed.

## Autoforwarding and metrics

When a message is successfully auto-forwarded, it counts toward the **Incoming Messages** metric on the destination entity. The source entity's **Outgoing Messages** metric doesn't include auto-forwarded messages.

When an auto-forward attempt fails because the destination has sessions enabled or hits a transient error, Service Bus retries the send. Each retry that reaches the destination is counted in the destination's **Incoming Messages** metric, so one source message that retries can produce more than one entry in the destination's incoming count.

When the destination entity is deleted or disabled, the source dead-letters the message and no incoming count is recorded on the destination.

For the full list of Service Bus metrics, see [Monitoring data reference](monitor-service-bus-reference).



-----------------------
-
----------------

---
# Azure Service Bus Topic Filters Overview - Azure Service Bus | Microsoft Learn

Subscribers can define which messages they want to receive from a topic. Specify these messages in the form of one or more named subscription rules. Each rule consists of a **filter condition** that selects particular messages, and **optionally** contains an **action** that annotates the selected message.

All rules **without actions** are combined using an `OR` condition and result in a **single message** on the subscription even if you have multiple matching rules.

Each rule **with an action** produces a copy of the message. This message has a property called `RuleName` where the value is the name of the matching rule. The action can add or update properties, or delete properties from the original message to produce a message on the subscription.

Consider the following scenario where a subscription has five rules: two rules with actions and the other three without actions. In this example, if you send one message that matches all five rules, you get three messages on the subscription. That's two messages for two rules with actions and one message for three rules without actions.

Each newly created topic subscription has an initial default subscription rule. If you don't explicitly specify a filter condition for the rule, the applied filter is the **true** filter that enables all messages to be selected into the subscription. The default rule has no associated annotation action.

Note

This article applies to non-Java Message Service (JMS) scenarios. For JMS scenarios, use [message selectors](java-message-service-20-entities#message-selectors).

## Filters

Service Bus supports three types of filters:

- SQL filters
- Boolean filters
- Correlation filters

The following sections provide details about these filters.

### SQL filters

A **SqlFilter** holds a SQL-like conditional expression that the broker evaluates against the arriving messages' user-defined properties and system properties. All system properties must be prefixed with `sys.` in the conditional expression. The [SQL-language subset for filter conditions](service-bus-messaging-sql-filter) tests for the existence of properties (`EXISTS`), null-values (`IS NULL`), logical `NOT`/`AND`/`OR`, relational operators, simple numeric arithmetic, and simple text pattern matching with `LIKE`.

Here's a .NET example for defining a SQL filter:

# [Passwordless](#tab/passwordless)
```csharp
adminClient = new ServiceBusAdministrationClient(fullyQualifiedNamespace, new DefaultAzureCredential());    

// Create a SQL filter with color set to blue and quantity to 10
await adminClient.CreateSubscriptionAsync(	new CreateSubscriptionOptions(topicName, "ColorBlueSize10Orders"), 	new CreateRuleOptions("BlueSize10Orders", new SqlRuleFilter("color='blue' AND quantity=10")));

// Create a SQL filter with color set to red
// Action is defined to set the quantity to half if the color is red
await adminClient.CreateRuleAsync(topicName, "ColorRed", new CreateRuleOptions 
{ Name = "RedOrdersWithAction",Filter = new SqlRuleFilter("user.color='red'"),Action = new SqlRuleAction("SET quantity = quantity / 2;")
}
```

# [Connection String](#tab/connection-string)
```csharp
adminClient = new ServiceBusAdministrationClient(connectionString);    

// Create a SQL filter with color set to blue and quantity to 10
await adminClient.CreateSubscriptionAsync(	new CreateSubscriptionOptions(topicName, "ColorBlueSize10Orders"), 	new CreateRuleOptions("BlueSize10Orders", new SqlRuleFilter("color='blue' AND quantity=10")));

// Create a SQL filter with color set to red
// Action is defined to set the quantity to half if the color is red
await adminClient.CreateRuleAsync(topicName, "ColorRed", new CreateRuleOptions 
{ Name = "RedOrdersWithAction",Filter = new SqlRuleFilter("user.color='red'"),Action = new SqlRuleAction("SET quantity = quantity / 2;")
}
```

---

### Boolean filters

The **TrueFilter** and **FalseFilter** work as boolean filters. The **TrueFilter** selects all arriving messages for the subscription, and the **FalseFilter** selects none of the arriving messages. These two filters derive from the SQL filter.

Here's a .NET example for defining a boolean filter:

```csharp
// Create a True Rule filter with an expression that always evaluates to true
// It's equivalent to using SQL rule filter with 1=1 as the expression
await adminClient.CreateSubscriptionAsync(	new CreateSubscriptionOptions(topicName, subscriptionAllOrders), 	new CreateRuleOptions("AllOrders", new TrueRuleFilter()));	
```

### Correlation filters

A **CorrelationFilter** holds a set of conditions that it matches against one or more of an arriving message's user and system properties. A common use is to match against the **CorrelationId** property, but the application can also choose to match against the following properties:

- `ContentType`
- `Label`
- `MessageId`
- `ReplyTo`
- `ReplyToSessionId`
- `SessionId`
- `To`
- any user-defined properties.

A match exists when an arriving message's value for a property is equal to the value specified in the correlation filter. For string expressions, the comparison is case-sensitive. If you specify multiple match properties, the filter combines them as a logical AND condition, meaning for the filter to match, all conditions must match.

Here's a .NET example for defining a correlation filter:

```csharp
// Create a correlation filter with color set to Red and priority set to High
await adminClient.CreateSubscriptionAsync(	new CreateSubscriptionOptions(topicName, "HighPriorityRedOrders"), 	new CreateRuleOptions("HighPriorityRedOrdersRule", new CorrelationRuleFilter() {Subject = "red", CorrelationId = "high"} ));	
```

Use the [`CorrelationRuleFilter` constructor that takes a `String` argument](/en-us/dotnet/api/azure.messaging.servicebus.administration.correlationrulefilter.-ctor#azure-messaging-servicebus-administration-correlationrulefilter-ctor%28system-string%29) to create a correlation filter with a correlation ID.

When you use the [`CorrelationRuleFilter` default constructor](/en-us/dotnet/api/azure.messaging.servicebus.administration.correlationrulefilter.-ctor#azure-messaging-servicebus-administration-correlationrulefilter-ctor), you can assign system properties (`ContentType`, `Label`, `MessageId`, `ReplyTo`, `ReplyToSessionId`, `SessionId`, `To`), and user-defined properties for filtering. To specify user-defined properties for correlation filter, use the property `Properties` of type `IDictionary <string, object>`. Keys for this dictionary are the user-defined properties to look up on messages. Values associated with keys are the values to correlate on. Here’s an example.

```csharp
var filter = new CorrelationFilter();
filter.Label = "abc";
filter.ReplyTo = "xdeu@hotmail.com";
filter.Properties["prop1"] = "abc";
filter.Properties["prop2"] = "xyz";
```

Note

- All filters evaluate message properties. Filters can't evaluate the message body.
- Complex filter rules require processing capacity. In particular, the use of SQL filter rules cause lower overall message throughput at the subscription, topic, and namespace level. Whenever possible, applications should choose correlation filters over SQL-like filters because they're much more efficient in processing and have less impact on throughput.

## Actions

By using SQL filter conditions, you can define an action that annotates the message by adding, removing, or replacing properties and their values. The action [uses a SQL-like expression](service-bus-messaging-sql-rule-action) that loosely leans on the `SQL UPDATE` statement syntax. The action runs on the message after it matches the condition and before the message is selected into the subscription. The changes to the message properties are private to the message copied into the subscription.

Here's a .NET example that creates a SQL rule with an action to update the quantity when the color is Red.

# [Passwordless](#tab/passwordless)
```csharp
adminClient = new ServiceBusAdministrationClient(fullyQualifiedNamespace, new DefaultAzureCredential());    

// Create a SQL filter with color set to red
// Action is defined to set the quantity to half if the color is red
await adminClient.CreateRuleAsync(topicName, "ColorRed", new CreateRuleOptions 
{ Name = "RedOrdersWithAction",Filter = new SqlRuleFilter("user.color='red'"),Action = new SqlRuleAction("SET quantity = quantity / 2;")
}
```

# [Connection String](#tab/connection-string)
```csharp
adminClient = new ServiceBusAdministrationClient(connectionString);    

// Create a SQL filter with color set to red
// Action is defined to set the quantity to half if the color is red
await adminClient.CreateRuleAsync(topicName, "ColorRed", new CreateRuleOptions 
{ Name = "RedOrdersWithAction",Filter = new SqlRuleFilter("user.color='red'"),Action = new SqlRuleAction("SET quantity = quantity / 2;")
}
```

---

Important

When you update system properties through rule actions, you might change the expected behavior. Some properties are only evaluated when a message is received in a queue or a topic. Therefore, when you update these properties in a rule action and then deliver them in a subscription, they're ignored. Although when autoforwarding to another queue or topic, they're reevaluated.

- **ScheduledEnqueueTime**: When you set or update this property, it's ignored on the subscription.
- **MessageID with deduplication**: No deduplication is performed in the subscription when the MessageID is updated and results in a duplicate.
- **SessionID with partitioning**: In this scenario, the session ID is the partition key for partitioned entities and is used to decide the partition the message is sent to. Changing the sessionID in a rule action means that the partition key is changed after a message lands in a partition. As a result, the consumer might not receive some of these messages in the session. Even if the consumer receives the message, it appears as though they're coming from the wrong partition due to the changed partition key.

## Usage patterns

- **Broadcast** pattern

    The simplest usage scenario for a topic is that every subscription gets a copy of each message sent to a topic, which enables a broadcast pattern.
- **Partitioning** pattern

    Partitioning uses filters to distribute messages across several existing topic subscriptions in a predictable and **mutually exclusive** manner. Use the partitioning pattern when you scale out a system to handle many different contexts in functionally identical compartments that each hold a subset of the overall data. For example, customer profile information. With partitioning, a publisher submits the message into a topic without requiring any knowledge of the partitioning model. The message then is moved to the correct subscription from which it can then be retrieved by the partition's message handler.
- **Routing** pattern

    Routing uses filters to distribute messages across topic subscriptions in a predictable fashion, but **not necessarily exclusive**. In conjunction with the [auto forwarding](service-bus-auto-forwarding) feature, topic filters can be used to create complex routing graphs within a Service Bus namespace for message distribution within an Azure region. By using Azure Functions or Azure Logic Apps as a bridge between Azure Service Bus namespaces, you can create complex global topologies with direct integration into line-of-business applications.

Note

Because the Azure portal now supports Service Bus Explorer functionality, you can create or edit subscription filters from the portal.
