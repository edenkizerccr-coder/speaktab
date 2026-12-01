param([string[]]$Probes=@(),[switch]$MainGate,[switch]$IncludeFixtureChecks,[switch]$Append,[string]$EvidenceRoot=(Join-Path $PSScriptRoot 'CheckOutput'))
$ErrorActionPreference='Stop'
if($Probes.Count -eq 0){$Probes=[string[]](Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'CurrentReadingChecks116.json')|ConvertFrom-Json)}
if($IncludeFixtureChecks){
 if(!(Test-Path -LiteralPath $env:SPEAKTAB_STAFF_FIXTURE) -or !(Test-Path -LiteralPath $env:SPEAKTAB_COMPLETED_FIXTURE)){throw 'Set SPEAKTAB_STAFF_FIXTURE and SPEAKTAB_COMPLETED_FIXTURE to your local fixture copies for optional corpus checks.'}
 $Probes+=@(Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'OptionalFixtureChecks.json')|ConvertFrom-Json)
}
New-Item -ItemType Directory -Path $EvidenceRoot -Force|Out-Null
$probeTemporaryRoot=Join-Path ([IO.Path]::GetTempPath()) ('ST87-'+[guid]::NewGuid().ToString('N').Substring(0,8))
New-Item -ItemType Directory -Path $probeTemporaryRoot -Force|Out-Null
$env:TEMP=$env:TMP=[IO.Path]::GetFullPath($probeTemporaryRoot)

$sourceWorkRoot=$PSScriptRoot
$probeRoot=Join-Path $sourceWorkRoot 'src'
$compiler='C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe'
$application=Join-Path $PSScriptRoot 'src/SpeakTab-1.0.exe'
$runner=Join-Path (Split-Path $application -Parent) ('IsolatedProbeRunner-'+[guid]::NewGuid().ToString('N')+'.exe')
$env:COMPOSER_TEST_OUTPUT=Join-Path $probeTemporaryRoot 'Checks'
$env:SCORE_LOOKUP_EVIDENCE=Join-Path $sourceWorkRoot 'fixtures/ScoreLookups'
$env:SPEAKTAB_SAMPLES=Join-Path (Split-Path $sourceWorkRoot -Parent) 'Samples'
New-Item -ItemType Directory -Path $env:COMPOSER_TEST_OUTPUT -Force|Out-Null
& $compiler /nologo /target:exe /r:System.Windows.Forms.dll /r:System.Core.dll ('/r:'+$application) ('/out:'+$runner) (Join-Path $probeRoot 'IsolatedProbeRunner.cs')
if($LASTEXITCODE -ne 0){throw 'Settings isolation helper compilation failed.'}
$launcher=Join-Path $PSScriptRoot 'PrivateDesktopLauncher.exe'
& $compiler /nologo /target:exe ('/out:'+$launcher) (Join-Path $PSScriptRoot 'PrivateDesktopLauncher.cs')
if($LASTEXITCODE -ne 0){throw 'Private desktop launcher compilation failed.'}
function Invoke-IsolatedCheck([string]$checkPath,[string]$logPath){
 # Native libraries may write informational lines to stderr. Capture them in the
 # probe log without letting Windows PowerShell promote that stream to an error;
 # the process exit code below remains the pass/fail authority.
 $priorErrorActionPreference=$ErrorActionPreference
 $ErrorActionPreference='Continue'
 try { & $launcher $runner $checkPath *> $logPath }
 finally { $ErrorActionPreference=$priorErrorActionPreference }
 if($LASTEXITCODE -ne 0){
  throw ('Private desktop check failed; no visible fallback: '+$logPath)
 }
}
$results=@()
if($Append -and (Test-Path -LiteralPath (Join-Path $EvidenceRoot 'CheckResults87.json'))){$results=@(Get-Content -Raw -LiteralPath (Join-Path $EvidenceRoot 'CheckResults87.json')|ConvertFrom-Json)}
$probeVendor=Join-Path $sourceWorkRoot 'vendor'
$probeDlls=@(Get-ChildItem (Join-Path $probeVendor 'pdfprobe') -Filter '*.dll'|Where-Object {$_.Name -ne 'Tesseract.dll'}|ForEach-Object FullName)
$probeDlls+=@((Join-Path $probeVendor 'alphatabpkg\lib\netstandard2.0\AlphaTab.dll'),(Join-Path $probeVendor 'alphaskiapkg\lib\netstandard2.0\AlphaSkia.dll'),(Join-Path $probeVendor 'drawingcommonpkg\lib\net462\System.Drawing.Common.dll'),(Join-Path $probeVendor 'tesseractpkg\lib\net48\Tesseract.dll'),(Join-Path $probeVendor 'meltysynth\MeltySynth.Net48.dll'))
$probeReferences=@($probeDlls|ForEach-Object {'/r:'+$_})

if($MainGate){$Probes=@('ReleaseGate')+$Probes}
Push-Location $PSScriptRoot
try {
foreach($probe in $Probes){
 $output=Join-Path (Split-Path $application -Parent) ($probe+'.exe')
 $probeSource=Join-Path $probeRoot ($probe+'.cs')
 $sources=@($probeSource,(Join-Path $probeRoot 'ReaderProbeSetup.cs'))
 if($probe -eq 'ReleaseGate'){$sources+=@('TestPaths.cs','RepairHandoffProbe.cs','CurrentIssuesProbe.cs','InAppRepairProbe.cs','MenuSearchProbe.cs','SearchRelevanceProbe.cs','LyricLineProbe.cs','PdfOcrProbe.cs','PdfFallbackProbe.cs','SparseScoreProbe.cs','MenusProbe.cs')|ForEach-Object {Join-Path $probeRoot $_}}
 & $compiler /nologo /target:exe ('/main:'+$probe) /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:C:\Windows\Microsoft.NET\assembly\GAC_MSIL\System.Speech\v4.0_4.0.0.0__31bf3856ad364e35\System.Speech.dll /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Xml.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:C:\Windows\Microsoft.NET\Framework\v4.0.30319\netstandard.dll @probeReferences ('/r:'+$application) ('/out:'+$output) $sources *> (Join-Path $EvidenceRoot ($probe+'-Compile.log'))
 if($LASTEXITCODE -ne 0){throw ('Could not compile '+$probe)}
 if($probe -in @('PdfCompletionProbe','PdfWaitAssemblyProbe','PdfDirectPassagesProbe','LocalRecognitionProgressProbe','PdfOctaveEncodingProbe')){
  Push-Location $PSScriptRoot
  try{Invoke-IsolatedCheck $output (Join-Path $EvidenceRoot ($probe+'.log'))}finally{Pop-Location}
 }elseif($probe -eq 'VisualPdfRepairProbe'){
  Push-Location $PSScriptRoot
  try{Invoke-IsolatedCheck $output (Join-Path $EvidenceRoot ($probe+'.log'))}finally{Pop-Location}
 }elseif($probe -in @('CurrentDocumentationProbe','UserGuideProbe','MenuOpeningKeysProbe','VoiceControlClarityProbe','VoiceHelpProbe')){
  Push-Location (Split-Path $probeRoot -Parent)
  try{Invoke-IsolatedCheck $output (Join-Path $EvidenceRoot ($probe+'.log'))}finally{Pop-Location}
 }else{Invoke-IsolatedCheck $output (Join-Path $EvidenceRoot ($probe+'.log'))}
 $exitCode=$LASTEXITCODE
 $results+=@{Name=$probe;Passed=($exitCode -eq 0);Exit=$exitCode;SHA256=(Get-FileHash -LiteralPath $application).Hash}
 $results|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $EvidenceRoot 'CheckResults87.json')
 if($exitCode -ne 0){Get-Content -LiteralPath (Join-Path $EvidenceRoot ($probe+'.log')) -Tail 15;throw ($probe+' failed')}
 Write-Output ($probe+' passed')
}












} finally { Pop-Location }
$global:LASTEXITCODE=0

