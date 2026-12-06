@echo off
rem Read-only: lists script lines that create or make convex MeshColliders, and writes meshcollider-code.txt.
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-ChildItem -LiteralPath 'Assets' -Recurse -File -Filter *.cs | Select-String -Pattern 'AddComponent<MeshCollider>|typeof\(MeshCollider\)|\.convex\s*=' | ForEach-Object { $_.Path + ':' + $_.LineNumber + ' :: ' + $_.Line.Trim() } | Set-Content -LiteralPath 'meshcollider-code.txt'"
