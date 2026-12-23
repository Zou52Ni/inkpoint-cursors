@echo off
setlocal
set "lang=en"
if /I "%~1"=="zh-CN" set "lang=zh-CN"
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -ExecutionPolicy RemoteSigned -File "%~dp0Restore.ps1" -Language "%lang%"
if errorlevel 1 (
    pause
    exit /b 1
)
