$ErrorActionPreference = 'Stop'
$target = "$env:LOCALAPPDATA/Programs/ThoXmas.CopyPath"
$exe = [IO.Path]::GetFullPath("$target/CopyPath.exe")
$compiler = "$env:windir/Microsoft.NET/Framework/v4.0.30319/csc.exe"
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    & $compiler /nologo /target:winexe "/out:$exe" CopyPath.cs
    if ($LASTEXITCODE) { throw 'Compilation failed' }
    Copy-Item CopyPath.cs -Destination $target -Force
} finally {
    Pop-Location
}

function Register-CopyMenu($type, $verb, $label, $mode, $iconIndex) {
    $key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey(
        ("Software/Classes/$type/shell/ThoXmas.$verb").Replace('/', [char]92))
    $key.SetValue('', $label)
    $key.SetValue('Icon', [IO.Path]::Combine($env:SystemRoot, 'System32', 'shell32.dll') + ",$iconIndex")
    $key.SetValue('MultiSelectModel', 'Player')
    $token = if ($mode -eq 'here') { '%V' } else { '%1' }
    # The final delimiter protects drive roots from command-line quote escaping.
    $key.CreateSubKey('command').SetValue('', '"' + $exe + '" ' + $mode + ' "' + $token + '|"')
    $key.Close()
}

Register-CopyMenu '*' CopyPath '复制文件路径' path 54
Register-CopyMenu '*' CopyName '复制文件名' name 70
Register-CopyMenu Directory CopyPath '复制文件夹路径' path 3
Register-CopyMenu Directory CopyName '复制文件夹名' name 38
foreach ($type in '*', 'Directory') {
    Register-CopyMenu $type CopyParent '复制父目录路径' parent 45
}
Register-CopyMenu 'Directory/Background' CopyPath '复制此处路径' here 260
Write-Host 'CopyPath Lite 已安装到当前用户。'
