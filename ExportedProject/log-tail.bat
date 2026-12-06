@echo off
rem Read-only: copies the end of Unity's Editor.log and any shader errors into this folder.
cd /d "%~dp0"
echo Reading Unity log... this can take a minute.
powershell -NoProfile -ExecutionPolicy Bypass -Command "$log = Join-Path $env:LOCALAPPDATA 'Unity\Editor\Editor.log'; Get-Content -LiteralPath $log -Tail 1500 | Set-Content -LiteralPath 'unity-log-tail.txt'; Select-String -LiteralPath $log -Pattern 'Shader error|Shader warning in|Crash!!!|SIGSEGV' | Select-Object -First 300 | ForEach-Object { $_.Line } | Set-Content -LiteralPath 'unity-shader-errors.txt'"
echo Done. You can close this window.
pause
