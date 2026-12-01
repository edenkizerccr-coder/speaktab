param([string]$CompilerPath)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$vendor = Split-Path -Parent $here
if ([string]::IsNullOrWhiteSpace($CompilerPath)) {
    $CompilerPath = Join-Path $here '..\..\..\Downloads\Compiler480\tasks\net472\csc.exe'
}
$CompilerPath = [IO.Path]::GetFullPath($CompilerPath)
if (!(Test-Path -LiteralPath $CompilerPath)) {
    throw 'A Roslyn C# compiler for .NET Framework is required. Pass -CompilerPath to the local csc.exe.'
}
$source = @(Get-ChildItem -LiteralPath (Join-Path $here 'src') -Filter '*.cs' -File | ForEach-Object FullName)
$source += (Join-Path $here 'NetFrameworkMathF.cs')
$source += (Join-Path $here 'NetFrameworkArrayRenderer.cs')
$refs = @('System.Memory.dll','System.Buffers.dll','System.Numerics.Vectors.dll','System.Runtime.CompilerServices.Unsafe.dll') |
    ForEach-Object { '/r:' + (Join-Path $vendor ('pdfprobe\' + $_)) }
$output = Join-Path $here 'MeltySynth.Net48.dll'
& $CompilerPath /nologo /target:library /langversion:latest /nullable:enable /nowarn:8618,8602,8604 `
    ('/out:' + $output) @refs @source
if ($LASTEXITCODE -ne 0) { throw 'MeltySynth compatibility build failed.' }
Get-FileHash -LiteralPath $output -Algorithm SHA256 | Select-Object Path,Hash
