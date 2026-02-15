@echo off
REM 此腳本需要以系統管理員身分執行

echo ========================================
echo Kafka Consumer Windows 服務卸載程式
echo ========================================
echo.

REM 檢查服務是否存在
sc query "KafkaConsumerService" >nul 2>&1
if %errorlevel% neq 0 (
    echo 服務不存在或已被刪除。
    pause
    exit /b 0
)

echo 正在停止服務...
sc stop "KafkaConsumerService"

if %errorlevel% equ 0 (
    echo 服務已停止
) else (
    echo 服務可能已經停止或停止失敗
)

echo.
echo 等待 3 秒...
timeout /t 3 >nul

echo 正在刪除服務...
sc delete "KafkaConsumerService"

if %errorlevel% equ 0 (
    echo.
    echo 服務已成功刪除！
) else (
    echo.
    echo 刪除服務失敗！
    echo 請確保以系統管理員身分執行此腳本。
)

echo.
echo ========================================
pause
