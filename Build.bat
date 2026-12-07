@echo off
chcp 65001 >nul
echo ============================================================
echo  PeriGuard 一键编译与安装（无需安装 VS / .NET SDK）
echo ============================================================
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1" -CreateDesktopShortcut -EnableAutoStart -RunAfterBuild
echo.
pause
