# Building SpeakTab

This guide explains how to build the Windows app and the Android beta from source. It is based on the build scripts in this repository. The `BUILD-AND-TEST-1.0.89.txt` file inside the [Windows source ZIP](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.89/SpeakTab-Source.zip) remains the release reference. If the two disagree, follow that file and please report the difference.

## Why you need the source ZIP

Git stores only the code. The large build inputs are published in the source ZIPs under Releases. These inputs include libraries, sound banks, the speech model, test fixtures and the help text that is built into the app. You cannot build from a plain clone of this repository yet.

The current workflow is:

1. Download and extract the source ZIP for the edition you are working on.
2. Make your change in this repository.
3. Copy the changed files into the matching places in the extracted folder.
4. Build and check in the extracted folder.

When you open a pull request, send only the files from this repository, never the ZIP's contents.

## Windows

### What you need

- **Windows 10 or 11.**
- **.NET Framework 4.8.** It is included with current Windows.
- **Windows PowerShell 5.1.** It is included with Windows.

You do not need Visual Studio, the .NET SDK or NuGet. The scripts call the C# compiler that ships with Windows, at `C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe`.

### C# 5 only

That built-in compiler supports **C# 5 and no later version**. Code that uses newer syntax will not compile. Examples are string interpolation (`$"..."`), the null-conditional operator (`?.`), `nameof`, expression-bodied members, pattern matching (`is Foo x`) and tuples. Use `String.Format`, explicit null checks and string literals instead.

### Folder layout

`Windows/src/Build.ps1` treats its parent folder as the workspace. It expects this layout, which the extracted source ZIP provides:

| Path in the workspace | Contents |
| --- | --- |
| `src/` | C# source and `Build.ps1`. Matches [`Windows/src`](Windows/src) here. |
| `Build.ps1`, `Check.ps1` | Build-then-check wrapper and the check runner. Match [`Windows/`](Windows) here. |
| `vendor/` | Third-party .NET libraries (see below). Not in Git. |
| `assets/` | Sound samples, soundfont, Liblouis runtime and word lists. Not in Git. |
| `SpeakTab User Guide.txt`, `Keyboard Shortcuts.txt`, `Release Notes.txt` and other `.txt` guides | Help text built into the app. Not in Git. |
| `docs/Braille Music Lessons.txt` | Braille course built into the app. Not in Git. |
| `CurrentReadingChecks116.json`, `OptionalFixtureChecks.json`, `PrivateDesktopLauncher.cs`, `fixtures/`, `Samples/` | Used by `Check.ps1`. Not in Git. |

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

From the extracted workspace folder:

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
| *(none)* | Runs the checks listed in `CurrentReadingChecks116.json`. |
| `-Probes Name1,Name2` | Runs only the named checks (file names without `.cs`). |
| `-MainGate` | Also runs `ReleaseGate` first. |
| `-IncludeFixtureChecks` | Adds the corpus checks in `OptionalFixtureChecks.json`. Set `SPEAKTAB_STAFF_FIXTURE` and `SPEAKTAB_COMPLETED_FIXTURE` to your local fixture copies first. |
| `-EvidenceRoot <folder>` | Where logs and results go. The default is `CheckOutput`. |
| `-Append` | Adds to the existing results file instead of starting over. |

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
