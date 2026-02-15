@echo off
REM 此腳本需要以系統管理員身分執行

echo ========================================
echo Kafka Consumer 服務更新程式
echo ========================================
echo.

echo 步驟 1: 停止服務...
sc stop "KafkaConsumerService"
if %errorlevel% equ 0 (
    echo 服務已停止
) else (
    echo 警告: 服務可能已經停止或停止失敗
)

echo.
echo 步驟 2: 等待 3 秒讓服務完全停止...
timeout /t 3 >nul

echo.
echo 步驟 3: 編譯並發佈新版本...
dotnet publish -c Release -r win-x64 --self-contained false

if %errorlevel% neq 0 (
    echo.
    echo 錯誤: 編譯失敗！
    pause
    exit /b 1
)

echo.
echo 步驟 4: 啟動服務...
sc start "KafkaConsumerService"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo 服務更新成功並已重新啟動！
    echo ========================================
) else (
    echo.
    echo 警告: 服務啟動失敗！
    echo 請檢查 logs 資料夾查看錯誤訊息。
)

echo.
echo 日誌文件位置: 
echo   %~dp0bin\Release\net10.0\win-x64\publish\logs\
echo.
pause
