@echo off
chcp 65001 >nul
title LuckyChose 停止脚本

echo ===================================
echo     停止所有 LuckyChose 服务
echo ===================================
echo.

:: 关闭前端和后端窗口
echo 正在关闭服务窗口...
taskkill /fi "WINDOWTITLE eq LuckyChose-Backend*" /f >nul 2>&1 && echo [成功] 后端已关闭 || echo [提示] 后端未运行
taskkill /fi "WINDOWTITLE eq LuckyChose-Admin*" /f >nul 2>&1 && echo [成功] Admin 已关闭 || echo [提示] Admin 未运行
taskkill /fi "WINDOWTITLE eq LuckyChose-Mobile*" /f >nul 2>&1 && echo [成功] Mobile 已关闭 || echo [提示] Mobile 未运行
echo.

:: 停止 Docker 容器（保留数据）
echo 正在停止 Docker 容器（数据不会丢失）...
docker info >nul 2>&1
if %errorlevel% equ 0 (
    docker compose down
    echo [完成] Docker 容器已停止
) else (
    echo [提示] Docker Desktop 未运行，跳过
)
echo.

echo ===================================
echo     所有服务已停止
echo ===================================
echo   MySQL 和 Redis 数据已保留
echo   下次启动只需双击 start.bat
echo.
pause
