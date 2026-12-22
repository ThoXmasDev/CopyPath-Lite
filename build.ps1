$ErrorActionPreference = 'Stop'
$compiler = "$env:windir/Microsoft.NET/Framework/v4.0.30319/csc.exe"
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force -Path dist | Out-Null
    & $compiler /nologo /target:winexe /optimize /out:dist/CopyPath.exe CopyPath.cs
    if ($LASTEXITCODE) { throw 'CopyPath compilation failed' }
    & $compiler /nologo /target:winexe /optimize /out:dist/Uninstall.exe /win32manifest:setup.manifest Uninstall.cs
    if ($LASTEXITCODE) { throw 'Uninstall compilation failed' }
    & $compiler /nologo /target:winexe /optimize /out:dist/CopyPath-Lite-Setup.exe /win32manifest:setup.manifest /resource:dist/CopyPath.exe,CopyPath.exe /resource:dist/Uninstall.exe,Uninstall.exe /resource:CopyPath.cs /resource:menus.txt /resource:LICENSE Setup.cs
    if ($LASTEXITCODE) { throw 'Setup compilation failed' }
} finally {
    Pop-Location
}
