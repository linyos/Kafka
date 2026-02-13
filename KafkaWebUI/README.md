# Kafka Web UI - 訊息發送介面

一個現代化的 Web UI 介面，讓使用者可以輕鬆透過網頁發送訊息到 Apache Kafka。

## 🏗️ 專案架構

- **後端**: ASP.NET Core 10 Minimal API
- **前端**: React 18 (使用 CDN，無需 Node.js)
- **訊息佇列**: Apache Kafka 2.13 (透過 Confluent.Kafka)

## 📋 功能特色

✅ 美觀的現代化 UI 介面  
✅ 即時訊息發送  
✅ 可選擇不同的 Kafka Topic  
✅ 顯示發送結果（Partition、Offset）  
✅ 錯誤處理與友善提示  
✅ 響應式設計，支援各種裝置  

## 🚀 快速開始

### 1. 啟動 Kafka (使用 Docker Compose)

```bash
cd C:\SEN\Coding\Kafka
docker-compose up -d
```

確認 Kafka 正在運行：
```bash
docker ps
```

### 2. 啟動 Web UI 應用

```bash
cd C:\SEN\Coding\Kafka\KafkaWebUI
dotnet run
```

### 3. 開啟瀏覽器

預設網址：
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001

## 📖 使用說明

1. **選擇 Topic**: 從下拉選單選擇要發送訊息的 Topic（預設為 `test-topic`）
2. **輸入訊息**: 在文字框中輸入要發送的訊息內容
3. **發送**: 點擊「發送訊息」按鈕
4. **查看結果**: 發送成功後會顯示 Topic、Partition 和 Offset 資訊

## 🔧 API 端點

### POST /api/messages
發送訊息到 Kafka

**Request Body:**
```json
{
  "topic": "test-topic",
  "message": "你的訊息內容"
}
```

**Response (成功):**
```json
{
  "success": true,
  "message": "訊息已成功發送",
  "partition": 0,
  "offset": 123,
  "topic": "test-topic"
}
```

### GET /api/topics
獲取可用的 Kafka Topics

**Response:**
```json
["test-topic"]
```

## 📦 依賴套件

- `Confluent.Kafka` (2.13.0) - Kafka 客戶端
- `ASP.NET Core 10` - Web API 框架

## 🎯 與現有專案整合

此專案可以與現有的 `KafkaConsumer` 專案配合使用：

1. 啟動 Kafka (docker-compose)
2. 啟動 KafkaWebUI (本專案)
3. 啟動 KafkaConsumer

透過 Web UI 發送的訊息會被 Consumer 即時接收並顯示。

## 🛠️ 開發模式

```bash
dotnet watch run
```

這會啟用熱重載，修改程式碼後自動重新編譯。

## 📝 設定檔

Kafka 連線設定位於 `Program.cs` 中：

```csharp
var config = new ProducerConfig
{
    BootstrapServers = "localhost:9092",
    Acks = Acks.All,
    EnableIdempotence = true
};
```

如需修改 Kafka 伺服器位址或其他參數，請編輯此設定。

## 🎨 自訂 UI

前端程式碼位於 `wwwroot/index.html`，採用：
- React 18 (無需建置工具)
- 現代化漸層設計
- 響應式佈局
- 動畫效果

可直接編輯 HTML 檔案自訂樣式和功能。

## ⚠️ 注意事項

1. 確保 Kafka 在 `localhost:9092` 上運行
2. 第一次運行前需要執行 `docker-compose up -d` 啟動 Kafka
3. 如果修改 Topic，Consumer 端也需要訂閱相應的 Topic

## 📚 相關專案

- `KafkaProducer` - 命令列 Producer
- `KafkaConsumer` - 命令列 Consumer
- `KafkaWebUI` - Web UI Producer (本專案)

## 🤝 測試流程

1. 啟動 Kafka: `docker-compose up -d`
2. 啟動 Consumer: `cd KafkaConsumer && dotnet run`
3. 啟動 Web UI: `cd KafkaWebUI && dotnet run`
4. 開啟瀏覽器 http://localhost:5000
5. 發送測試訊息
6. 在 Consumer 終端機中查看接收到的訊息

---

**建立日期**: 2026-02-13  
**版本**: 1.0.0
