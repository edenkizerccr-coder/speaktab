# SpeakTab

SpeakTab is an accessible music reader and composer for Windows, with a separate Android beta. This repository contains browsable source code. GitHub also hosts the downloadable app files in **Releases**.

## Download the apps

- **Windows 1.0.102:** [Download the complete Windows ZIP](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows.zip). Extract it before opening `SpeakTab.exe`.
- **Android 15 or later:** [Download the main Android beta](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-0.6.12-beta5.apk).
- **Android 12–14:** [Download the compatibility beta](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab-0.6.12-beta4.apk).

The [SpeakTab website](https://speaktab.pages.dev/) explains the editions and links directly to their downloads. **Code** on GitHub is for developers; **Releases** holds the ready-to-use apps.

## Windows 1.0.102

In the Reader, press **Ctrl+O** to open a full recording up to 30 minutes long. SpeakTab estimates the chords, key and tempo locally. Press **Ctrl+P** to play the original audio from the beginning of the file or active practice loop. **F12** toggles spoken chord changes. A separate vocal or instrument track is optional.

Press **Ctrl+2** for Notes and chords, then use **Left Arrow** or **Right Arrow** to move between positions with music or words. When a chord change and written notes share a position, you land on a note. Press **Down Arrow** through the note rows to read the chord underneath. **Alt+Left** and **Alt+Right** jump between chord changes. Empty beats have no row. Written rests, tied durations and lyric-only positions keep their place in the music. **Ctrl+Page Up** and **Ctrl+Page Down** move by measure using the original numbers. The Reader names the first chord and each change. A chord held over more beats or measures is spoken once. Timed words appear when they begin, or a lyric line appears once when only line timing is available. **Alt+Shift+C** requests the current chord, including any uncertainty. **Alt+N, then R** opens the latest playback status. **Ctrl+S** saves the chords and timed words together.

Gianluca Apollaro contributed local audio chord analysis. The Windows user manual covers supported audio formats and the optional decoder.

Choose **English** or **Italiano** through **Settings > Interface language** (**Alt+S, then L**) and restart SpeakTab. The same Windows ZIP contains both interfaces. Menus, controls, status messages, Welcome pages, in-app help and guided tutorials follow the selected language; matching Word and RTF manuals are available below. The fixed Voice control commands and Composer's typed music syntax remain English and must be spoken or typed exactly as shown. Music titles, lyrics and chord symbols supplied by a file stay as written. Local printed-staff recognition is paused in this release; opening a supported score with **Ctrl+O**, PDF text reading and optional AI repair remain available.

In **Find song tabs and chord charts** (**F2**), checked music downloads use the music title first in the filename. **Playback > Stop** (**Ctrl+Shift+P** or **Alt+P, then S**) returns focus to the selected Reader beat. Imported nylon guitar parts can play with the included classical guitar recordings when automatic sounds are selected; choose the Reader sound with **Alt+S, then P, then R**.

Open a reading, then press **Ctrl+S** for **File > Save file**. Choose Text to save a reading you can reopen with **Ctrl+O**. The visible **My readings** menu entry has been removed. **Ctrl+Shift+F8** reports current playback speed; **Ctrl+Shift+L** opens one-measure loop settings with steady or automatic speed choices.

**Help > Keyboard commands** opens the keyboard reference directly with **Alt+H, then K**. **File > Edit as composition** uses **Ctrl+Alt+E** or **Alt+F, then E**.

In Keyboard commands, click a topic once to read its commands; Arrow keys browse the topic list and Enter opens the selected topic. **Ctrl+Alt+Page Up** and **Ctrl+Alt+Page Down** move to the previous or next written note or rest on the selected piano staff, and existing custom assignments for these actions continue to work. Composer **File > Save project** displays **Ctrl+S**.

Written questions can use a ChatGPT account, a Claude API key, or a Google AI Studio API key for Gemini; press **Ctrl+Alt+J** to choose. Score repair offers the same services. Optional MIDI pedal mapping opens with **Ctrl+Alt+F7**. Under **Settings > Reading > Note names** (**Alt+S, then R, then M**), anyone can choose Do/Re/Mi or C/D/E independently of the interface language.

## Help and keyboard commands

The Windows 1.0.102 documents are direct Word and RTF downloads:

| Document | English Word | English RTF | Italiano Word | Italiano RTF |
| --- | --- | --- | --- | --- |
| User manual | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-User-Manual-1.0.102.docx) | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-User-Manual-1.0.102.rtf) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Manuale-Windows-Italiano-1.0.102.docx) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Manuale-Windows-Italiano-1.0.102.rtf) |
| Keyboard reference | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-Keyboard-Shortcuts-1.0.102.docx) | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-Keyboard-Shortcuts-1.0.102.rtf) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Scorciatoie-Windows-Italiano-1.0.102.docx) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Scorciatoie-Windows-Italiano-1.0.102.rtf) |
| Guided tutorials | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-Guided-Tutorials-1.0.102.docx) | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-Guided-Tutorials-1.0.102.rtf) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Tutorial-Windows-Italiano-1.0.102.docx) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Tutorial-Windows-Italiano-1.0.102.rtf) |
| Braille music lessons | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-Braille-Music-Lessons-1.0.102.docx) | [Download](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Windows-Braille-Music-Lessons-1.0.102.rtf) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Lezioni-Musica-Braille-Italiano-1.0.102.docx) | [Scarica](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.102/SpeakTab-Lezioni-Musica-Braille-Italiano-1.0.102.rtf) |

For Android 15 or later, use the main beta5 [Word guide](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.User.Guide.0.6.12-beta5-2026-12-04.docx), [RTF guide](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.User.Guide.0.6.12-beta5-2026-12-04.rtf), [Word keyboard reference](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.Keyboard.Shortcuts.0.6.12-beta5-2026-12-04.docx), or [RTF keyboard reference](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.Keyboard.Shortcuts.0.6.12-beta5-2026-12-04.rtf).

For Android 12–14, use the compatibility beta4 [Word guide](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.User.Guide.0.6.12-beta4-2026-12-04.docx), [RTF guide](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.User.Guide.0.6.12-beta4-2026-12-04.rtf), [Word keyboard reference](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.Keyboard.Shortcuts.0.6.12-beta4-2026-12-04.docx), or [RTF keyboard reference](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.93/SpeakTab.Android.Keyboard.Shortcuts.0.6.12-beta4-2026-12-04.rtf). [All releases and documents](https://github.com/edenkizerccr-coder/speaktab/releases) are listed by version.

## Source code and contributions

Original SpeakTab Windows and Android code is available under the [PolyForm Noncommercial License 1.0.0](LICENSE). People may use and change it for noncommercial purposes. Musicians may run the official apps in paid work under the separate [app-use permission](LICENSING.md). Windows code pull requests are welcome; Android code submissions are closed, though suggestions and problem reports are welcome. Third-party components and practice samples keep their own terms.

- [Browse Windows source](Windows/). Everything needed to build the Windows app is in this repository; see [BUILDING.md](BUILDING.md).
- [Browse Android source](Android/) or [download the complete main Android source package](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-Android-Source-0.6.12-beta5.zip).
- Android 12–14 has a [separate compatibility source package](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab-Android-Source-0.6.12-beta4.zip).

The Android source ZIPs include large build inputs that are not kept in Git. See [how to propose a Windows code change](CONTRIBUTING.md) or [report an issue or suggest an Android change](https://github.com/edenkizerccr-coder/speaktab/issues).
