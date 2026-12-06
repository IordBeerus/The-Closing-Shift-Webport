@echo off
rem Read-only: lists which shader each material uses and writes shader-report.txt next to this file.
cd /d "%~dp0"
echo Building shader report... this can take a minute.
powershell -NoProfile -ExecutionPolicy Bypass -Command "$map=@{}; Get-ChildItem -LiteralPath 'Assets' -Recurse -Filter '*.shader.meta' | ForEach-Object { $g=(Select-String -LiteralPath $_.FullName -Pattern 'guid: ([0-9a-f]{32})').Matches[0].Groups[1].Value; $map[$g]=$_.Name -replace '\.meta$','' }; $rows = Get-ChildItem -LiteralPath 'Assets' -Recurse -Filter '*.mat' | ForEach-Object { $l = Select-String -LiteralPath $_.FullName -Pattern 'm_Shader: \{fileID: (-?\d+)(, guid: ([0-9a-f]{32}))?' | Select-Object -First 1; $fid=$l.Matches[0].Groups[1].Value; $g=$l.Matches[0].Groups[3].Value; if ($g -and $map.ContainsKey($g)) { $s=$map[$g] } elseif ($g -eq '0000000000000000f000000000000000') { $s='BUILTIN:'+$fid } elseif ($g) { $s='OTHER:'+$g+':'+$fid } else { $s='NONE' }; $s + ' | ' + $_.Name }; $rows | Out-File -LiteralPath 'shader-report.txt' -Encoding utf8 -Width 1000"
echo Done. Results saved to shader-report.txt. You can close this window.
pause
