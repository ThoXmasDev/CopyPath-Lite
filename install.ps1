$ErrorActionPreference = 'Stop'
& "$PSScriptRoot/build.ps1"
$setup = Start-Process "$PSScriptRoot/dist/CopyPath-Lite-Setup.exe" -Wait -PassThru
if ($setup.ExitCode) { throw 'Installation failed' }
