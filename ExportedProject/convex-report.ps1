# Read-only: lists every convex MeshCollider in scenes/prefabs with its mesh's internal name.
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root
$idx = @{}
Get-ChildItem -LiteralPath 'Assets' -Recurse -File -Filter *.meta | ForEach-Object {
  $l = Select-String -LiteralPath $_.FullName -Pattern '^guid: (\w+)' -List
  if ($l) { $idx[$l.Matches[0].Groups[1].Value] = $_.FullName.Substring(0, $_.FullName.Length - 5) }
}
$out = New-Object System.Collections.Generic.List[string]
Get-ChildItem -LiteralPath 'Assets' -Recurse -File -Include *.unity,*.prefab | ForEach-Object {
  $file = $_.FullName
  $text = [System.IO.File]::ReadAllText($file)
  foreach ($doc in ($text -split "`n--- ")) {
    if ($doc.StartsWith('!u!64 ') -and $doc -match "`n  m_Convex: 1") {
      $hdr = ($doc -split "`n")[0].Trim()
      $mesh = '(none)'; $name = '?'
      if ($doc -match 'm_Mesh: \{fileID: (-?\d+), guid: (\w+)') {
        $g = $Matches[2]
        if ($idx.ContainsKey($g)) {
          $mesh = $idx[$g].Substring($root.Length + 1)
          $n = Select-String -LiteralPath $idx[$g] -Pattern '^  m_Name: (.*)' -List
          if ($n) { $name = $n.Matches[0].Groups[1].Value.Trim() }
        } else { $mesh = 'guid ' + $g }
      } elseif ($doc -match 'm_Mesh: \{fileID: (-?\d+)\}') { $mesh = 'local ' + $Matches[1] }
      $out.Add($file.Substring($root.Length + 1) + ' | ' + $hdr + ' | ' + $mesh + ' | name=' + $name)
    }
  }
}
$out | Set-Content -LiteralPath 'convex-report.txt'
