param([switch]$SmokeProbe,[switch]$NavProbe,[switch]$ScoreChordProbe,[switch]$CompileOnly,[switch]$ComposerChecks)

if (([int]$SmokeProbe.IsPresent + [int]$NavProbe.IsPresent + [int]$ScoreChordProbe.IsPresent) -gt 1) { throw 'Choose one probe.' }
if ($CompileOnly -and ($SmokeProbe -or $NavProbe -or $ScoreChordProbe)) { throw 'CompileOnly builds the normal app, not a probe.' }

$ErrorActionPreference = 'Stop'
$workspace = Split-Path -Parent $PSScriptRoot
$work = $PSScriptRoot
$vendor = Join-Path $workspace 'vendor'
$assets = Join-Path $workspace 'assets'
$compiler = 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe'
$pdfDlls = @(Get-ChildItem (Join-Path $vendor 'pdfprobe') -Filter '*.dll' |
    Where-Object { $_.Name -ne 'Tesseract.dll' } | ForEach-Object FullName)
$otherDlls = @(
    (Join-Path $vendor 'alphatabpkg\lib\netstandard2.0\AlphaTab.dll'),
    (Join-Path $vendor 'alphaskiapkg\lib\netstandard2.0\AlphaSkia.dll'),
    (Join-Path $vendor 'drawingcommonpkg\lib\net462\System.Drawing.Common.dll'),
    (Join-Path $vendor 'tesseractpkg\lib\net48\Tesseract.dll'),
    (Join-Path $vendor 'meltysynth\MeltySynth.Net48.dll')
)
$allDlls = @($pdfDlls) + @($otherDlls)
$references = @($allDlls | ForEach-Object { '/r:' + $_ })
Copy-Item -LiteralPath (Join-Path $vendor 'alphatabpkg\lib\netstandard2.0\AlphaTab.dll') -Destination (Join-Path $work 'AlphaTab.dll') -Force
$embeddedManaged = @($allDlls | ForEach-Object {
    '/resource:' + $_ + ',Embedded.' + [IO.Path]::GetFileName($_)
})
$ocrResources = @()
$ocrResources += ('/resource:' + (Join-Path $vendor 'tesseractpkg\x64\leptonica-1.82.0.dll') + ',Ocr.x64.leptonica-1.82.0.dll')
$ocrResources += ('/resource:' + (Join-Path $vendor 'tesseractpkg\x64\tesseract50.dll') + ',Ocr.x64.tesseract50.dll')
$ocrResources += ('/resource:' + (Join-Path $vendor 'tesseractpkg\x86\leptonica-1.82.0.dll') + ',Ocr.x86.leptonica-1.82.0.dll')
$ocrResources += ('/resource:' + (Join-Path $vendor 'tesseractpkg\x86\tesseract50.dll') + ',Ocr.x86.tesseract50.dll')
$ocrResources += ('/resource:' + (Join-Path $vendor 'tessdata\eng.traineddata') + ',Ocr.eng.traineddata')
$guideRoot = $workspace
$appGuideResources = @(
    '/resource:' + (Join-Path $guideRoot 'SpeakTab User Guide.txt') + ',SpeakTabHelp.user_guide'
    '/resource:' + (Join-Path $guideRoot 'Keyboard Shortcuts.txt') + ',SpeakTabHelp.keyboard_shortcuts'
    '/resource:' + (Join-Path $guideRoot 'docs/Braille Music Lessons.txt') + ',SpeakTabHelp.braille_music_course'
    '/resource:' + (Join-Path $guideRoot 'Release Notes.txt') + ',SpeakTabHelp.release_notes'
    '/resource:' + (Join-Path $guideRoot 'Feature Audit and Testing.txt') + ',SpeakTabHelp.feature_audit'
    '/resource:' + (Join-Path $guideRoot 'JAWS 2026 Hands-on Check.txt') + ',SpeakTabHelp.hands_on_checks'
    '/resource:' + (Join-Path $guideRoot 'Package Verification.txt') + ',SpeakTabHelp.package_verification'
    '/resource:' + (Join-Path $guideRoot 'Feature Walkthrough.txt') + ',SpeakTabHelp.feature_walkthrough'
)
$sources = @(
    'ScoreLookupCatalog.cs','ScoreLookupForm.cs','ComposerInstruments.cs','ComposerPercussion.cs','ComposerVocalTools.cs','ComposerEntrySession.cs', 'ComposerSequentialEntry.cs', 'ScoreComposerModel.cs', 'ScoreComposerExpression.cs', 'ScoreComposerXml.cs', 'ScoreComposerLanguage.cs','FrettedPhrases.cs','ComposerLanguageReference.cs', 'ScoreComposerDialogs.cs', 'ScoreComposerForm.cs', 'PracticeExchange.cs', 'ReadingWordExport.cs', 'ChatGptConversionHandoff.cs','WebsiteRepairContext.cs','ShortScoreReadings.cs','ContinuingTechniqueReading.cs', 'ScoreInformation.cs', 'ReaderSettingsMenu.cs', 'FullBeatContext.cs', 'GuitarProLyricWords.cs', 'StableScoreList.cs', 'PracticeNotesReview.cs', 'LocalStudyCatalog.cs', 'TeacherFollowthrough.cs', 'TeacherRhythmEvidence.cs', 'TeachingLibrary.cs', 'SongWorkspace.cs', 'TeacherProfile.cs', 'PracticeDrums.cs', 'TextualBraille.cs', 'SourceDownloadHelp.cs', 'TeacherCatalogSearch.cs', 'BrowserMusicDownload.cs', 'PdfRepairFidelity.cs','ComposerGuitarProExport.cs','RepairScoreFormats.cs','RepairConversation.cs','RepairSourceReferences.cs','ScoreWindowNavigation.cs','PdfWorkflow.cs','PdfRepairConnection.cs','PdfRepairValidation.cs','PdfDirectPassages.cs','PdfOctaveEncoding.cs','LocalRecognitionProgress.cs','PdfRepairScoreMerge.cs','VisualPdfRepair.cs','PdfRepairCheckpoint.cs','SavedPdfRepairs.cs', 'RecoveryHandoff.cs', 'UserGuideForm.cs', 'PianoStaffNavigation.cs', 'StaffNotation.cs', 'GradualPractice.cs', 'HandsOnFixes.cs', 'ContextHelp.cs', 'TutorialsForm.cs', 'PracticeLessonsForm.cs', 'CommandPaletteForm.cs', 'AppGuidance.cs', 'FeatureTestReportForm.cs', 'VoiceCommandMenus.cs', 'DirectReaderShortcuts.cs', 'LoopClearKeyInput.cs', 'OfflineVoiceCommands.cs', 'SpeakTabUpdates.cs', 'SavedReadingStore.cs', 'LiveLessonActions.cs', 'LessonReference.cs', 'LessonSourceSearch.cs', 'LiveLessonReading.cs', 'GuitarReferenceSearch.cs', 'TimeAndStrings.cs', 'LiveMicrophonePcmConverter.cs', 'LiveVoiceAudio.cs', 'LiveGuitarTeacher.cs', 'PracticeFeatures.cs', 'AutomaticSearch.cs', 'ImportRecoveryForm.cs', 'SearchSourcePolicy.cs', 'InAppRemediation.cs', 'RemediationForm.cs','RepairSavedFormat102.cs','RepairedMusic.cs','NativeMidiExport.cs','NativeMidiActions.cs', 'AssemblyInfo.cs', 'Program.cs', 'TabParser.cs', 'AudioPlayer.cs', 'GuitarPlayback.cs','ReaderPartMix.cs', 'MultiInstrumentPlayback.cs','ReaderAudioAndWebImport.cs','MidiScoreLoader.cs', 'PedalPlayback.cs', 'ScorePartChoiceForm.cs', 'ScorePartSelection.cs', 'PlaybackSettingsForm.cs', 'ClaudeAiClient.cs', 'GeminiAiClient.cs', 'NaturalVoice.cs', 'PracticeGuideForm.cs', 'MainChatPanel.cs', 'MusicReadingHelp.cs', 'VoiceNavigationForm.cs',
    'BeatChart.cs', 'VoiceChordNotes.cs', 'ChordFileLoader.cs', 'HarmonicaTabLoader.cs', 'HarmonicaTabImportForm.cs', 'PdfTextLoader.cs', 'PdfChordText.cs', 'PdfSourceNotes.cs', 'PdfTabGlyphs.cs', 'TabTextLayout.cs', 'WrittenTabTuning.cs', 'NumberedPdfTuning.cs', 'PdfDetailViews.cs', 'NylonGuitarPlayback.cs',
    'PdfOcrLoader.cs', 'GuitarProLoader.cs', 'GuitarProImportWorker.cs',
    'PdfImportWorker.cs', 'MuseScoreLoader.cs', 'MusicXmlLoader.cs','MusicXmlCorrection.cs','ComposerMusicXmlImport.cs','GuitarProMusicXmlExport.cs','FileMenu.cs',
    'WebTabClipboard.cs', 'TrackChoiceForm.cs', 'TabSearchForm.cs', 'TabSiteSearch.cs', 'TabVoiceSearch.cs', 'TabUsableResults.cs', 'SearchFailureCache.cs', 'SongImportCheck.cs', 'PasteSongTextForm.cs', 'SheetMusicReader.cs', 'SongSearchAi.cs', 'SongDownloads.cs', 'SongSearchDialogs.cs', 'PdfPickingLoader.cs', 'ReadingReview.cs', 'ReportEmail.cs', 'ChartQuestions.cs', 'WrittenPatterns.cs', 'ChatGptPlanClient.cs', 'ApiKeyAiClient.cs', 'ScoreChordOverlay.cs'
) | ForEach-Object { Join-Path $work $_ }
$sources += (Join-Path $work 'RepairNotes168.cs')
$sources += @('ReaderMenuSeparation168.cs','TeacherVoiceSetupDialog.cs') | ForEach-Object { Join-Path $work $_ }
$sources += @('ScoreComposerConversation.cs','ComposerHarmonics.cs','MusicalMarks.cs','ComposerLegato.cs','LocalChordWords.cs','NashvilleNumbers.cs','ReaderNashville.cs','BrailleMusicEntry.cs','BrailleCourse.cs','BrailleMusicForm.cs','BrailleMeasureRhythm.cs','PianoBrailleTranscription.cs') | ForEach-Object { Join-Path $work $_ }
$sources += (Join-Path $work 'SuppliedTextChart.cs')
$sources += (Join-Path $work 'MidiFootPedalControl.cs')
$sources += (Join-Path $work 'AppLocale.cs')
$sources += (Join-Path $work 'AudioChordAnalyzer.cs')
$sources += (Join-Path $work 'AudioChordResampler.cs')
$sources += (Join-Path $work 'AudioChordCqt.cs')
$sources += (Join-Path $work 'AudioChordOrt.cs')
$sources += (Join-Path $work 'AudioChordDecoder.cs')
$sources += (Join-Path $work 'AudioChordNames.cs')
$sources += (Join-Path $work 'AudioFileDecoder.cs')
$sources += (Join-Path $work 'AudioFilePlayback.cs')
$sources += (Join-Path $work 'AudioChordAnalysisForm.cs')
$sources += (Join-Path $work 'ItalianControls.cs')
$sources += (Join-Path $work 'ItalianMusicReadout.cs')
$sources += @('BrailleScoreViewer.cs','ReaderBraillePanel.cs','JawsBrailleSupport.cs') | ForEach-Object { Join-Path $work $_ }
$output = Join-Path $PSScriptRoot 'SpeakTab-1.0.exe'
$sources += @('WelcomeForm.cs','PianoPlayback.cs','EnhancedGuitarRenderer.cs') | ForEach-Object { Join-Path $work $_ }
$sources += @('FeatureTutorials.cs','ControlGuide.cs','ControlGuideSupplement.cs','ControlGuide77.cs','ControlGuide99.cs','TutorialContent76.cs') | ForEach-Object { Join-Path $work $_ }
if ($SmokeProbe) { $sources += (Join-Path $work 'ImportSmokeProbe.cs') }
if ($NavProbe) { $sources += (Join-Path $work 'NavSmoke.cs') }
if ($ScoreChordProbe) { $sources += (Join-Path $work 'ScoreChordProbe.cs') }
$target = if ($SmokeProbe -or $NavProbe -or $ScoreChordProbe) { '/target:exe' } else { '/target:winexe' }
$main = if ($SmokeProbe) { '/main:ImportSmokeProbe' } elseif ($NavProbe) { '/main:NavSmoke' } elseif ($ScoreChordProbe) { '/main:ScoreChordProbe' } else { '/main:AccessibleGuitarTabReader.Program' }
$compilerArguments87=@('/nologo',$target,$main,'/platform:anycpu','/optimize+',
 '/r:System.Windows.Forms.dll','/r:System.Drawing.dll','/r:System.dll','/r:C:\Windows\Microsoft.NET\assembly\GAC_MSIL\System.Speech\v4.0_4.0.0.0__31bf3856ad364e35\System.Speech.dll',
 '/r:System.Core.dll','/r:System.Xml.dll','/r:System.Net.Http.dll','/r:System.Security.dll','/r:System.Web.Extensions.dll','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll',
 '/r:C:\Windows\Microsoft.NET\Framework\v4.0.30319\netstandard.dll')+$references+$embeddedManaged+$ocrResources+$appGuideResources+@(
 ('/resource:'+(Join-Path $work 'jaws/SpeakTabBrailleMusic-2026.jsb')+',SpeakTab.JAWS.2026'),
 ('/resource:'+(Join-Path $work 'jaws/SpeakTabBrailleMusic-2027.jsb')+',SpeakTab.JAWS.2027'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.tsv')+',SpeakTab.Locale.it-IT'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.ui.tsv')+',SpeakTab.Locale.it-IT.ui'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.explain.tsv')+',SpeakTab.Locale.it-IT.explain'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.welcome.tsv')+',SpeakTab.Locale.it-IT.welcome'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.context.tsv')+',SpeakTab.Locale.it-IT.context'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.control-guide.tsv')+',SpeakTab.Locale.it-IT.control-guide'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.tutorials.tsv')+',SpeakTab.Locale.it-IT.tutorials'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.composer-reference.tsv')+',SpeakTab.Locale.it-IT.composer-reference'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.braille-course.tsv')+',SpeakTab.Locale.it-IT.braille-course'),
 ('/resource:'+(Join-Path $work 'locales/it-IT.practice.tsv')+',SpeakTab.Locale.it-IT.practice'),
 ('/resource:'+(Join-Path $assets 'Liblouis-3.39.0-win32.zip')+',LiblouisRuntime'),
 ('/resource:'+(Join-Path $assets 'LyricWords.gz')+',LyricWords.gz'),
 ('/resource:'+(Join-Path $assets 'GuitarSamples.bin')+',GuitarSamples'),
 ('/resource:'+(Join-Path $assets 'NylonGuitarSamples.bin')+',NylonGuitarSamples'),
 ('/resource:'+(Join-Path $assets 'PianoSamples.bin')+',PianoSamples'),
 ('/resource:'+(Join-Path $assets 'GeneralUser-GS.sf2')+',GeneralUserGS'),
 ('/resource:'+(Join-Path $assets 'Original-Practice-Chart.txt')+',DreamsPdfText'),
 ('/resource:'+(Join-Path $assets 'SoxrDecimate2.bin')+',SoxrDecimate2.bin'),
 ('/resource:'+(Join-Path $assets 'submission_chord_list.txt')+',submission_chord_list.txt'),
 ('/resource:'+(Join-Path $assets 'chordnet_0.gz')+',chordnet_0.gz'),
 ('/resource:'+(Join-Path $assets 'chordnet_1.gz')+',chordnet_1.gz'),
 ('/resource:'+(Join-Path $assets 'chordnet_2.gz')+',chordnet_2.gz'),
 ('/resource:'+(Join-Path $assets 'chordnet_3.gz')+',chordnet_3.gz'),
 ('/resource:'+(Join-Path $assets 'chordnet_4.gz')+',chordnet_4.gz'),
 ('/resource:'+(Join-Path $assets 'onnxruntime.dll.gz')+',onnxruntime.dll.gz'),
 ('/resource:'+(Join-Path $assets 'msvcp140.dll.gz')+',msvcp140.dll.gz'),
 ('/resource:'+(Join-Path $assets 'msvcp140_1.dll.gz')+',msvcp140_1.dll.gz'),
 ('/resource:'+(Join-Path $assets 'vcruntime140.dll.gz')+',vcruntime140.dll.gz'),
 ('/resource:'+(Join-Path $assets 'vcruntime140_1.dll.gz')+',vcruntime140_1.dll.gz'),
 ('/resource:'+(Join-Path $assets 'sndfile.dll.gz')+',sndfile.dll.gz'),
 ('/out:'+$output))+$sources
$responseFile87=Join-Path $work 'SpeakTab.compile.rsp'
[IO.File]::WriteAllLines($responseFile87,@($compilerArguments87|ForEach-Object {'"'+$_+'"'}),[Text.UTF8Encoding]::new($false))
& $compiler ('@'+$responseFile87)
if ($LASTEXITCODE -ne 0) { throw "Compiler exited with $LASTEXITCODE" }
Get-Item $output | Select-Object FullName,Length
if ($true) { Write-Output 'Application compiled. UI checks were deferred.'; return }


















