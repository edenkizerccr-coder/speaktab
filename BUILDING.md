# Building SpeakTab

This guide explains how to build the Windows app and the Android beta from source.

## Windows

Everything needed to build and check the Windows app is in this repository. Clone it and build; you do not need a source ZIP.

### What you need

- **Windows 10 or 11.**
- **.NET Framework 4.8.** It is included with current Windows.
- **Windows PowerShell 5.1.** It is included with Windows.

You do not need Visual Studio, the .NET SDK or NuGet. The scripts call the C# compiler that ships with Windows, at `C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe`.

### C# 5 only

That built-in compiler supports **C# 5 and no later version**. Code that uses newer syntax will not compile. Examples are string interpolation (`$"..."`), the null-conditional operator (`?.`), `nameof`, expression-bodied members, pattern matching (`is Foo x`) and tuples. Use `String.Format`, explicit null checks and string literals instead.

### Folder layout

All paths below are inside [`Windows/`](Windows).

| Path | Contents |
| --- | --- |
| `src/` | C# source and `Build.ps1`, the compiler script. |
| `Build.ps1`, `Check.ps1` | Build-then-check wrapper and the check runner. |
| `vendor/` | Third-party .NET libraries (see below). |
| `assets/` | Piano and guitar samples, the GeneralUser GS soundfont, the Liblouis runtime, the lyric word list and local audio chord recognition resources. |
| `SpeakTab User Guide.txt`, `Keyboard Shortcuts.txt`, `Release Notes.txt` and the other `.txt` guides | Help text built into the app. These are the master copies of the in-app help. |
| `docs/Braille Music Lessons.txt` | Braille course built into the app. |
| `docs/SpeakTab User Manual.txt` and three other `.txt` guides in `docs/` | Text the checks compare against the app's help. |
| `licenses/` | Licenses and notices for the third-party libraries and sounds. |
| `CurrentReadingChecks116.json`, `OptionalFixtureChecks.json`, `PrivateDesktopLauncher.cs`, `fixtures/` | Used by `Check.ps1`. The checks also use the top-level [`Samples/`](Samples) folder. |

The [app download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.101/SpeakTab-Windows.zip) includes original practice samples, guides and `MusicRecognition/SoundFonts/Airfont_380_final.sf2`, an optional 263 MB soundfont that exceeds GitHub's 100 MB file limit. These package files are not needed to compile the app; copy their `MusicRecognition` folder beside your built `SpeakTab-1.0.exe` to try the packaged samples and soundfont.

Local printed-staff recognition is paused in Windows 1.0.101. The download does not include the Audiveris app, Java runtime or recognition data. Source code for that workflow remains in this repository for review.

Local audio chord analysis and its tests run in an x64 process with Microsoft's [Visual C++ v14 x64 Redistributable](https://aka.ms/vc14/vc_redist.x64.exe) installed. The build embeds the CPU edition of ONNX Runtime and the chord models. Windows Media Foundation supplies the installed system codecs. The [Windows User Guide](Windows/SpeakTab%20User%20Guide.txt) explains how to add the optional libsndfile decoder. Component versions and sources are in [Audio Attribution](Windows/licenses/AUDIO-ATTRIBUTION.txt).

### Third-party components

The build references or embeds the following:

- AlphaTab and AlphaSkia (score rendering and Guitar Pro support)
- System.Drawing.Common
- Tesseract 5 with Leptonica 1.82.0 and English trained data (OCR of printed music)
- MeltySynth with the GeneralUser GS soundfont (playback)
- Liblouis 3.39.0 (Braille)
- The PDF libraries in `vendor/pdfprobe`

Each component keeps its own license.

### Build the app

From the `Windows` folder:

```powershell
powershell -ExecutionPolicy Bypass -File .\src\Build.ps1
```

This produces `src\SpeakTab-1.0.exe`. The libraries, OCR data, help text and sounds are embedded in the executable, so this one file is the app. Build output is ignored by Git.

`-CompileOnly` gives the same result. Three other switches build a console test program instead of the app: `-SmokeProbe`, `-NavProbe` and `-ScoreChordProbe`. Use only one of them at a time.

### Adding a new source file

`Build.ps1` compiles a fixed list of files. **A new `.cs` file is silently left out until you add its name to the `$sources` list in `src/Build.ps1`.**

### Run the checks

The checks are the `*Probe.cs` programs in `src/`. Each is compiled against the built app and run on a private desktop, so it does not take over your screen. To build and then run the standard checks:

```powershell
powershell -ExecutionPolicy Bypass -File .\Build.ps1
```

To run the checks without rebuilding, call `Check.ps1` directly:

```powershell
powershell -ExecutionPolicy Bypass -File .\Check.ps1
```

| Option | Effect |
| --- | --- |
| *(none)* | Runs the 59 checks listed in `CurrentReadingChecks116.json`. |
| `-Probes Name1,Name2` | Runs only the named checks (file names without `.cs`). |
| `-MainGate` | Also runs `ReleaseGate` first. This is the 60-check gate used before a release. |
| `-IncludeFixtureChecks` | Adds the corpus checks in `OptionalFixtureChecks.json`. Set `SPEAKTAB_STAFF_FIXTURE` and `SPEAKTAB_COMPLETED_FIXTURE` to your local fixture copies first. |
| `-EvidenceRoot <folder>` | Where logs and results go. The default is `CheckOutput`. |
| `-Append` | Adds to the existing results file instead of starting over. |

Keep the path to your clone short, such as `C:\src\speaktab`. Some checks create deeply nested temporary files, and they fail with "The specified path, file name, or both are too long" in a deep folder.

Checking stops at the first failure and prints the end of that check's log. Each check's compile log and run log are saved in `CheckOutput`. Pass and fail results are saved to `CheckOutput\CheckResults87.json`.

### Things that surprise newcomers

- The C# namespace is `AccessibleGuitarTabReader`, an earlier name for the app.
- The program starts at `AccessibleGuitarTabReader.Program` in `Program.cs`.
- Several `src/` files are one-off diagnostics or generators that neither the build nor the standard checks use. Examples are `CreateSamples77.cs`, `GuitarPro102Diagnostic.cs` and `PdfCorpus65Audit.cs`.

## Android

Android code contributions are not being accepted. Use [issues](https://github.com/edenkizerccr-coder/speaktab/issues) for suggestions. These notes are for people who want to build it themselves.

### What you need

- **JDK 21**
- **Android SDK Platform 35** and **Android SDK Build Tools 35.0.0**
- **Python 3.11 or later**
- **Google's R8 9.5.28 compiler.** `build.py` downloads it and checks its SHA256 digest. For an offline build, supply your own copy with `--r8`.
- **The [Android source ZIP](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-Android-Source-0.6.12-beta5.zip)**, which provides `libs/`, `assets/`, `native-libs/` and `licenses/`.

### Build

Set `JAVA_HOME` and `ANDROID_HOME` (or `ANDROID_SDK_ROOT`), then run this from the extracted source folder:

```powershell
python build.py
```

You can supply paths instead of setting the environment variables. Use `--jdk`, `--sdk`, `--android-jar` and `--build-tools`.

The result is `out\SpeakTab-<version>-unsigned.apk`. It is unsigned, so sign it with `apksigner` from the Build Tools before installing it. The Java code is compiled with `--release 11`.

The Android 12–14 compatibility edition has its own source ZIP. Build it the same way from that package.
