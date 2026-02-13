# 🏗️ Kafka 專案系統架構

## 📐 系統架構圖

```
┌─────────────────────────────────────────────────────────────────┐
│                         使用者介面層                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌─────────────────┐  ┌─────────────────┐  ┌────────────────┐ │
│  │  Web UI 介面    │  │  命令列 CLI     │  │  Consumer 監聽 │ │
│  │  (React 18)     │  │  (Console)      │  │  (Console)     │ │
│  │  port: 5000     │  │                 │  │                │ │
│  └────────┬────────┘  └────────┬────────┘  └────────▲───────┘ │
│           │                    │                     │         │
└───────────┼────────────────────┼─────────────────────┼─────────┘
            │                    │                     │
            ▼                    ▼                     │
┌───────────────────────────────────────────────────────────────┐
│                        應用程式層                              │
├───────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌─────────────────┐  ┌─────────────────┐                   │
│  │  Web API        │  │  Producer CLI   │                   │
│  │  (ASP.NET Core) │  │  (.NET Console) │                   │
│  │  - POST /api/   │  │  - 發送訊息     │                   │
│  │    messages     │  │  - 互動式輸入   │                   │
│  │  - GET /api/    │  │                 │                   │
│  │    topics       │  │                 │                   │
│  └────────┬────────┘  └────────┬────────┘                   │
│           │                    │                             │
│           └────────────────────┼─────────────────┐           │
│                                │                 │           │
└────────────────────────────────┼─────────────────┼───────────┘
                                 │                 │
                                 ▼                 │
┌───────────────────────────────────────────────────────────────┐
│                      Kafka 客戶端層                            │
├───────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌────────────────────────────────────────────────────────┐  │
│  │        Confluent.Kafka .NET Client (v2.13.0)           │  │
│  │                                                        │  │
│  │  ┌──────────────┐              ┌──────────────┐      │  │
│  │  │  Producer    │              │  Consumer    │      │  │
│  │  │  - Acks=All  │              │  - GroupId   │      │  │
│  │  │  - Idempotent│              │  - AutoOffset│      │  │
│  │  └──────┬───────┘              └──────▲───────┘      │  │
│  │         │                             │              │  │
│  └─────────┼─────────────────────────────┼──────────────┘  │
│            │                             │                 │
└────────────┼─────────────────────────────┼─────────────────┘
             │                             │
             ▼                             │
┌───────────────────────────────────────────────────────────────┐
│                    Kafka 訊息佇列層                            │
├───────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │           Kafka Broker (localhost:9092)                 │ │
│  │                                                         │ │
│  │   Topics:                                               │ │
│  │   ┌─────────────────────────────────────────────────┐  │ │
│  │   │  test-topic                                     │  │ │
│  │   │  ├─ Partition 0 (Leader)                        │  │ │
│  │   │  ├─ Partition 1                                 │  │ │
│  │   │  └─ Partition 2                                 │  │ │
│  │   └─────────────────────────────────────────────────┘  │ │
│  │                                                         │ │
│  │   ┌─────────────────────────────────────────────────┐  │ │
│  │   │  Offset Management                              │  │ │
│  │   │  - Consumer Group Coordinator                   │  │ │
│  │   │  - Offset Storage                               │  │ │
│  │   └─────────────────────────────────────────────────┘  │ │
│  └─────────────────────────────────────────────────────────┘ │
│                                                               │
│  ┌─────────────────────────────────────────────────────────┐ │
│  │           Zookeeper (localhost:2181)                    │ │
│  │           - Cluster Management                          │ │
│  │           - Configuration Management                    │ │
│  └─────────────────────────────────────────────────────────┘ │
│                                                               │
└───────────────────────────────────────────────────────────────┘
             ▲
             │
┌────────────┴───────────────────────────────────────────────────┐
│                      容器化層 (Docker)                         │
├───────────────────────────────────────────────────────────────┤
│                                                               │
│  Docker Compose (docker-compose.yml)                          │
│  - zookeeper: confluentinc/cp-zookeeper:7.4.0               │
│  - broker: confluentinc/cp-kafka:7.4.0                       │
│                                                               │
└───────────────────────────────────────────────────────────────┘
```

## 📊 資料流向

### Producer → Kafka → Consumer

```
[使用者輸入]
     │
     ▼
┌─────────────────┐
│  Web UI / CLI   │  1. 使用者輸入訊息
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│  Producer API   │  2. 建立 Kafka 訊息
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│  Kafka Client   │  3. 序列化 & 傳送
└────────┬────────┘
         │ (Network: localhost:9092)
         ▼
┌─────────────────┐
│  Kafka Broker   │  4. 儲存訊息到 Partition
│                 │  5. 分配 Offset
└────────┬────────┘
         │
         │ (Poll Request)
         ▼
┌─────────────────┐
│  Consumer       │  6. 拉取訊息
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│  終端機顯示      │  7. 顯示訊息內容
└─────────────────┘
```

## 🗂️ 專案檔案結構

```
Kafka/
│
├── 📄 docker-compose.yml          # Docker 容器設定
├── 📄 Kafka.sln                   # Visual Studio Solution
├── 📄 README.md                   # 專案總覽
├── 📄 QUICKSTART.md               # 快速開始指南
├── 📄 FEATURES.md                 # 功能展示文件
├── 📄 Kafka說明.md                # Kafka 詳細說明
├── 📄 start-all.bat               # 一鍵啟動腳本
│
├── 📁 KafkaProducer/              # 命令列 Producer
│   ├── Program.cs                 # 主程式
│   ├── KafkaProducer.csproj       # 專案檔
│   ├── bin/                       # 編譯輸出
│   └── obj/                       # 編譯中間檔
│
├── 📁 KafkaConsumer/              # 命令列 Consumer
│   ├── Program.cs                 # 主程式
│   ├── KafkaConsumer.csproj       # 專案檔
│   ├── bin/                       # 編譯輸出
│   └── obj/                       # 編譯中間檔
│
└── 📁 KafkaWebUI/                 # Web UI Producer ⭐
    ├── Program.cs                 # ASP.NET Core API
    ├── KafkaWebUI.csproj          # 專案檔
    ├── README.md                  # Web UI 說明
    ├── start.bat                  # 獨立啟動腳本
    ├── wwwroot/                   # 靜態檔案
    │   └── index.html             # React 前端
    ├── Properties/
    │   └── launchSettings.json    # 啟動設定
    ├── bin/                       # 編譯輸出
    └── obj/                       # 編譯中間檔
```

## 🔌 API 端點設計

### Web API (KafkaWebUI)

#### POST /api/messages
發送訊息到 Kafka

**Request:**
```json
{
  "topic": "test-topic",
  "message": "Hello Kafka!"
}
```

**Response (Success):**
```json
{
  "success": true,
  "message": "訊息已成功發送",
  "partition": 0,
  "offset": 123,
  "topic": "test-topic"
}
```

**Response (Error):**
```json
{
  "success": false,
  "message": "發送失敗: Connection refused"
}
```

#### GET /api/topics
取得可用的 Topics

**Response:**
```json
["test-topic", "user-events", "system-logs"]
```

## 🔧 技術棧總覽

### 前端技術
| 技術 | 版本 | 用途 |
|------|------|------|
| React | 18 | UI 框架 |
| JavaScript | ES6+ | 程式邏輯 |
| CSS3 | - | 樣式設計 |
| HTML5 | - | 頁面結構 |

### 後端技術
| 技術 | 版本 | 用途 |
|------|------|------|
| .NET | 10 | 執行環境 |
| ASP.NET Core | 10 | Web API 框架 |
| C# | 13 | 程式語言 |

### 訊息佇列
| 技術 | 版本 | 用途 |
|------|------|------|
| Apache Kafka | 7.4.0 | 訊息佇列 |
| Zookeeper | 7.4.0 | 叢集管理 |
| Confluent.Kafka | 2.13.0 | .NET 客戶端 |

### 容器化
| 技術 | 版本 | 用途 |
|------|------|------|
| Docker | - | 容器運行 |
| Docker Compose | 3 | 多容器編排 |

## 🚀 部署架構

### 開發環境
```
本機 (localhost)
├── Docker Desktop
│   ├── Zookeeper (port 2181)
│   └── Kafka Broker (port 9092)
├── .NET Runtime 10
│   ├── KafkaProducer (CLI)
│   ├── KafkaConsumer (CLI)
│   └── KafkaWebUI (Web)
└── 瀏覽器 (http://localhost:5000)
```

### 生產環境建議
```
Kubernetes Cluster
├── Kafka StatefulSet (3 replicas)
├── Zookeeper StatefulSet (3 replicas)
├── Web UI Deployment (2+ replicas)
├── Consumer Deployment (Auto-scaling)
└── Load Balancer (HTTPS)
```

## 📈 可擴展性設計

### 水平擴展
- ✅ 增加 Kafka Broker 節點
- ✅ 增加 Partition 數量
- ✅ 增加 Consumer 實例
- ✅ 增加 Web UI 實例

### 垂直擴展
- ✅ 提升 Broker 記憶體
- ✅ 使用 SSD 儲存
- ✅ 增加 CPU 核心數

## 🔒 安全性考量

### 當前實作
- ⚠️ 無身份驗證
- ⚠️ 無加密傳輸
- ⚠️ 無授權控制

### 生產環境建議
- ✅ 啟用 SSL/TLS
- ✅ SASL 身份驗證
- ✅ ACL 權限控制
- ✅ 網路隔離

## 📊 監控指標

### Producer 監控
- 訊息發送速率 (msg/s)
- 發送成功率 (%)
- 平均延遲 (ms)
- 錯誤率 (%)

### Consumer 監控
- 訊息消費速率 (msg/s)
- Consumer Lag (訊息積壓)
- 處理時間 (ms)
- Rebalance 次數

### Broker 監控
- 吞吐量 (MB/s)
- 請求延遲 (ms)
- 磁碟使用率 (%)
- 網路流量 (MB/s)

---

**架構版本**: 2.0  
**最後更新**: 2026-02-13
