# Windows source

This folder contains the C# source for the released Windows 1.0.89 app. `src/Build.ps1` is the compiler script. The complete [Windows source ZIP](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.89/SpeakTab-Source.zip) provides the large assets, libraries, embedded help and other build inputs that Git does not store.

To build the released version, download and extract that source ZIP, then run `Build.ps1` inside its `SpeakTab Source Handoff` folder. To build a change from this repository, copy the changed files from this folder into the matching places in the extracted handoff, then run its `Build.ps1`. The full ZIP's `BUILD-AND-TEST-1.0.89.txt` gives the build and test commands.

The ready-to-use app is the [complete Windows ZIP](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.89/SpeakTab-Windows.zip). The source folder is for editing code, not for running the app.

Original SpeakTab code is available for noncommercial use under the [PolyForm Noncommercial License 1.0.0](../LICENSE). See [the app-use permission](../LICENSING.md) for paid musical work. Windows code changes may be proposed through [pull requests](../CONTRIBUTING.md).
