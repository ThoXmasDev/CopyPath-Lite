$ErrorActionPreference = 'Stop'
& "$PSScriptRoot/build.ps1"
$msi = [IO.Path]::GetFullPath("$PSScriptRoot/dist/CopyPath-Lite-Setup.msi")
$setup = Start-Process msiexec.exe -ArgumentList '/i', ('"' + $msi + '"') -Wait -PassThru
if ($setup.ExitCode -notin 0, 3010) { throw "Windows Installer returned $($setup.ExitCode)" }
