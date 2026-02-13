# Kafka 專案說明

這是一個完整的 Apache Kafka 學習與實作專案，包含 Producer、Consumer 和 Web UI 介面。

## 📦 專案結構

```
Kafka/
├── docker-compose.yml          # Kafka 與 Zookeeper 容器設定
├── Kafka說明.md                # Kafka 核心概念與參數詳細說明
├── start-all.bat               # 一鍵啟動所有服務（推薦）
│
├── KafkaProducer/              # 命令列 Producer
│   ├── Program.cs
│   └── KafkaProducer.csproj
│
├── KafkaConsumer/              # 命令列 Consumer
│   ├── Program.cs
│   └── KafkaConsumer.csproj
│
└── KafkaWebUI/                 # Web UI Producer ⭐ 新增
    ├── Program.cs              # ASP.NET Core Minimal API
    ├── wwwroot/
    │   └── index.html          # React 前端介面
    ├── README.md
    └── start.bat               # Web UI 獨立啟動腳本
```

## 🚀 快速開始

### 方法 1: 一鍵啟動（推薦）

```bash
# 啟動完整系統（Kafka + Consumer + Web UI）
start-all.bat
```

這會自動：
1. ✅ 啟動 Kafka 和 Zookeeper
2. ✅ 在新視窗啟動 Consumer 監聽
3. ✅ 啟動 Web UI 並自動開啟瀏覽器

### 方法 2: 手動分步啟動

#### 步驟 1: 啟動 Kafka

```bash
docker-compose up -d
```

#### 步驟 2: 啟動 Consumer (查看訊息)

```bash
cd KafkaConsumer
dotnet run
```

#### 步驟 3: 選擇 Producer 方式

**選項 A - Web UI Producer (推薦) 🌟**
```bash
cd KafkaWebUI
dotnet run
# 瀏覽器開啟: http://localhost:5000
```

**選項 B - 命令列 Producer**
```bash
cd KafkaProducer
dotnet run
```

## 🎯 各專案說明

### 1. KafkaProducer (命令列版)
- 傳統命令列介面
- 適合快速測試和自動化腳本
- 輸入 `exit` 退出

### 2. KafkaConsumer (監聽器)
- 持續監聽 `test-topic`
- 顯示接收到的訊息和 Partition 資訊
- 按 `Ctrl+C` 停止

### 3. KafkaWebUI (Web 介面) ⭐ **新增**
- 🎨 美觀的現代化 UI 介面
- ✨ React 18 前端 + ASP.NET Core Minimal API
- 📊 即時顯示發送結果（Topic、Partition、Offset）
- 🚀 無需安裝 Node.js（使用 CDN）
- 📱 響應式設計，支援手機和平板

**特色功能：**
- 選擇不同的 Topic
- 輸入訊息內容
- 即時錯誤提示
- 發送狀態動畫
- 成功/失敗訊息提示

## 📖 使用場景

### 場景 1: 學習 Kafka 基本概念
```bash
# 1. 啟動 Kafka
docker-compose up -d

# 2. 啟動 Consumer 觀察訊息
cd KafkaConsumer && dotnet run

# 3. 使用 Web UI 發送測試訊息
cd KafkaWebUI && dotnet run
```

### 場景 2: 開發測試
使用 Web UI 快速發送各種測試訊息，觀察 Consumer 的處理行為。

### 場景 3: 演示展示
Web UI 提供視覺化介面，適合向他人展示 Kafka 的訊息傳遞機制。

## 🔧 技術棧

| 元件 | 技術 |
|------|------|
| **訊息佇列** | Apache Kafka 7.4.0 |
| **容器化** | Docker + Docker Compose |
| **Producer (CLI)** | .NET 10 Console App |
| **Consumer** | .NET 10 Console App |
| **Web UI 後端** | ASP.NET Core 10 Minimal API |
| **Web UI 前端** | React 18 (CDN) |
| **Kafka 客戶端** | Confluent.Kafka 2.13.0 |

## 📝 設定說明

### Kafka 連線設定
所有專案預設連接到 `localhost:9092`

如需修改，請編輯各專案的 `Program.cs`:
```csharp
BootstrapServers = "localhost:9092"
```

### Docker Compose 設定
`docker-compose.yml` 包含：
- **Zookeeper** (port 2181)
- **Kafka Broker** (port 9092)

## 🎓 學習資源

請參閱 [Kafka說明.md](./Kafka說明.md) 獲取：
- ✅ Kafka 核心概念詳解
- ✅ Producer/Consumer 參數設定
- ✅ 效能調校建議
- ✅ 常見問題解答
- ✅ 實務應用場景

## 🧪 測試流程

### 完整測試流程
1. **啟動系統**: 執行 `start-all.bat`
2. **開啟瀏覽器**: http://localhost:5000
3. **發送訊息**: 在 Web UI 輸入訊息並點擊發送
4. **觀察結果**:
   - Web UI 顯示發送成功（Partition、Offset）
   - Consumer 視窗即時顯示接收到的訊息

### 驗證訊息流
```
Web UI (Producer) 
    ↓ 發送訊息
Kafka Broker (localhost:9092)
    ↓ 儲存訊息
Consumer 視窗
    ↓ 顯示: "接收到訊息: 'xxx' (來自 Partition 0)"
```

## 🛠️ 常見操作

### 查看 Kafka 容器狀態
```bash
docker ps
```

### 停止 Kafka
```bash
docker-compose down
```

### 重新建置專案
```bash
dotnet build
```

### 清理並重建
```bash
docker-compose down -v  # 清除 Kafka 資料
dotnet clean
dotnet build
```

## ⚠️ 注意事項

1. **首次使用**: 需要啟動 Docker Desktop
2. **Port 衝突**: 確保 9092 (Kafka) 和 5000 (Web UI) 未被佔用
3. **Topic 管理**: 預設使用 `test-topic`，可在 Web UI 選擇不同 Topic
4. **訊息持久化**: 訊息儲存在 Docker volume，`docker-compose down -v` 會清除

## 📊 效能建議

詳細的 Producer/Consumer 參數調校請參考 [Kafka說明.md](./Kafka說明.md)

**快速建議：**
- **高吞吐量**: 增大 `BatchSize`, 使用壓縮
- **高可靠性**: 設定 `Acks = All`, 啟用 `EnableIdempotence`
- **保證順序**: 設定 `MaxInFlightRequestsPerConnection = 1`

## 🤝 專案特點

✅ **完整性**: 包含 Producer、Consumer、Web UI  
✅ **易用性**: 一鍵啟動腳本，開箱即用  
✅ **現代化**: React + ASP.NET Core 技術棧  
✅ **教育性**: 詳細的中文說明文件  
✅ **實用性**: 可作為實際專案的起點  

## 🔄 更新日誌

### v2.0 (2026-02-13) - Web UI 版本
- ✨ 新增 KafkaWebUI 專案
- ✨ React 18 現代化前端介面
- ✨ ASP.NET Core Minimal API 後端
- ✨ 一鍵啟動腳本 `start-all.bat`
- 📝 更新專案說明文件

### v1.0 (初始版本)
- ✅ 基本的 Producer 和 Consumer
- ✅ Docker Compose 設定
- ✅ 核心概念說明文件

---

**版本**: 2.0  
**最後更新**: 2026-02-13  
**維護者**: SEN  
**授權**: MIT
