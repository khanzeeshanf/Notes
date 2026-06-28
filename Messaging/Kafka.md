
# Apache Kafka 
is an open-source distributed event streaming platform that can be used either as a message queue or as a stream processing system.   
<img width="1024" height="1536" alt="Kafka" src="https://github.com/user-attachments/assets/153afde2-d89a-4939-ac7a-266a77521a73" />

Kafka excels in delivering high performance, scalability, and durability. It's engineered to handle vast volumes of data in real-time, and when configured properly (with appropriate replication and acknowledgment settings), it can provide strong guarantees against message loss.   

# Kafka System Design Study Notes

## 1. Motivating Example: The World Cup
To understand Kafka's value, imagine a website providing real-time updates for a World Cup tournament. 
* **The Basic Setup:** As events (goals, cards, substitutions) occur, a **Producer** sends these updates to a **Queue**. A **Consumer** server reads from this queue to update the website.
* **Scaling Challenges:** When the tournament grows from a few teams to a thousand games happening simultaneously, a single queue becomes a bottleneck.
* **Horizontal Scaling:** We add more servers. However, this risks processing events out of order. 
* **Partitioning Strategy:** To solve the ordering issue, we distribute events based on the **Game ID**. All events for the *Brazil vs. Argentina* match go to one partition, while *France* match events go to another. This guarantees events from the same game are processed sequentially.
* **Consumer Groups:** To handle high volume, we use **Consumer Groups**. This ensures that each event is processed by exactly one consumer in the group, preventing the same goal from being counted multiple times.
* **Topics:** To manage different sports (e.g., separating Soccer and Basketball), we use **Topics**. Consumers subscribe to specific topics, allowing for clean data organization and logical grouping.

## 2. Core Concepts
* **Broker:** The physical or virtual server that hosts partitions.
* **Partition:** An ordered, immutable, append-only log file on disk. This is the unit of scale.
* **Topic:** A logical grouping of partitions.
* **Producer:** The component that publishes records to topics.
* **Consumer:** The component that reads records from topics.
* **Offset:** A unique identifier for a message within a partition. Consumers use offsets to track their progress and resume after failures.
* **Replication:** Each partition has one **Leader** (handles all traffic) and multiple **Followers** (passive backups for durability).

## 3. When to Use Kafka
* **Asynchronous Processing:** When the system doesn't require an immediate response (e.g., transcoding a video upload in the background).
* **Ordered Message Processing:** When processing order is critical (e.g., ticket booking queues).
* **Decoupling Services:** When producers and consumers need to scale independently (e.g., handling spikes in competitive programming submissions).
* **Real-time Streams:** Processing infinite streams of data (e.g., aggregating ad clicks).
* **Pub/Sub Systems:** Broadcasting messages to multiple consumers simultaneously (e.g., live chat comments in a video stream).

## 4. Deep Dives for Interviews

### Scalability
* **Message Size:** Keep messages under **1MB**. Do not store large media blobs on Kafka; store the object in *S3* and send the *S3 URL* as the message.
* **Hot Partitions:** If one partition is overwhelmed (e.g., a viral ad), use a **compound key** (e.g., `AdID:RandomNumber`) to distribute traffic across more partitions.

### Durability
* **`acks` Setting:** Determines how many followers must acknowledge a message for it to be considered "written." Setting it to `all` provides maximum durability at the cost of performance.
* **Replication Factor:** Default is 3; increase this for higher availability.

### Error Handling
* **Producer Retries:** Configure retries and enable **idempotent producer mode** to prevent duplicate messages.
* **Consumer Retries:** Kafka doesn't support built-in retries. Implement a **Retry Topic** for failed events. If it fails after $N$ attempts, move it to a **Dead Letter Queue (DLQ)** for manual inspection.

### Performance Optimization
* **Batching:** Aggregate multiple messages before sending to reduce network overhead.
* **Compression:** Use algorithms like *gzip* to reduce message size and increase throughput.

### Retention Policy
* Defined per topic by time (`retention.ms`) or size (`retention.bytes`). Kafka will purge data once either limit is reached.

