@echo off
chcp 65001 >nul
title LuckyChose 启动器

echo ===================================
echo     幸运智选 (LuckyChose) 启动脚本
echo ===================================
echo.

set "ROOT_DIR=%~dp0"

:: 1. 启动 Docker 基础设施
echo [1/4] 启动 Docker 容器（MySQL + Redis）...
docker info >nul 2>&1
if %errorlevel% neq 0 (
    echo [警告] Docker 引擎未运行！
    echo         请先启动 Docker Desktop，然后再运行此脚本。
    echo.
    echo         或者手动启动服务：
    echo           cd src\backend\LuckyChose.Api ^&^& dotnet run
    echo           cd src\admin ^&^& npx vite
    echo           cd src\mobile ^&^& npx vite
    echo.
    goto SKIP_DOCKER
)

docker compose up -d
if %errorlevel% neq 0 (
    echo [警告] Docker 启动异常，跳过 Docker 服务...
) else (
    echo [成功] MySQL + Redis 已启动
)
echo.
:SKIP_DOCKER

:: 2. 启动后端 API
echo [2/4] 启动后端 API（端口 5167）...
start "LuckyChose-Backend" cmd /c "cd /d "%ROOT_DIR%src\backend\LuckyChose.Api" && dotnet run"
echo [成功] 后端启动中，稍等约20秒...
echo.

:: 3. 启动 Admin 后台管理
echo [3/4] 启动 Admin 后台（端口 5174）...
start "LuckyChose-Admin" cmd /c "cd /d "%ROOT_DIR%src\admin" && npx --no-install vite"
if %errorlevel% neq 0 (
    start "LuckyChose-Admin" cmd /c "cd /d "%ROOT_DIR%src\admin" && npx vite"
)
echo [成功] Admin 已启动
echo.

:: 4. 启动 Mobile 移动端
echo [4/4] 启动 Mobile 移动端（端口 5173）...
start "LuckyChose-Mobile" cmd /c "cd /d "%ROOT_DIR%src\mobile" && npx --no-install vite"
if %errorlevel% neq 0 (
    start "LuckyChose-Mobile" cmd /c "cd /d "%ROOT_DIR%src\mobile" && npx vite"
)
echo [成功] Mobile 已启动
echo.

echo ===================================
echo         所有服务启动完成！
echo ===================================
echo.
echo  后端 API:    http://localhost:5167
echo  Swagger文档:  http://localhost:5167/swagger
echo  Admin后台:    http://localhost:5174
echo  Mobile端:    http://localhost:5173
echo.
echo  MySQL: localhost:3306
echo  Redis: localhost:6379
echo.
echo  按任意键关闭此窗口...
pause >nul
