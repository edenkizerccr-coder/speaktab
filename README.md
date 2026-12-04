# SpeakTab

SpeakTab is an accessible music reader and composer for Windows, with a separate Android beta. This repository contains browsable source code. GitHub also hosts the downloadable app files in **Releases**.

## Download the apps

- **Windows 1.0.92:** [Download the complete Windows ZIP](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.92/SpeakTab-Windows.zip). Extract it before opening `SpeakTab.exe`.
- **Android 15 or later:** [Download the main Android beta](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-0.6.12-beta5.apk).
- **Android 12–14:** [Download the compatibility beta](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab-0.6.12-beta4.apk).

The [SpeakTab website](https://speaktab.pages.dev/) explains the editions and links directly to their downloads. **Code** on GitHub is for developers; **Releases** holds the ready-to-use apps.

## Windows 1.0.92

Open a reading, then press **Ctrl+S** for **File > Save file**. Choose Text to save a reading you can reopen with **Ctrl+O**. The visible **My readings** menu entry has been removed. **Ctrl+Shift+F8** reports current playback speed; **Ctrl+Shift+L** opens one-measure loop settings with steady or automatic speed choices.

**Help > Keyboard commands** opens the keyboard reference directly with **Alt+H, then K**. **File > Edit as composition** uses **Ctrl+Alt+E** or **Alt+F, then E**.

Written questions can use a ChatGPT account, a Claude API key, or a Google AI Studio API key for Gemini; press **Ctrl+Alt+J** to choose. Score repair offers the same services. Optional MIDI pedal mapping opens with **Ctrl+Alt+F7**. The Italian interface preview is under **Settings > Interface language** (**Alt+S, then L**). Under **Settings > Reading > Note names** (**Alt+S, then R, then M**), anyone can choose Do/Re/Mi or C/D/E independently of the interface language.

## Help and keyboard commands

Download the current [Word manual](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.92/SpeakTab.User.Manual.docx) or [RTF manual](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.92/SpeakTab.User.Manual.rtf). The [Windows keyboard reference in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.92/SpeakTab.Windows.Keyboard.Shortcuts.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.92/SpeakTab.Windows.Keyboard.Shortcuts.rtf) lists the commands, one key and action per line.

For Android, use the [main beta Word guide](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab.Android.User.Guide.0.6.12-beta5.docx) or [RTF guide](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab.Android.User.Guide.0.6.12-beta5.rtf). [All releases and documents](https://github.com/edenkizerccr-coder/speaktab/releases) are listed by version.

## Source code and contributions

Original SpeakTab Windows and Android code is available under the [PolyForm Noncommercial License 1.0.0](LICENSE). People may use and change it for noncommercial purposes. Musicians may run the official apps in paid work under the separate [app-use permission](LICENSING.md). Windows code pull requests are welcome; Android code submissions are closed, though suggestions and problem reports are welcome. Third-party components and practice samples keep their own terms.

- [Browse Windows source](Windows/). Everything needed to build the Windows app is in this repository; see [BUILDING.md](BUILDING.md).
- [Browse Android source](Android/) or [download the complete main Android source package](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-Android-Source-0.6.12-beta5.zip).
- Android 12–14 has a [separate compatibility source package](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab-Android-Source-0.6.12-beta4.zip).

The Android source ZIPs include large build inputs that are not kept in Git. See [how to propose a Windows code change](CONTRIBUTING.md) or [report an issue or suggest an Android change](https://github.com/edenkizerccr-coder/speaktab/issues).
