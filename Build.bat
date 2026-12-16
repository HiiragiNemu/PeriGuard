@echo off
setlocal
title PeriGuard - Build and Install
echo ============================================================
echo  PeriGuard One-Click Build and Install (No VS / .NET SDK)
echo ============================================================
set "PS_CMD=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
where pwsh.exe >nul 2>&1 && set "PS_CMD=pwsh.exe"
"%PS_CMD%" -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1" -CreateDesktopShortcut -EnableAutoStart -RunAfterBuild
echo.
pause
