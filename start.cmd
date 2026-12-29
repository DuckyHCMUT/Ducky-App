@echo off
rem Starts the API and the UI together. Press Ctrl+C to stop both.
rem This wrapper runs the script without changing the PowerShell execution policy.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\start.ps1"
