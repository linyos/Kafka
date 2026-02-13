@echo off
chcp 65001 > nul
echo.
echo ================================================
echo    Kafka Web UI - 快速啟動腳本
echo ================================================
echo.

REM 檢查 Docker 是否在運行
docker ps > nul 2>&1
if errorlevel 1 (
    echo [錯誤] Docker 未運行，請先啟動 Docker Desktop
    pause
    exit /b 1
)

echo [1/3] 檢查 Kafka 容器狀態...
docker ps --filter "name=broker" --filter "status=running" | findstr broker > nul
if errorlevel 1 (
    echo [提示] Kafka 尚未運行，正在啟動...
    cd ..
    docker-compose up -d
    echo [等待] Kafka 啟動中... (10秒)
    timeout /t 10 /nobreak > nul
    cd KafkaWebUI
) else (
    echo [成功] Kafka 已在運行中
)

echo.
echo [2/3] 建置專案...
dotnet build --no-restore -v q

if errorlevel 1 (
    echo [錯誤] 建置失敗
    pause
    exit /b 1
)

echo [成功] 建置完成
echo.
echo [3/3] 啟動 Web UI...
echo.
echo ================================================
echo   Web UI 已啟動！
echo   HTTP:  http://localhost:5000
echo   HTTPS: https://localhost:5001
echo.
echo   按 Ctrl+C 停止服務
echo ================================================
echo.

dotnet run --no-build
