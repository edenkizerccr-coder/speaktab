# SpeakTab

SpeakTab lets you read Guitar Pro files, plain-text tablature, chord charts and scores with a keyboard, screen reader or Braille display. Follow a part by beat or measure and play a passage. Android exports a readable text file. The Composer lets you write and edit music.

In SpeakTab for Windows 1.0.88, press Ctrl+O in the Reader or Composer to open your music. You can also choose File > Open (Alt+F, then O). The file list opens on All files, so you can open a Guitar Pro tab, another score, a PDF, a scan, a saved reading or an editable SpeakTab project without changing the file type.

For a chord chart or score, choose **Settings > Reading > Nashville numbers** (**Alt+S, then R, then N**) to add number chords beside the printed names. Use the written major key when the score supplies one, or choose a major tonic. In a structured score, **Ctrl+Alt+Y** reads the selected measure's supplied chords and lyrics in beat order; **Alt+N, then Y** opens the same view. For a supplied `.txt` chart with printed Nashville numbers and lyrics, open it with **Ctrl+O**, press **Ctrl+1** for the original text, move the text cursor with Up Arrow or Down Arrow, then press **Ctrl+Alt+Y** to read the printed number-and-lyric line at or after the cursor. SpeakTab does not turn those source lines into invented measures or beats. To paste a plain-text number chart, press **Ctrl+N**, paste the chart, then press **Ctrl+Enter** to open it as read-only practice bars; numbers alone do not establish played pitches, fingering or exact beat timing. In Composer, choose a Nashville major tonic in Score settings before entering a number chord, then preview the resolved chord and notes before accepting.

Open a supplied lyrics-only text file with **Ctrl+O**; **Ctrl+1** returns to its complete read-only words without inventing chords or measures. A chord chart with inferred practice timing shows each printed chord once in **Ctrl+Alt+Y**; later inferred beats no longer tell you to hold a chord when the source did not specify its duration. For a selectable chord-and-lyric PDF, open it with **Ctrl+O** and choose **Alt+T** for local text reading; verify inferred practice timing against the original. For a PDF or image that needs interpretation, use **Alt+F, then 9, then R** for Repair with AI. The same repair workflow identifies staff notation, TAB, letter chords, Nashville numbers, lyrics and mixed pages and reports missing or uncertain material. Press **F4** to connect ChatGPT if needed; review the resulting reading against the source. If you ask for chords to accompany lyrics alone, SpeakTab labels them as suggestions, not printed harmony.

In the Windows Reader, choose **File > Save reading** (**Ctrl+S**, or **Alt+F, then S**). To take the written description of a score to a compatible Braille device, choose **Textual Braille (.brf)**. SpeakTab saves the description in Unified English Braille (UEB). You can use contracted or uncontracted Braille. The same dialog also offers Text, Word, Markdown and HTML.

To explore experimental music Braille for a supported MusicXML score, open the original score with **Ctrl+O**, then choose **Navigate > Braille music panel** (**Alt+Shift+B**, or **Alt+N, then 5**).

[Source code for developers](#for-developers)

## Current downloads

### Windows 1.0.88

In Composer Enter notes, F11 reports the selected hand, place, pitch and written Duration without moving focus. After choosing a note or chord, press Enter once to add it. When a selector's list is open, Enter first chooses its item; a second Enter adds the note. Review before adding remains optional, and Ctrl+Alt+G opens Applied score reading. Guided tutorials and practice reading have clearer lesson controls. The Braille music reading course lets you read a selected lesson or start checked practice separately. Help, Navigate and File menus are easier to follow, with Shift+F11 for Latest message, Ctrl+Alt+E for Edit as composition, Ctrl+Shift+Up Arrow and Ctrl+Shift+Down Arrow for beat movement across staves, and Alt+W to return to an open Composer. Ctrl+K now shows current menu and direct or customized keys; Composer File Save as shows Ctrl+Shift+S, and File Exit closes Composer. The website places Composing before Contact. The Windows manual remains a work in progress, with direct Word and RTF downloads.

- [Complete Windows ZIP](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab-Windows.zip)
- [Windows user manual in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.User.Manual.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.User.Manual.rtf)
- [Windows keyboard shortcuts in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Windows.Keyboard.Shortcuts.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Windows.Keyboard.Shortcuts.rtf)

#### Optional Windows guides and courses

- [Windows Quick Start in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Quick.Start.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Quick.Start.rtf)
- [Guided tutorials in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Guided.Tutorials.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Guided.Tutorials.rtf)
- [Composition lessons in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Composition.Lessons.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Composition.Lessons.rtf)
- [Introductory Braille music lessons in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Braille.Music.Lessons.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Braille.Music.Lessons.rtf)
- [Practice scores for the guided tutorials (ZIP)](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab-Samples.zip)

**Updating from Windows 1.0.67 or earlier:** Download the complete ZIP, extract it to a new folder, and open SpeakTab.exe there. Keep the previous folder until you have found your personal Saved Readings and My Music. The older update checker cannot find the new public 1.x tag. From 1.0.68 onward, use Help > Check for updates for future releases. Settings > Saved readings > Choose saved readings folder (Alt+S, then S, then F) can point to an existing folder.

**Already using Windows 1.0.68 or later?** Help > Check for updates (Alt+H, then E) can find 1.0.88 and verify the complete ZIP before installation. Save your work first.

### SpeakTab Android 0.6.12 beta 5 for Android 15 or later

- [Main Android beta installer](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-0.6.12-beta5.apk)
- [Android user guide in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab.Android.User.Guide.0.6.12-beta5.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab.Android.User.Guide.0.6.12-beta5.rtf)
- [Android keyboard reference in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab.Android.Keystrokes.0.6.12-beta5.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab.Android.Keystrokes.0.6.12-beta5.rtf)
- [Android practice scores for the tutorials (ZIP)](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-Android-Practice-Files.zip)

This main beta runs on Android 15 or later and updates an existing main installation in place. For a genuine PDF-recovered text chord chart, Reading recognizes printed letter chords and Nashville numbers without inventing notes or timing. From Reading, press F3 and Enter on **Music details and files**, then F3 and Enter on **Nashville numbers**; choose a major tonic for letter-chord conversion. Control+Z then Control+N or Control+Z then Control+P finds a recognized chord change. Printed numbers and the original chart remain available.

For MusicXML and compressed MusicXML, the Reader now preserves an explicitly written note name when it matches the decoded note's part, measure, beat, staff and sounding pitch. It announces the written key signature, including changes, without guessing major or minor mode, and reads standard metronome marks as tempo text. Open the score in Reading with **Control+O**; use the existing beat and measure navigation to inspect it. Unmatched or ambiguous notes retain the decoded spelling.

Open a supplied `.txt` number chart in Reading with **Control+O**. Lines of printed number changes followed by lyrics in parentheses are recognized as chord positions while retaining the original lyric line. When the chart omits measures, beats or durations, SpeakTab does not infer them. To ask ChatGPT about the open chart, press **Control+Q**, type the question, then press **Enter** on **Send**. The request includes the supplied chart and tells ChatGPT to report missing key or timing without inventing it.

The existing Nashville Composer controls remain: press F3 and Enter on **Nashville major tonic**, choose a key center and accept with Control+Enter. Outside a text field, Control+D opens **Describe music** for a number chord; Control+Enter previews and accepts the reviewed notes. MusicXML exports the accepted notes, not the number phrase as a printed symbol.

### Android 0.6.12 compatibility beta 4 for Android 12 through 14

- [Compatibility installer](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab-0.6.12-beta4.apk)
- [Compatibility guide in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab.Android.User.Guide.0.6.12-beta4.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab.Android.User.Guide.0.6.12-beta4.rtf)
- [Compatibility keystrokes in Word](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab.Android.Keystrokes.0.6.12-beta4.docx) and [RTF](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab.Android.Keystrokes.0.6.12-beta4.rtf)

This compatibility beta has the same repaired-chart Nashville Reader behavior and Composer controls. It updates an existing Android 12–14 compatibility installation in place. Physical-device testing on Android 12–14 and BrailleSense 6 remains pending.

### Voice commands for Windows and Android

The voice reference explains how to start listening and which phrases SpeakTab recognises on each platform. [Download the Word reference](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Voice.Commands.docx) or [download the RTF reference](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab.Voice.Commands.rtf).

## For developers

Download the source for the edition you want to build. Each ZIP includes build instructions.

- [Windows 1.0.88 source code (ZIP)](https://github.com/edenkizerccr-coder/speaktab/releases/download/v1.0.88/SpeakTab-Source.zip)
- [Android 15 or later, 0.6.12 beta 5 source code (ZIP)](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-v0.6.12-beta5/SpeakTab-Android-Source-0.6.12-beta5.zip)
- [Android 12–14, 0.6.12 compatibility beta 4 source code (ZIP)](https://github.com/edenkizerccr-coder/speaktab/releases/download/android-compat-v0.6.12-beta4/SpeakTab-Android-Source-0.6.12-beta4.zip)

## Start reading on Windows

Press **Ctrl+O** to open a score and **Ctrl+2** to return focus to its notes and chords. Left and Right Arrow move by written position, including fractional beats and rests; **Ctrl+Page Up** and **Ctrl+Page Down** move by measure. **Tab** opens full Beat attributes; **Shift+Tab** returns to the score. **F11** reports your location without moving, and **Ctrl+3** focuses the current explanation. **Ctrl+P** starts, pauses or resumes playback, and **Ctrl+Shift+P** stops. Settings > Playback and practice > Follow playback (**Alt+S, then P, then F**) tracks the written score by beat and Braille by measure. The Windows manual explains each control and keyboard route in task order.

For a singer or player following harmony in a structured score, **Ctrl+Alt+Y** opens a read-only view of the selected measure's supplied chord changes and lyrics. It labels each beat and says when a measure has no printed chord or lyric. In a supplied text number chart, the same command reads the printed number-and-lyric line at or after the text cursor; it does not assign the line a measure or beat. Nashville numbers appear beside source chord names when enabled. A missing or minor written key needs a major tonic chosen with **Alt+S, then R, then N**.

For supported MusicXML percussion, **Ctrl+Shift+I** opens Score information with the supplied meter, played instrument names, written tempo or its absence, possible right/left text to inspect or the absence of readable right/left labels, and available tuplet, playing-mark and repeat information. The beat reading keeps the actual written hits and markings. SpeakTab does not invent a sticking pattern or change a source meter.

ChatGPT-assisted PDF and existing-score repair requests now identify every actual part, including mixed drum and pitched parts, before conversion. They check written meter, tempo, rhythms, voices, tuplets, marks and repeats, then explicit percussion R/L labels and played sounds, fretted strings and tuning, keyboard voices and pedal, or vocal lyric alignment where relevant. Uncertain details are reported by page, measure, part and feature for review against the original instead of being guessed. To open a PDF, press **Ctrl+O**. In PDF choices, **Alt+A** opens in-app repair and **Alt+W** prepares the website prompts. **Alt+C** opens the ChatGPT menu. From the Reader, **Ctrl+Shift+R** opens the website prompt tool directly. For an existing score, use **Ctrl+O**, then **File > PDF and score repair > Repair with AI** (**Alt+F, then 9, then R**). Recovery is not guaranteed.

**F1** explains the focused control. **Ctrl+Alt+P** opens Find a command, and **Ctrl+Shift+U** opens the in-app User guide. Help > Keyboard > Complete keyboard reference opens with **Alt+H, then K, then C**. **Ctrl+Shift+H** opens 41 read-only Guided tutorials; a separate button opens 20 checked practice exercises. **Alt+H, then 8** opens the introductory Braille music course with 22 read-only lessons and 23 checked entry exercises. Optional shortcut customization belongs in **Settings > Keyboard** (**Alt+S, then K, then M**).

## Written questions and spoken controls

The **ChatGPT** menu (**Alt+C**) contains written-question actions: **F5** focuses the question, **Enter** sends it, and **F6** focuses the full answer. You can ask how SpeakTab works as well as questions about the open reading. Its account, model and speech settings are under **Settings > ChatGPT** (**Alt+S, then C**). The separate live **AI teacher** menu (**Alt+A**) uses **F8** to start and **F9** to stop. Its API key, Remember choice, voice and microphone are in one Save or Cancel dialog under **Settings > AI teacher** (**Alt+S, then A**). Local **Voice control** (**Alt+V**) uses spoken app commands; its setup is under **Settings > Voice control** (**Alt+S, then V**). **Help > Voice control phrases** (**Alt+H, then X** or **Ctrl+Shift+X**) lists the accepted phrases.

## Files, sound and limits

The complete Windows ZIP includes the Airfont 380 Final General MIDI SoundFont and its attribution. It also has an embedded built-in sound library. In Settings > Playback and practice, Instrument sound for this reading (Alt+S, then P, then S) follows the score's instrument when set to Automatic. Use automatic SoundFont (Alt+S, then P, then R, then U) chooses the included Airfont bank. Use built-in sounds (Alt+S, then P, then R, then S) enables SoundFont acoustic guitar (Alt+S, then P, then B, then S) and Original acoustic guitar (Alt+S, then P, then B, then O). Enhanced acoustic guitar sound in the playback dialog (Alt+S, then P, then S) adds stereo room sound to compatible built-in guitar playback. PDF recognition and conversion require musical review. The introductory Braille lessons do not claim complete formal Music Braille Code transcription. Software checks do not replace direct testing with a screen reader, Braille display, Android device, speaker or microphone.

- [SpeakTab website](https://speaktab.pages.dev/)
- [Release notes and all downloads](https://github.com/edenkizerccr-coder/speaktab/releases/tag/v1.0.88)

Thanks to Chris (Chessel85), creator of [Recall Score](https://github.com/Chessel85/RecallScore), for ideas behind pitch-focused reading, direct MIDI playback and web TAB import. Airfont 380 Final is by Milton Paredes of mpj factory studios; its attribution is included with the Windows download. For a problem, tell the developer your app version, file or exercise, keys pressed, expected result and actual result. [Contact the developer](https://speaktab.pages.dev/contact.html).
