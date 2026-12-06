@echo off
rem Searches the project's assets for references into scene (.unity) files
rem and writes the list to scene-refs.txt next to this file. It only reads files.
cd /d "%~dp0"
echo Searching assets for scene references... this can take a minute or two.
powershell -NoProfile -ExecutionPolicy Bypass -Command "$g = Get-ChildItem -LiteralPath 'Assets' -Recurse -Filter '*.unity.meta' | ForEach-Object { (Select-String -LiteralPath $_.FullName -Pattern 'guid: ([0-9a-f]{32})').Matches[0].Groups[1].Value }; $pat = $g -join '|'; $ext = '.prefab','.asset','.mat','.controller','.overrideController','.anim','.mask','.playable','.physicMaterial','.physicsMaterial2D','.renderTexture','.flare','.mixer','.lighting','.spriteatlas','.fontsettings','.guiskin','.cubemap'; $out = Get-ChildItem -LiteralPath 'Assets' -Recurse -File | Where-Object { $ext -contains $_.Extension } | Select-String -Pattern $pat -List | ForEach-Object { $_.Path + ' :: ' + $_.Line.Trim() }; ('SCENE GUIDS: ' + $pat) | Out-File -LiteralPath 'scene-refs.txt' -Encoding utf8; $out | Out-File -LiteralPath 'scene-refs.txt' -Append -Encoding utf8 -Width 2000"
echo.
echo Done. Results saved to scene-refs.txt. You can close this window.
pause
