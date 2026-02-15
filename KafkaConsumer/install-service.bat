@echo off
REM 此腳本需要以系統管理員身分執行

echo ========================================
echo Kafka Consumer Windows 服務安裝程式
echo ========================================
echo.

REM 取得當前目錄
set "CURRENT_DIR=%~dp0"
set "EXE_PATH=%CURRENT_DIR%KafkaConsumer.exe"

REM 檢查 exe 檔案是否存在
if not exist "%EXE_PATH%" (
    echo 錯誤: 找不到 KafkaConsumer.exe
    echo 請確保腳本位於與 exe 相同的目錄中
    pause
    exit /b 1
)

echo 服務執行檔路徑: %EXE_PATH%
echo.

REM 檢查服務是否已存在
sc query "KafkaConsumerService" >nul 2>&1
if %errorlevel% equ 0 (
    echo 服務已存在，正在停止並刪除舊服務...
    sc stop "KafkaConsumerService"
    timeout /t 3 >nul
    sc delete "KafkaConsumerService"
    timeout /t 2 >nul
)

echo 正在建立 Windows 服務...
sc create "KafkaConsumerService" binPath= "%EXE_PATH%" start= auto DisplayName= "Kafka Consumer Service"

if %errorlevel% equ 0 (
    echo.
    echo 服務建立成功！
    echo.
    echo 正在啟動服務...
    sc start "KafkaConsumerService"

    if %errorlevel% equ 0 (
        echo.
        echo 服務已成功啟動！
        echo.
        echo 你可以使用以下指令管理服務:
        echo   啟動服務: sc start KafkaConsumerService
        echo   停止服務: sc stop KafkaConsumerService
        echo   查看狀態: sc query KafkaConsumerService
        echo   刪除服務: sc delete KafkaConsumerService
    ) else (
        echo.
        echo 服務建立成功，但啟動失敗。
        echo 請檢查 logs 資料夾中的日誌檔案以獲取更多資訊。
    )
) else (
    echo.
    echo 服務建立失敗！
    echo 請確保以系統管理員身分執行此腳本。
)

echo.
echo ========================================
pause
