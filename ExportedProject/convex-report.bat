@echo off
rem Read-only: runs convex-report.ps1 and writes convex-report.txt.
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0convex-report.ps1"
