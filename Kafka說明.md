# Kafka 基本說明文件

## 目錄
- [什麼是 Kafka](#什麼是-kafka)
- [核心概念](#核心概念)
- [架構說明](#架構說明)
- [Producer 參數設定](#producer-參數設定)
- [Consumer 參數設定](#consumer-參數設定)
- [實務應用場景](#實務應用場景)

---

## 什麼是 Kafka

Apache Kafka 是一個分散式串流平台（Distributed Streaming Platform），主要用於建構即時資料管道和串流應用程式。它具有以下特點：

- **高吞吐量**：每秒可處理數百萬條訊息
- **低延遲**：毫秒級的訊息傳遞延遲
- **持久化**：訊息會被寫入磁碟並複製多份
- **可擴展性**：可水平擴展至數百台伺服器
- **容錯性**：自動故障轉移和資料複製

---

## 核心概念

### 1. **Broker（代理伺服器）**
- Kafka 叢集由一個或多個 Broker 組成
- 每個 Broker 是一個獨立的 Kafka 伺服器
- 負責接收、儲存和傳送訊息

### 2. **Topic（主題）**
- 訊息的分類單位
- Producer 將訊息發送到特定的 Topic
- Consumer 從 Topic 訂閱並消費訊息
- 一個 Topic 可以有多個分區（Partition）

### 3. **Partition（分區）**
- Topic 的物理分割單位
- 每個 Partition 是一個有序的訊息序列
- 分區內的訊息有唯一的 Offset（偏移量）
- 提供並行處理能力和資料備份

### 4. **Producer（生產者）**
- 負責向 Kafka Topic 發送訊息
- 可以選擇將訊息發送到特定的 Partition
- 支援同步和非同步發送模式

### 5. **Consumer（消費者）**
- 從 Kafka Topic 讀取訊息
- 可以加入 Consumer Group 實現負載平衡
- 維護自己的 Offset 來追蹤消費進度

### 6. **Consumer Group（消費者群組）**
- 多個 Consumer 組成一個邏輯群組
- 同一群組內的 Consumer 共同消費 Topic 的訊息
- 每個 Partition 只能被群組內的一個 Consumer 消費
- 不同群組可以獨立消費相同的訊息

### 7. **Offset（偏移量）**
- 訊息在 Partition 中的唯一識別碼
- 是一個遞增的整數
- Consumer 透過 Offset 追蹤已消費的訊息位置

### 8. **Replication（複製）**
- 每個 Partition 可以有多個副本（Replica）
- 一個 Leader 副本負責讀寫操作
- 多個 Follower 副本負責同步資料
- 提供高可用性和容錯能力

---

## 架構說明

```
┌─────────────────────────────────────────────────────────┐
│                    Kafka Cluster                        │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐             │
│  │ Broker 1 │  │ Broker 2 │  │ Broker 3 │             │
│  │          │  │          │  │          │             │
│  │ Topic A  │  │ Topic A  │  │ Topic B  │             │
│  │ Part.0   │  │ Part.1   │  │ Part.0   │             │
│  └──────────┘  └──────────┘  └──────────┘             │
└─────────────────────────────────────────────────────────┘
        ▲                              │
        │                              ▼
   ┌─────────┐                  ┌──────────┐
   │Producer │                  │Consumer  │
   │         │                  │ Group    │
   └─────────┘                  └──────────┘
```

**資料流程：**
1. Producer 將訊息發送到指定的 Topic
2. Kafka Broker 將訊息儲存在對應的 Partition
3. Consumer 從 Partition 讀取訊息
4. Consumer 提交 Offset 確認消費進度

---

## Producer 參數設定

### 必要參數

| 參數名稱 | 說明 | 範例值 |
|---------|------|--------|
| `BootstrapServers` | Kafka 伺服器位址列表 | `"localhost:9092"` |
| `KeySerializer` | Key 序列化器 | `StringSerializer` |
| `ValueSerializer` | Value 序列化器 | `StringSerializer` |

### 效能調校參數

| 參數名稱 | 說明 | 預設值 | 建議值 |
|---------|------|--------|--------|
| `Acks` | 確認機制：<br>• `0`：不等待確認<br>• `1`：Leader 確認<br>• `all/-1`：所有 ISR 確認 | `1` | `all`（高可靠性）<br>`1`（平衡）<br>`0`（高效能） |
| `Retries` | 發送失敗重試次數 | `2147483647` | `3-10` |
| `RetryBackoffMs` | 重試間隔時間（毫秒） | `100` | `100-500` |
| `BatchSize` | 批次大小（Bytes） | `16384` | `32768-65536` |
| `LingerMs` | 等待時間以組成批次（毫秒） | `0` | `5-100` |
| `CompressionType` | 壓縮演算法<br>（`none`, `gzip`, `snappy`, `lz4`, `zstd`） | `none` | `lz4` 或 `snappy` |
| `BufferMemory` | Producer 緩衝區大小（Bytes） | `33554432` (32MB) | `67108864` (64MB) |
| `MaxInFlightRequestsPerConnection` | 每個連線未確認請求數上限 | `5` | `1`（保證順序）<br>`5`（高吞吐） |
| `RequestTimeoutMs` | 請求超時時間（毫秒） | `30000` | `30000-60000` |
| `EnableIdempotence` | 啟用冪等性（避免重複訊息） | `true` | `true` |

### C# Confluent.Kafka 範例

```csharp
var config = new ProducerConfig
{
    // 必要參數
    BootstrapServers = "localhost:9092",
    
    // 可靠性設定
    Acks = Acks.All,                    // 等待所有副本確認
    EnableIdempotence = true,           // 啟用冪等性
    
    // 效能設定
    CompressionType = CompressionType.Lz4,
    BatchSize = 32768,                  // 32KB
    LingerMs = 10,                      // 等待 10ms 以組成批次
    
    // 重試設定
    MessageSendMaxRetries = 3,
    RetryBackoffMs = 100,
    
    // 超時設定
    RequestTimeoutMs = 30000,           // 30 秒
    
    // 安全設定（如需要）
    SecurityProtocol = SecurityProtocol.Plaintext,
};
```

---

## Consumer 參數設定

### 必要參數

| 參數名稱 | 說明 | 範例值 |
|---------|------|--------|
| `BootstrapServers` | Kafka 伺服器位址列表 | `"localhost:9092"` |
| `GroupId` | Consumer Group 識別碼 | `"my-consumer-group"` |
| `KeyDeserializer` | Key 反序列化器 | `StringDeserializer` |
| `ValueDeserializer` | Value 反序列化器 | `StringDeserializer` |

### 重要參數

| 參數名稱 | 說明 | 預設值 | 建議值 |
|---------|------|--------|--------|
| `AutoOffsetReset` | 當沒有初始 Offset 時的行為：<br>• `Earliest`：從最早訊息開始<br>• `Latest`：從最新訊息開始<br>• `Error`：拋出異常 | `Latest` | 依需求而定 |
| `EnableAutoCommit` | 自動提交 Offset | `true` | `false`（手動控制）<br>`true`（簡單場景） |
| `AutoCommitIntervalMs` | 自動提交間隔（毫秒） | `5000` | `1000-5000` |
| `SessionTimeoutMs` | Session 超時時間（毫秒） | `10000` | `10000-30000` |
| `HeartbeatIntervalMs` | 心跳間隔（毫秒） | `3000` | `3000` (應 < SessionTimeout/3) |
| `MaxPollIntervalMs` | 兩次 Poll 之間的最大間隔（毫秒） | `300000` (5分鐘) | `300000-600000` |
| `MaxPollRecords` | 單次 Poll 最大記錄數 | `500` | `100-1000` |
| `FetchMinBytes` | 最小 Fetch 大小（Bytes） | `1` | `1-50000` |
| `FetchMaxWaitMs` | 最大 Fetch 等待時間（毫秒） | `500` | `500-1000` |
| `MaxPartitionFetchBytes` | 每個 Partition 最大 Fetch 大小 | `1048576` (1MB) | `1048576-5242880` |

### Offset 管理策略

| 策略 | 說明 | 優點 | 缺點 |
|-----|------|------|------|
| **自動提交** | `EnableAutoCommit = true` | 簡單易用 | 可能遺失訊息或重複消費 |
| **手動同步提交** | `consumer.Commit()` | 完全控制，確保處理完才提交 | 阻塞操作，影響吞吐量 |
| **手動非同步提交** | `consumer.CommitAsync()` | 高吞吐量 | 需處理提交失敗情況 |

### C# Confluent.Kafka 範例

```csharp
var config = new ConsumerConfig
{
    // 必要參數
    BootstrapServers = "localhost:9092",
    GroupId = "my-consumer-group",
    
    // Offset 管理
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false,           // 手動提交以確保可靠性
    
    // Session 管理
    SessionTimeoutMs = 10000,           // 10 秒
    HeartbeatIntervalMs = 3000,         // 3 秒
    MaxPollIntervalMs = 300000,         // 5 分鐘
    
    // 資料獲取設定
    MaxPollRecords = 500,
    FetchMinBytes = 1,
    FetchMaxWaitMs = 500,
    
    // 安全設定（如需要）
    SecurityProtocol = SecurityProtocol.Plaintext,
};

using (var consumer = new ConsumerBuilder<string, string>(config).Build())
{
    consumer.Subscribe("test-topic");
    
    try
    {
        while (true)
        {
            var result = consumer.Consume(TimeSpan.FromSeconds(1));
            
            if (result != null)
            {
                // 處理訊息
                ProcessMessage(result.Message);
                
                // 手動提交 Offset
                consumer.Commit(result);
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"錯誤: {ex.Message}");
    }
}
```

---

## 實務應用場景

### 1. **訊息佇列（Message Queue）**
- 解耦服務之間的依賴關係
- 非同步處理提升系統效能
- 範例：訂單處理、郵件發送

### 2. **日誌聚合（Log Aggregation）**
- 收集分散式系統的日誌
- 集中化日誌分析和監控
- 範例：ELK Stack（Elasticsearch、Logstash、Kibana）

### 3. **即時資料串流（Stream Processing）**
- 即時資料分析和處理
- 串流計算和聚合
- 範例：即時儀表板、欺詐檢測

### 4. **事件溯源（Event Sourcing）**
- 記錄所有狀態變更事件
- 可重建任意時間點的系統狀態
- 範例：金融交易系統、審計追蹤

### 5. **資料同步（Data Synchronization）**
- 在不同系統間同步資料
- 資料庫變更事件捕獲（CDC）
- 範例：資料倉儲、快取更新

---

## 效能調校建議

### Producer 調校

**高吞吐量場景：**
```csharp
Acks = Acks.Leader,                     // 只等待 Leader 確認
CompressionType = CompressionType.Lz4,  // 使用壓縮
BatchSize = 65536,                      // 增大批次
LingerMs = 100,                         // 增加等待時間
BufferMemory = 67108864,                // 增大緩衝區
```

**高可靠性場景：**
```csharp
Acks = Acks.All,                        // 等待所有副本
EnableIdempotence = true,               // 啟用冪等性
MaxInFlightRequestsPerConnection = 1,   // 保證順序
Retries = 10,                           // 增加重試
```

### Consumer 調校

**提升消費速度：**
```csharp
MaxPollRecords = 1000,                  // 增大單次獲取數量
FetchMinBytes = 50000,                  // 增大最小 Fetch 大小
MaxPartitionFetchBytes = 5242880,       // 增大 Partition Fetch 大小
```

**保證消費可靠性：**
```csharp
EnableAutoCommit = false,               // 手動提交
AutoOffsetReset = AutoOffsetReset.Earliest,  // 從頭消費
SessionTimeoutMs = 30000,               // 增加超時時間
```

---

## 常見問題

### Q1: 如何保證訊息不遺失？

**Producer 端：**
- 設定 `Acks = All`
- 啟用 `EnableIdempotence = true`
- 適當設定重試次數

**Broker 端：**
- 設定足夠的副本數（Replication Factor ≥ 3）
- 設定 `min.insync.replicas ≥ 2`

**Consumer 端：**
- 手動提交 Offset
- 確保處理成功後才提交

### Q2: 如何保證訊息順序？

**同一 Partition 內：**
- Producer 設定 `MaxInFlightRequestsPerConnection = 1`
- 使用相同的 Key 確保進入同一 Partition

**跨 Partition：**
- Kafka 無法保證跨 Partition 的順序
- 需要應用層邏輯處理

### Q3: 如何處理訊息重複？

**冪等性 Producer：**
- 啟用 `EnableIdempotence = true`
- 自動去重同一 Producer Session 內的重複訊息

**Consumer 端去重：**
- 使用唯一識別碼（如訂單號）
- 在資料庫或快取中記錄已處理訊息

### Q4: Consumer 如何水平擴展？

- 增加 Consumer 實例加入同一 Consumer Group
- Consumer 數量不應超過 Partition 數量
- Kafka 自動進行負載平衡（Rebalance）

---

## 監控指標

### Producer 監控

- **訊息發送速率**（messages/sec）
- **訊息發送延遲**（ms）
- **錯誤率**（errors/sec）
- **重試次數**
- **批次大小平均值**

### Consumer 監控

- **消費速率**（messages/sec）
- **消費延遲**（Lag）- 未消費訊息數
- **Offset 提交頻率**
- **Rebalance 次數**
- **處理時間**

### Broker 監控

- **吞吐量**（MB/sec）
- **請求延遲**
- **副本同步延遲**
- **磁碟使用率**
- **網路流量**

---

## 參考資源

- [Apache Kafka 官方文件](https://kafka.apache.org/documentation/)
- [Confluent.Kafka .NET Client](https://docs.confluent.io/kafka-clients/dotnet/current/overview.html)
- [Kafka: The Definitive Guide](https://www.confluent.io/resources/kafka-the-definitive-guide/)

---

**文件版本：** 1.0  
**最後更新：** 2026年2月13日
