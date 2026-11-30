param([switch]$CompileOnly,[switch]$ComposerChecks)
$ErrorActionPreference='Stop'
& (Join-Path $PSScriptRoot 'src/Build.ps1') -CompileOnly
if(!$CompileOnly){& (Join-Path $PSScriptRoot 'Check.ps1')}
$global:LASTEXITCODE=0
