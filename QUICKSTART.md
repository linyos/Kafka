# 🚀 Kafka Web UI 快速使用指南

## 📋 前置需求

✅ Docker Desktop 已安裝並運行  
✅ .NET 10 SDK 已安裝  
✅ Port 9092 和 5000 未被佔用  

## ⚡ 最快速啟動（推薦）

### 1. 雙擊執行
```
start-all.bat
```

就這樣！腳本會自動：
- ✅ 啟動 Kafka
- ✅ 啟動 Consumer (新視窗)
- ✅ 啟動 Web UI (新視窗)
- ✅ 自動開啟瀏覽器

### 2. 開始使用

瀏覽器會自動開啟 http://localhost:5000

![Web UI 預覽]
1. 選擇 Topic (預設: test-topic)
2. 輸入訊息內容
3. 點擊「發送訊息」
4. 查看 Consumer 視窗接收到的訊息

## 🎯 分步操作指南

### 如果想要手動控制每個步驟

#### 步驟 1: 啟動 Kafka
```bash
docker-compose up -d
```

等待 10-15 秒讓 Kafka 完全啟動

#### 步驟 2: 啟動 Consumer (監聽訊息)
開啟新的終端機視窗：
```bash
cd KafkaConsumer
dotnet run
```

保持這個視窗開啟，你會在這裡看到接收到的所有訊息

#### 步驟 3: 啟動 Web UI
開啟另一個終端機視窗：
```bash
cd KafkaWebUI
dotnet run
```

#### 步驟 4: 開啟瀏覽器
訪問: http://localhost:5000

## 📝 使用範例

### 範例 1: 發送簡單訊息
```
Topic: test-topic
訊息: Hello Kafka!
```
點擊「發送訊息」，你會看到：
- ✅ Web UI 顯示: "訊息已成功發送"
- ✅ 顯示 Partition 和 Offset
- ✅ Consumer 視窗顯示: "接收到訊息: 'Hello Kafka!'"

### 範例 2: 發送 JSON 訊息
```
Topic: test-topic
訊息: {"userId": 123, "action": "login", "timestamp": "2026-02-13T11:45:00Z"}
```

### 範例 3: 測試連續發送
快速發送多條訊息，觀察 Consumer 的即時處理能力

## 🔍 驗證系統運行

### 檢查 Kafka 是否運行
```bash
docker ps
```
應該看到 `broker` 和 `zookeeper` 容器在運行

### 檢查 Consumer 是否接收訊息
在 Consumer 視窗中應該看到類似輸出：
```
接收到訊息: 'Hello Kafka!' (來自 Partition 0)
```

### 檢查 Web UI 狀態
瀏覽器開發者工具 (F12) 的 Network 標籤應該顯示：
```
POST /api/messages - 200 OK
```

## ⚠️ 常見問題排除

### 問題 1: 無法啟動 Kafka
**錯誤**: "Docker 未運行"  
**解決**: 啟動 Docker Desktop

### 問題 2: Web UI 無法發送訊息
**錯誤**: "無法連接到伺服器"  
**檢查步驟**:
1. Kafka 是否運行? → `docker ps`
2. Web UI 是否啟動? → 檢查終端機輸出
3. Port 5000 是否被佔用? → 更換其他 port

### 問題 3: Consumer 沒有接收到訊息
**可能原因**:
- Consumer 未訂閱正確的 Topic
- Kafka 未正常運行
- 訊息發送失敗

**解決**: 
1. 重啟 Consumer: Ctrl+C 然後 `dotnet run`
2. 檢查 Web UI 發送回應

### 問題 4: Port 衝突
**錯誤**: "Address already in use"  
**解決**: 
```bash
# 修改 KafkaWebUI/Properties/launchSettings.json
# 或使用命令列指定 port:
dotnet run --urls "http://localhost:6000"
```

## 🛑 停止服務

### 停止 Web UI 和 Consumer
在各自的終端機視窗按 `Ctrl+C`

### 停止 Kafka
```bash
docker-compose down
```

### 完全清除 Kafka 資料
```bash
docker-compose down -v
```

## 📊 監控與除錯

### 查看 Kafka 日誌
```bash
docker logs broker
```

### 查看 Web UI 日誌
終端機中會即時顯示 HTTP 請求和錯誤訊息

### 使用瀏覽器開發者工具
F12 → Network 標籤，查看 API 請求詳情

## 🎓 進階使用

### 修改 Kafka 設定
編輯 `docker-compose.yml`

### 新增自訂 Topic
1. 進入 Kafka 容器:
```bash
docker exec -it broker bash
```

2. 建立新 Topic:
```bash
kafka-topics --create --topic my-topic --bootstrap-server localhost:9092
```

3. 在 Web UI 的 `Program.cs` 中新增到 topics 列表

### 自訂 UI 樣式
編輯 `KafkaWebUI/wwwroot/index.html`，修改 CSS 樣式

## 📞 需要幫助？

1. 查看詳細文件: [Kafka說明.md](./Kafka說明.md)
2. 查看 Web UI 文件: [KafkaWebUI/README.md](./KafkaWebUI/README.md)
3. 查看專案總覽: [README.md](./README.md)

## ✅ 快速測試清單

- [ ] Docker 已啟動
- [ ] 執行 `start-all.bat`
- [ ] Consumer 視窗已開啟並顯示 "正在等待訊息..."
- [ ] 瀏覽器已自動開啟 Web UI
- [ ] 發送測試訊息 "Hello Kafka!"
- [ ] Consumer 視窗顯示接收到的訊息
- [ ] Web UI 顯示成功訊息和 Partition/Offset

全部打勾就表示系統運行正常！🎉

---

**提示**: 如果這是你第一次使用，建議先執行 `start-all.bat` 體驗完整流程！
