@echo off
rem Read-only: finds which asset file owns each GUID listed in guid-list.txt and writes guid-lookup.txt.
cd /d "%~dp0"
echo Looking up GUIDs... this can take a minute.
powershell -NoProfile -ExecutionPolicy Bypass -Command "$g = Get-Content -LiteralPath 'guid-list.txt' | Where-Object { $_.Trim() -ne '' } | ForEach-Object { $_.Trim() }; $pat = 'guid: (' + ($g -join '|') + ')'; Get-ChildItem -LiteralPath 'Assets' -Recurse -File -Filter '*.meta' | Select-String -Pattern $pat -List | ForEach-Object { $_.Matches[0].Groups[1].Value + ' = ' + ($_.Path -replace '\.meta$','') } | Set-Content -LiteralPath 'guid-lookup.txt'"
echo Done. You can close this window.
