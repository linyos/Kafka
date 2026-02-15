# Kafka Consumer Windows 服務

## 功能特色

- **日誌記錄**: 使用 Serilog 記錄所有接收到的 Kafka 訊息和系統事件
- **Windows 服務支援**: 可註冊為 Windows 服務，開機自動啟動
- **配置檔案**: 透過 appsettings.json 配置 Kafka 連線資訊

## 日誌功能

所有接收到的訊息都會被記錄到 `logs/kafka-consumer-[日期].log` 檔案中，包含以下資訊:
- 訊息內容
- Partition 編號
- Offset 位置
- 時間戳記

日誌檔案會按日期滾動，保留最近 30 天的記錄。

## 配置說明

編輯 `appsettings.json` 來配置 Kafka 連線:

```json
{
  "Kafka": {
    "BootstrapServers": "localhost:9092",
    "GroupId": "test-consumer-group",
    "Topic": "test-topic"
  }
}
```

## 建置與發佈

```bash
# 建置專案
dotnet build

# 發佈為單一檔案 (Windows x64)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

發佈後的檔案會在 `bin\Release\net10.0\win-x64\publish\` 目錄中。

## Windows 服務安裝

### 方式一: 使用提供的批次檔案

1. 以**系統管理員身分**執行 `install-service.bat` 安裝並啟動服務
2. 以**系統管理員身分**執行 `uninstall-service.bat` 停止並移除服務

### 方式二: 使用 sc 命令

```cmd
REM 安裝服務
sc create "KafkaConsumerService" binPath= "C:\path\to\KafkaConsumer.exe" start= auto

REM 啟動服務
sc start "KafkaConsumerService"

REM 停止服務
sc stop "KafkaConsumerService"

REM 刪除服務
sc delete "KafkaConsumerService"

REM 查看服務狀態
sc query "KafkaConsumerService"
```

## 日常使用

### 查看日誌
日誌檔案位於 `logs` 資料夾中，檔名格式為 `kafka-consumer-[日期].log`

### 管理服務
1. 開啟「服務」管理程式 (services.msc)
2. 尋找「Kafka Consumer Service」
3. 可以在此啟動、停止或設定服務

## 注意事項

- 安裝服務前請確保已建置或發佈專案
- 必須以系統管理員身分執行安裝/卸載腳本
- 服務安裝後會自動建立 logs 資料夾
- 修改 appsettings.json 後需要重新啟動服務
- 確保 Kafka 服務可連線，否則服務會持續重試連線
