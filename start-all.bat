@echo off
echo.
echo ================================================
echo    Kafka Complete System Startup Script
echo ================================================
echo    This script will start:
echo    1. Kafka (Docker)
echo    2. Consumer (Terminal Window)
echo    3. Web UI (Browser)
echo ================================================
echo.

REM Check Docker
docker ps > nul 2>&1
if errorlevel 1 (
    echo [ERROR] Docker is not running, please start Docker Desktop first
    pause
    exit /b 1
)

echo [Step 1/3] Starting Kafka
docker inspect broker > nul 2>&1
if errorlevel 1 (
    echo Starting Kafka containers
    docker-compose up -d
    echo Waiting for Kafka to start (15 seconds)
    timeout /t 15 /nobreak > nul
    echo Kafka started successfully!
) else (
    echo Kafka is already running
)
echo.

echo [Step 2/3] Starting Consumer window
start "Kafka Consumer" cmd /k "cd /d %~dp0KafkaConsumer && echo === Kafka Consumer === && dotnet run"
timeout /t 2 /nobreak > nul
echo Consumer started in new window
echo.

echo [Step 3/3] Starting Web UI
start "Kafka Web UI" cmd /k "cd /d %~dp0KafkaWebUI && echo === Kafka Web UI === && dotnet run"
timeout /t 5 /nobreak > nul
echo.

echo ================================================
echo   System startup complete!
echo.
echo   Consumer Window: View received messages
echo   Web UI: http://localhost:5000
echo.
echo   Opening browser to test sending messages
echo ================================================
echo.

REM Wait for services to start
timeout /t 3 /nobreak > nul

REM Auto open browser
start http://localhost:5000

echo Press any key to close this window (services will continue running)
pause > nul
