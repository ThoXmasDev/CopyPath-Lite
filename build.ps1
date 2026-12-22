$ErrorActionPreference = 'Stop'
$compiler = "$env:windir/Microsoft.NET/Framework/v4.0.30319/csc.exe"
$version = '1.1.0'
# Generate a new ProductCode for each release. The UpgradeCode stays in Product.wxs.
$productCode = '{B31A0361-8156-49DE-B4DB-E75F7CEBBF60}'

Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force -Path dist | Out-Null
    $wix = 'dist/wix314'
    if (!(Test-Path "$wix/light.exe")) {
        $zip = 'dist/wix314-binaries.zip'
        if (!(Test-Path $zip)) {
            Invoke-WebRequest -UseBasicParsing -Uri 'https://github.com/wixtoolset/wix3/releases/download/wix3141rtm/wix314-binaries.zip' -OutFile $zip
        }
        if ((Get-FileHash $zip).Hash -ne '6AC824E1642D6F7277D0ED7EA09411A508F6116BA6FAE0AA5F2C7DAA2FF43D31') {
            throw 'WiX archive SHA-256 mismatch'
        }
        Expand-Archive -LiteralPath $zip -DestinationPath $wix -Force
    }

    @"
using System.Reflection;
[assembly: AssemblyVersion("$version.0")]
static class Product { public const string Code = "$productCode"; }
"@ | Set-Content dist/Product.cs -Encoding ascii

    $info = Join-Path dist Product.cs
    & $compiler /nologo /target:winexe /optimize /out:dist/CopyPath.exe CopyPath.cs $info
    if ($LASTEXITCODE) { throw 'CopyPath compilation failed' }
    & $compiler /nologo /out:dist/MenuResources.exe MenuResources.cs
    if ($LASTEXITCODE) { throw 'Resource tool compilation failed' }
    & ./dist/MenuResources.exe
    if ($LASTEXITCODE) { throw 'Menu resource build failed' }
    & $compiler /nologo /target:winexe /optimize /out:dist/Uninstall.exe /win32manifest:setup.manifest Uninstall.cs $info
    if ($LASTEXITCODE) { throw 'Uninstall launcher compilation failed' }

    & "$wix/candle.exe" -nologo "-dVersion=$version" "-dProductCode=$productCode" -out dist/Product.wixobj Product.wxs
    if ($LASTEXITCODE) { throw 'WiX compilation failed' }
    & "$wix/light.exe" -nologo -out dist/CopyPath-Lite-Setup.msi dist/Product.wixobj
    if ($LASTEXITCODE) { throw 'MSI linking failed' }
} finally {
    Pop-Location
}
