# SpeakTab for Android User Guide

Version 0.6.12 beta 5 for Android 15 or later.

## Table of contents

- [Introduction](#introduction)
- [Important terms](#important-terms)
- [Installing and navigating SpeakTab](#installing-and-navigating-speaktab)
- [Opening and reading music](#opening-and-reading-music)
- [Reading your part](#reading-your-part)
- [Finding notes, chords and markings](#finding-notes-chords-and-markings)
- [Practising a passage](#practising-a-passage)
- [Saving and sharing readings](#saving-and-sharing-readings)
- [Voice commands and AI questions](#voice-commands-and-ai-questions)
- [Experimental Braille music](#experimental-braille-music)
- [Repairing a PDF or a damaged score](#repairing-a-pdf-or-a-damaged-score)
- [Troubleshooting and help](#troubleshooting-and-help)
- [Creating and editing a score](#creating-and-editing-a-score)
- [Appendix A. Android menus and controls](#appendix-a-android-menus-and-controls)
- [Appendix B. Keyboard and Braille commands](#appendix-b-keyboard-and-braille-commands)
- [Appendix C. Guided practice lessons](#appendix-c-guided-practice-lessons)
- [Appendix D. Braille music lessons and exercises](#appendix-d-braille-music-lessons-and-exercises)
- [Appendix E. Composition lessons and phrase reference](#appendix-e-composition-lessons-and-phrase-reference)

# Introduction

SpeakTab lets you read written music a beat at a time with speech or a Braille display. From Library, press Control+O to open your music. On a touch screen, choose Open file.

Follow the part you play or sing. You can read notes and their timing, find the words to a song, read guitar tablature or check which drums sound together. SpeakTab can read these details from scores such as Guitar Pro and MusicXML. What you can read depends on what the file contains. A plain text tab or chord chart opens as words and numbers.

On BrailleSense, move to a named button with F3 and press Enter. Space+F3 moves back. On a touch screen, tap the button or focus it with your screen reader and double-tap. These are alternative ways to choose any named control in this guide. Where a control sits in a group, choose the group first to reveal its buttons. Shortcuts work while their groups are closed.

[Opening and reading music](#opening-and-reading-music) explains how to open your music and move through it. [Reading your part](#reading-your-part) covers the instrument or voice you follow. [Practising a passage](#practising-a-passage) explains how to mark and repeat measures. If the score opens to the wrong part or stays silent, go to [Troubleshooting and help](#troubleshooting-and-help).

# Important terms

When SpeakTab asks you to choose a part, it is asking whose music you want to read. Knowing how a part is organised will help you recognise where you are when you move or play.

## Score, part and reading

The score contains the written music. A part contains the music for one player or singer. A voice and cello duet might have two parts. The reading is the text SpeakTab presents after you choose one. A single part opens directly. Library lists your saved readings under Your readings. Choose the title to return to that part and its saved place.

## Measure, beat and position

A measure, or bar, is a group of beats. In 4/4, measure 2, beat 3 means the third quarter-note beat of the second measure. A position identifies a place in the reading. A note may begin between beats, and a tie can hold it beyond the next beat. Two instruments can have different notes at exactly the same position.

## Practice notes and compositions

A practice note is your own reminder, attached to one position or the whole reading. A bookmark simply marks a place. A saved passage spans whole measures. None of them changes the score the musicians play.

A composition is an editable score in SpeakTab. Its draft holds an entry you are still working on. A preview shows the proposed change. Accepting a proposal adds it to the score. That distinction matters when you listen to what you wrote or send music to another player.

# Installing and navigating SpeakTab

## Get the version for your device

For Android 15 or later, download the main Android beta from the SpeakTab website. This version includes BrailleSense 7. Android 12 through 14 uses the separate compatibility beta. Open the downloaded APK in your browser’s downloads or your device’s file manager. If Android asks about installing apps from that source, follow its prompt and return to the file. Choose Install for a first installation. Choose Update to install over the current public SpeakTab app. Android may show its older name in the prompt. Updating keeps the app’s saved readings, notes, compositions and connections. The separately installed experimental test app has its own storage.

When Android finishes, choose Open. You can also choose SpeakTab from the Android app list. On first launch you arrive in Library. After an update, your last reading may reopen at its saved position. For Library from Reading, choose Back to library or press Control+H then Control+Y. A saved reading is under Your readings. Choose its title to reopen it.

## Work with controls and text

F3 on BrailleSense moves to the next control. Space+F3 moves back, Enter activates it, and F4 or Space+E performs Android Back. On touch, use your usual focus and activate gestures. The heading tells you which screen you are using. Moving focus does not change the selected note.

In an edit field, ordinary text commands take precedence. Control+A selects all text, Control+C copies the selection and Control+V pastes. Leave the field before using an app shortcut. In a two-part command such as Control+H then Control+Y, press the first combination, release its letter, then press the second combination within ten seconds. You may release Control between them. Escape cancels an unfinished music sequence beginning with Control+Z.

## Find keys and assign an outside shortcut

Choose Keyboard help on the current screen or press Control+K. Show shortcuts for all screens lists the other contexts. Show Braille dot numbers gives the letter combinations. Choose Close keyboard help or press Control+K again. If you need playback or listening again, restart it in Reading.

To assign a BrailleSense key that opens a file from outside SpeakTab when your last screen was Library or Reading, first open the app once. In the BrailleSense Android Apps list, focus SpeakTab and press Backspace+I (dots 2-4). Choose Open file, move to Save with F3 and press Enter. Select a modifier and enter your chosen letter in Keystroke. The assignment is yours. To refresh the command offered by SpeakTab, in Library expand Settings and device tools, or in Reading expand Learning and settings. Choose Device hotkey setup, then Refresh exposed commands.

# Opening and reading music

## Open a file or resume a reading

Press Control+O to open your music. In Library, the button is Open file. In Reading, expand Music details and files to reach it. Use this same command for a score, a PDF or a reading you have saved. Open file is also on Composer projects and Compose music. Control+O works throughout the score editor, even while typing in its music description or note fields. If you left SpeakTab in Library or Reading and assigned Open file in the BrailleSense Shortcuts Manager, that key also opens your music from outside the app.

Guitar Pro files (.gp3, .gp4, .gp5, .gpx and .gp) and MusicXML (.musicxml, .xml and .mxl) can contain parts, notes and timing. If several parts contain music, select the one you want by its name, for example Violin or Drums. Reading announces the title, part, measure and beat. To change parts later, reopen the original with Open file (Control+O) and select another name.

A plain text or Markdown tab, chord chart or reading opens as text. If SpeakTab recognises measure and beat labels, you can move among them. Otherwise the text is one passage. A complete SpeakTab for Windows text reading can include saved places and notes. A PDF opens a repair screen for the printed page. If you already have a readable score, open it and begin reading. An Android composition project (.speaktab-android-score) opens as a new editable copy. A music reading or PDF can be up to 8 MB. An exported Android composition can be up to 32 MB.

To continue practising the same part, choose its title under Your readings in Library. Your bookmarks, practice notes and saved passages stay with it. For example, if you leave the voice part of a duet at measure 1, beat 2, its saved title reopens at that beat with your reminder. To read the cello part, press Control+O, open the original duet and choose Cello. Your reminder stays with the voice part. Choose Back to library (Control+H then Control+Y) in Reading to find it again.

## Find music on your device

For music you have already read, look under Your readings in Library. To find a downloaded score, press Control+O in Library or Reading. The window that opens belongs to Android. Look in Downloads for a browser download, or Recent for a file you just used. If another folder is showing, open the location list and choose Downloads or the storage location where you kept the music. The locations available depend on the device and its storage providers.

For a new score from the web, use your browser to visit the music site and download the score. Return to SpeakTab, press Control+O and open it from Downloads. SpeakTab for Android has no built-in catalogue of music websites. To try a score without finding one online, see [Open the supplied practice music](#open-the-supplied-practice-music) later in this chapter.

## Move by beat and measure

In Reading, choose Next beat (Control+L or Control+Right Arrow) or Previous beat (Control+J or Control+Left Arrow). Each moves to the next or preceding readable position. Choose Next measure (Control+M or Control+Down Arrow) or Previous measure (Control+P or Control+Up Arrow) to move by whole measures.

To use voice commands in Reading, press Control+V, or expand Voice and optional AI help, choose Voice commands, then Start listening and return to reading. Allow microphone access if Android asks. Wait for the ready message and say “SpeakTab start”. You can now say “next beat”, “previous beat”, “next measure” or “previous measure”. Speak one command, then pause. A command can also begin with “Speak tab”, as in “Speak tab next measure”.

In Reading, expand Music details and files. Go to beginning of music (Control+Z then Control+B) and Go to end of music (Control+Z then Control+T) stop playback and take you to the ends of the part. For the beginning, the voice commands are “go to beginning”, “go to the beginning”, “go to beginning of music” and “go to the beginning of the music”. For the end, say “go to end”, “go to the end”, “go to end of music” or “go to the end of the music”. In a reading with one position, both commands take you there.

To put focus back on the current music, press Control+R on a related reading screen or choose its Return to reading or Close button. In Reading, the spoken equivalents are “read music” and “read current music”. In a playable score, press Control+D to hear the music from that beat. The Reading button is Play or stop music. Say “play” or “play music” to start. Say “stop music” or “stop” to stop playback. “SpeakTab stop” pauses voice commands and leaves the microphone on.

## Open the supplied practice music

In Library, press F3 to Settings and device tools and Enter to expand it. Press F3 to Open the original practice example and Enter. Its labelled beats and measures let you practise the movement commands above. It is a text example. For a playable example, extract the Android practice files ZIP on the SpeakTab downloads page. Open the practice score in Library with Open file (Control+O).

# Reading your part

With your music open in Reading, you are following one part of the score. If the score offers several parts, choose the name of the instrument or singer you want. A part with two staves can contain both hands of a piano piece. In a duet, the players may have separate parts. To read the other player’s music, open your music again with Open file (Control+O) in Library or Reading’s Music details and files, then choose that player.

## Follow a melody or read two staves

For flute, clarinet, trumpet, violin, viola, cello or another pitched part, follow the name and length of each note. C4 is middle C. In Reading, Next beat (Control+L or Control+Right Arrow) and Previous beat (Control+J or Control+Left Arrow) move between positions. Next measure (Control+M or Control+Down Arrow) and Previous measure (Control+P or Control+Up Arrow) move by whole bars. With Reading voice commands active, say “next beat”, “previous beat”, “next measure” or “previous measure”.

For piano, harp or any part with more than one line, choose Reading, Music details and files, Full explanation of this beat (Control+Z then Control+E). Each line identifies its staff and voice. Two pitches on different staves can begin together and have different lengths. In a string part, the explanation can also include a bow mark or a written direction supplied in MusicXML. Press Control+R to return to the same place.

For MusicXML, SpeakTab keeps a note's written pitch name when the source makes it clear. B flat and A sharp can sound at the same pitch but remain different written names. If the source spelling cannot be matched reliably, the reading keeps the sounding pitch name; compare it with the original. Full explanation of this beat (Control+Z then Control+E) gives more source detail at the same position.

When the source supplies a key signature, the opening Reading text and Reading information (Control+T) name its sharps or flats. A signature with two flats is reported as two flats, B-flat, E-flat; SpeakTab does not assume major or minor when the source omits the mode. Tempo markings are read in ordinary words rather than MusicXML layout labels. If the opening seems wrong, reopen the original with Open file (Control+O) and compare.

## Read guitar notation and tablature

In Reading, expand Music details and files and choose Reading information (Control+T) for the part name and any tuning and capo supplied. Choose Close or press Control+R to return. A number in tablature gives a playing position. For example, 2-3 means string 2, fret 3. Fret 0 is the open string. On an instrument with a capo, count frets from the capo.

In Reading, Music details and files, Show or hide string and fret numbers (Control+I) switches between note names with playing positions and shorter string-fret pairs. This works for guitar, bass and ukulele when the score supplies the positions. String 2, fret 3 identifies where to play. A separate fingering mark identifies the finger. A plain text tab retains the characters the writer used. It need not contain a separate note or practice position for each fret.

For classical guitar written on a staff, open the Guitar Pro or MusicXML score with Open file (Control+O). Read the pitches and durations in the guitar part. In Reading, Music details and files, choose Full explanation of this beat (Control+Z then Control+E) to inspect the notes. In MusicXML, look for a fingering mark if the writer supplied one. For example, a left-hand fingering of 3 means the ring finger. The Android Guitar Pro reading reports available strings and frets but does not announce the file’s separate left-hand finger assignments.

If your guitar music is a PDF, open it with Open file (Control+O). SpeakTab opens the repair screen. Use Start or continue ChatGPT repair to request the notes from the printed pages. [Repairing a PDF or a damaged score](#repairing-a-pdf-or-a-damaged-score) explains how to set the connection and check the recovered notes. For a MuseScore project (.mscz), first export a MusicXML copy from MuseScore, then open the copy in SpeakTab. Android reads MusicXML but cannot open the MuseScore project directly.

## Read supplied chords as Nashville numbers

A Nashville number names a chord by its root’s scale degree in a chosen major key. In C major, C is 1, Am is 6m and G/B is 5/7; the slash number names the bass note. A flat or sharp before a number changes that root, as in b7 or #4. The chord’s minor, seventh or other quality remains after its number. SpeakTab converts only chord names supplied in the score; it does not guess a chord from notes.

With a score open in Reading, press F3 and Enter on Music details and files, then F3 and Enter on Nashville numbers. Choose Use written major key to follow an explicitly supplied major key, including changes at later measures. Choose Choose major tonic and then a named major key when the score has no written key or has a minor key. You may use the relative major of a minor-key song, or choose its minor tonic to call that chord 1m. Return to Nashville numbers leaves the tonic list without changing the current choice. Choose Turn Nashville numbers off to return to the original reading. Reach each named control with F3 and Enter; no Shift chord is needed.

On a supplied chord beat, the original chord name stays in the score text and an added line says, for example, “Nashville 6m in C major, from supplied chord Am.” Next chord change (Control+Z then Control+N) and Previous chord change (Control+Z then Control+P) still move among the supplied chords. Export readable reading under Music details and files includes the active number annotations. Export original file keeps the score unchanged. If no number appears, check that the score supplied a chord symbol and that a major tonic is available; select Choose major tonic if Written major key has no usable key. An unfamiliar chord label stays as written.

For a genuine chord chart recovered from a PDF as text, use Open recovered score in reader in the saved repair. SpeakTab recognizes explicitly printed chord labels on chord-only rows, in square brackets, after “Chord:”, or before “chord”; it also reads printed Nashville number labels such as 1, 4 and 5 without changing them. With a letter-chord chart, open Nashville numbers by pressing F3 and Enter on Music details and files, then F3 and Enter on Nashville numbers; choose Choose major tonic and the key center to call 1.

Open a plain text chord chart with Open file (Control+O). SpeakTab recognizes Nashville number changes followed by parenthesized lyrics, retains the source line and lyrics, and does not infer missing note pitches, measures or beat durations. In Reading, press Control+Q, ask about the supplied numbers and lyrics, then press Enter on Send; the original text goes with the question, and the answer should report missing key or timing rather than invent either.

Next chord change (Control+Z then Control+N) and Previous chord change (Control+Z then Control+P) find recognized changes. Next beat (Control+L) and Previous beat (Control+J) move among chart positions; Next measure (Control+M) and Previous measure (Control+P) move between printed lines when the chart has no measure labels. “Chart line” means a source text line, not a musical measure. Compare the recovered chart with the PDF; lyrics or an uncertain label stay as printed, and you can use Read repair conversation or send a concern to request correction.

## Follow a singer’s words

Choose the singer’s part when opening the score. In Reading, Music details and files, Supplied lyrics at this beat (Control+Z then Control+L) gives the lyric at your position, or tells you when none was supplied. One syllable may belong to each of several notes. Full explanation of this beat (Control+Z then Control+E) can also suggest an English word when Guitar Pro splits its syllables. Use the supplied lyric when you need the writer’s exact text. Press Control+R to return.

## Read a drum pattern or pitched percussion

For a kit, choose the drum part when opening the score. At each position, read the names together before moving on. A bass drum and closed hi-hat listed at the same beat sound together. A snare at the next position is a separate hit. SpeakTab uses a percussion name for a recognised drum sound and a number for an unmapped sound outside its name list. It can report only the events present in the decoded part.

For timpani or other percussion written with pitches, follow the note names and lengths just as you would for a melody. To hear the rest of the current bar, in Reading expand Playback and looping and choose Play this measure, or say “play this measure” with voice commands active. To hear the part from this position onward, choose Play or stop music (Control+D), or say “play music” with Reading voice commands active.

# Finding notes, chords and markings

## Identify what is happening at a beat

In Reading, expand Music details and files and choose Full explanation of this beat (Control+Z then Control+E). It identifies the staff and voice for each line, along with the notes or rests, durations and any available markings. Choose Return to reading or press Control+R to go back to the same position.

Pitches that begin together can form a chord. A rest is silence for its written duration. A dotted quarter lasts one and a half quarter-note beats, and a double-dotted quarter lasts one and three quarters. A tie holds the sound into the next written note. Ordinary beat movement can skip a tied continuation with no new attack. To inspect one, use Reading’s Go to measure and beat (Control+G).

## Find a chord change or direction

In Reading, expand Music details and files. Choose Next chord change (Control+Z then Control+N) or Previous chord change (Control+Z then Control+P) to find a different supplied chord name. Several notes sounding together need not have a written chord name. Read their pitches in Full explanation of this beat (Control+Z then Control+E).

Next marking (Control+Z then Control+M) and Previous marking (Control+Z then Control+J) in Music details and files find written directions. Next dynamic (Control+Z then Control+D) and Previous dynamic (Control+Z then Control+F) find changes in loudness. To search for a particular kind, choose Find a musical marking (Control+Z then Control+S) in that group, then choose a category and direction, such as Next Bends or Previous Dynamics. The available categories are Dynamics, Bends, Slides, Trills, Vibrato, Palm mute, Let ring and All markings. This search wraps around within the current part and returns to Reading at the matching position. If the part has no matching mark, SpeakTab tells you. Press Control+R to return to your place.

## Go to the printed location

In Reading, choose Go to measure and beat or press Control+G. In Destination, enter the measure alone for its first position, or enter a measure and a beat separated by a space. For measure 4, beat 3.25, type 4 3.25. Press Enter in the field or choose Go. You can enter a printed measure label if the score contains one. Return to reading leaves your position alone.

With Reading voice commands active, say “go to measure four” or “go to bar four”. To specify a beat, say “go to measure four beat three”. You can say “bar” in place of “measure” and include “and” before “beat”, as in “go to bar four and beat three”. For a fractional beat say “go to measure four beat three point two five”, speaking each digit after “point”. Use the Destination field for a label you cannot say as a number. If a beat is unavailable, go to the measure and use Next beat (Control+L or Control+Right Arrow, or say “next beat”) to hear the positions it contains.

# Practising a passage

## Mark a place or leave a reminder

At the desired beat in Reading, choose Write or edit a practice note here (Control+N). Type your reminder in Write your practice note and choose Save note and return (Control+S). To remove that note, reopen it, clear the text and save. For a reminder that belongs to the whole part, expand Practice tools, choose General practice notes and save in the same way.

In Reading, expand Practice tools. Add or remove bookmark (Control+B) marks this beat or clears its bookmark. Bookmarks and practice notes (Control+W) lists saved positions by measure and beat. Choose a position to go there. Remove bookmark at followed by a location clears only that bookmark. Go to most recent bookmark (Control+H then Control+B, or say “go to most recent bookmark”) takes you to the last bookmark you added. Older readings without creation order use the last one in score order.

In Practice tools, Next bookmark and Previous bookmark move in score order. You can also say “next bookmark” or “previous bookmark” while Reading voice commands are active. Next practice note (Control+F) and Previous practice note take you to beats where you left a reminder. Review all practice notes shows the reminders together.

## Keep a range of measures

In Reading, choose Practice tools, Saved practice passages (Control+Y), then Save a new practice passage. Enter the Passage name and the first and last measure numbers or printed labels. Choose Save passage (Control+S). Cancel and return to passages leaves the range unsaved.

Select the passage by name. Jump to this passage takes you to its first position. Play this passage plays the range once. Loop this passage opens a loop with those boundaries. Remove this saved passage drops the named range from the list. Your annotations and the music stay in the reading.

## Hear part of a measure or follow a performance

In Reading, Play or stop music (Control+D) starts at your current position or stops playback. With voice commands active, “play music” or “play” starts playing and “stop music” or “stop” stops. Expand Playback and looping for Play this beat and Play this measure. For the corresponding voice commands, say “play this beat” or “play this measure”. Play this measure starts at the selected position. To hear the entire bar first choose Go to measure and beat (Control+G), enter its number and choose Go or press Enter.

In Playback and looping, Stop music (Control+H then Control+X) also stops music that is preparing. Current playback status reports what is playing. In Reading, switch Follow playback on to advance with the sound or off to keep your reading place. Text follows by beat and experimental Braille by measure. A written repeat may play as supplied. A practice range follows the selected measures in written order.

In Reading, choose Playback and looping, Sound and playback speed (Control+H then Control+S). Choose Sound to select Instrument samples, Basic plucked tone or Basic soft tone. With samples selected, Sample instrument lets you choose From score or an override. Sound selections take effect immediately. In Playback speed percent, enter 25 to 200 and choose Save speed and return (Control+S). At 50 percent a passage lasts twice as long. Return without changing speed keeps the previous speed.

## Practise music you received as a MIDI file

A MIDI performance records when notes start and stop and how strongly they are played. It may carry several instrument tracks. Neither Android edition imports .mid or .midi directly. If you have the written score, open it with Control+O in Library or Reading. If you have only the MIDI performance, import it into a notation editor, check the generated rhythms and parts, and export a MusicXML copy. In SpeakTab, open that copy with Control+O. Fingering, lyrics and printed markings appear only if the exported score includes them.

## Repeat measures and increase the tempo

From Reading, choose Playback and looping, Loop measures (Control+U), or say “loop settings” while voice commands are listening. Enter First measure and Last measure; use the same measure in both fields to repeat just that measure. For three passes at the same speed, enter 3 in Repetitions and 70 for both the starting and target speed percentages. Starting and target speed, speed increases, count-in and pause all work for a one-measure loop. Start loop saves the settings and plays. Save loop settings and return (Control+S) keeps them for later; press Control+X in Reading to start the saved loop. Return without changing loop settings cancels edits. If the range is refused, check that both measure labels exist and the last measure is not before the first.

For a count-in, put 4 in Count-in quarter-note clicks each repetition. For a break between passes, put 2 in Pause between repetitions in seconds. You will hear four clicks, the music, a two-second gap and the next count-in. The click is a quarter note even in 6/8. The fields allow 0–16 clicks and a 0–60 second pause.

For eight passes increasing from 60 to 90 percent, set Repetitions to 8, Starting speed percent to 60 and Target speed percent to 90. Enter 10 in Increase speed by this percent and 2 in Repetitions before each speed increase. The four pairs play at 60, 70, 80 and 90 percent. Repetitions accepts 1–10,000 or 0 to continue until stopped. Speeds must be 25–200 percent, with the target at least as high as the start.

In Reading, Playback and looping, Start or stop saved loop (Control+X) recalls that range. Voice commands “start loop” and “stop loop” also work. Play or stop music (Control+D) or Stop music (Control+H then Control+X) can stop playback. To forget the range, reopen Loop measures (Control+U) and choose Clear saved loop (Control+H then Control+D).

# Saving and sharing readings

## Keep your place for next time

In Library, press F3 and Enter on Settings and device tools, then F3 and Enter on App settings. In Reading the same control is under Learning and settings; reach both with F3 and Enter. Automatically save imports as accessible readings is selected by default. Clear it when you want to decide which imports to keep. Open last reading when SpeakTab starts determines whether you return to your last reading or Library.

When a temporary reading is open, choose Save this reading to Your readings on Reading or press Control+S. When leaving, Save to Your readings keeps the work, Keep reading returns to it and Leave without saving discards the temporary reading. When choosing another file, Save current first keeps the work before opening the chooser. The saved title under Library, Your readings reopens the chosen part at its saved position.

To remove one saved title, open it, then choose Reading, Music details and files, Remove this saved reading (Control+H then Control+W). Check the title before choosing Remove reading. This deletes its retained source, annotations and passages from SpeakTab. Keep reading cancels. A separate original in your own files is unaffected.

## Send someone the words or the score

In Reading, expand Music details and files. Export readable reading (Control+H then Control+E) makes text in your selected display style. Select Include practice notes if desired. Choose Save readable text copy (Control+S), select a destination in Android’s chooser and choose Save. This Android export is plain text. The Reader can also open Markdown supplied from elsewhere.

In the same group, press F3 to Export practice notes or Export original file and Enter. Export practice notes writes the annotations alone. Export original file gives you the retained source if it is available. Send the source when the recipient needs the parts and timing for playback. Use Export readable reading (Control+H then Control+E) when the recipient wants to read the words with a screen reader or Braille display.

## Transfer a Windows reading and its practice information

In the Windows Reader, choose File > Save file (Ctrl+S or Alt+F, then S). In Save as type, choose Reopenable Text reading (*.txt), then save the file. Open the saved file from wherever you saved it. Transfer that complete .txt reading and the original score to Android.

To keep the original score playable with your practice notes on Android, open the original with Open file (Control+O) in Library or Reading. Select the matching part. In Reading, press F3 and Enter on Practice tools, then F3 to Import Windows practice into this score and Enter. Open the complete Windows text reading when prompted. In Review Windows practice, use F3 and Enter on Apply practice to this score, or Cancel and return to the score. If matching fails, check the part and save a current complete Text reading in Windows.

In Reading, Practice tools, Bookmarks and practice notes (Control+W) lists the positions. Saved practice passages (Control+Y) includes an imported Windows practice loop when present. Select its name and choose Play this passage. To read the saved text on its own, open the .txt directly with Open file (Control+O). General practice notes under Practice tools holds notes without matching positions. An ordinary exported report can be read as text but lacks the complete saved-reading information.

## Continue working on Windows

In Android Reading, press F3 and Enter on Music details and files, then F3 to Export original file and Enter. Transfer it to Windows, then in the Windows Reader choose File > Open file (Ctrl+O or Alt+F, then O) and select the part. If you want the Android reminders too, use Export practice notes in the same Android group and keep the report with the score.

For music you composed, choose Export applied music as MusicXML on Android’s Compose music screen (Control+H then Control+E), then open that file in the Windows Reader using File > Open file (Ctrl+O or Alt+F, then O). For work you intend to edit again on Android, press F3 to Export Android composer project on Compose music and Enter. It includes the editable project and its drafts.

# Voice commands and AI questions

## Use your voice to control Reading

From Reading, press Control+V, or expand Voice and optional AI help, select Voice commands and choose Start listening and return to reading. Allow microphone access if Android asks. After the ready message, say “SpeakTab start”, followed by a command such as “next measure”. The measure number changes. While short commands are active, you may add “Speak tab” before a command, as in “Speak tab previous beat”. Say “voice commands help” to open the phrase list and stop listening. [Appendix B](#appendix-b-keyboard-and-braille-commands) includes the accepted phrases.

“SpeakTab stop” pauses command handling with the microphone still listening for “SpeakTab start”. To switch off the microphone, say “SpeakTab stop listening” or “stop listening”, press Control+V, or choose Voice and optional AI help, Stop voice listening. That group’s Voice listening status reports the current state. To select your input, choose Voice commands, Microphone. Built-in requires a recognised built-in microphone. Automatic lets Android select an input. Choose Start listening and return to reading to resume.

## Ask a written question

From Library choose Optional AI help, Ask ChatGPT inside SpeakTab. In Reading choose Voice and optional AI help, Ask ChatGPT about this reading. Control+Q works in either place. In Library you can ask a general question. With a reading open, SpeakTab includes your selected part, positions, any available string and fret information, and practice notes. Your current beat identifies where you are. It reports if the part exceeds the input limit.

On the question screen choose Connection. For a ChatGPT plan, choose ChatGPT plan and Continue with ChatGPT. Complete the sign-in in your browser and choose Return to SpeakTab. To change models choose Choose model, the model name, then Use selected model. Account options offers Choose a saved account, Use a different account and Sign out. Check connection tests reachability.

For an API account, choose API key, then API key settings. Enter OpenAI API key and Model ID, or choose Load available models using the saved key. Save connection settings (Control+S) keeps your entries. A blank key field preserves the stored key. Remove the saved API key clears it. Choose Return to question when the connection is ready.

Type in Question and press Enter or choose Send. Ask, for example, which notes make the chord at the current beat. Compare the answer with the reading. Last answer reopens it. Ask a follow-up question preserves the exchange. Start a new conversation begins another. Save answer as a practice note at its original position attaches the response to the beat you asked about. Export this answer creates a text copy in Android’s destination chooser.

## Talk to AI Teacher

From Library choose Optional AI help, AI Teacher, or in Reading choose Voice and optional AI help, AI Teacher. Control+E opens it from either screen. In Compose music choose AI Teacher about this composition. It requires an API connection with Realtime audio access, billed separately from a ChatGPT plan. API key connection settings opens the setup. Microphone, Audio model and AI voice set the input, model and speaking voice.

Choose Connect AI Teacher (Control+O on AI Teacher). Allow microphone access and wait for the connected message before speaking. The session includes the open reading or applied composition and your starting position. Pause microphone (Control+F) mutes your input. Resume microphone (Control+S) turns it back on. End conversation (Control+X) closes it. The transcript contains the completed replies. A reply can last up to two minutes and the session up to ten. Changing screens or audio input can end it earlier.

# Experimental Braille music

SpeakTab’s text reading works like other text on a refreshable Braille display. Music Braille uses a separate notation for rhythm, pitch and other musical details. The translation and entry described here are experimental. Compare a generated passage with its source, especially where several parts or independent rhythms coincide.

## Read signs for the current measure

Open the score with Open file (Control+O) in Library or Reading. This Braille view works with supported MusicXML, including compressed MusicXML (.mxl). If the score offers several parts, choose the one you want. Switch your display to computer Braille using the display’s own controls. On Reading choose Show experimental Braille music (Control+Z then Control+V). A read-only field presents the current measure. For a piano part with two staves, the upper and lower staves occupy separate lines. The key and time signatures appear where supported.

Pan the display or use Left and Right Arrow for cells and Up and Down Arrow for the lines. In this view, Next measure (Control+M or Control+Down Arrow) and Previous measure (Control+P or Control+Up Arrow) move to another measure’s first cell. Next beat (Control+L or Control+Right Arrow) and Previous beat (Control+J or Control+Left Arrow) move the reading position. With local listening active the corresponding spoken phrases are “next measure”, “previous measure”, “next beat” and “previous beat”.

Select Follow playback in Reading if the music cells should advance as the score plays. Play or stop music (Control+D) controls playback. The voice commands “play” and “play music” start playback. “Stop” and “stop music” end it. Choose Return to text reading, press Control+R or press Control+Z then Control+V again to read the same beat in words. If the app cannot show music Braille, read the stated reason and choose Return to reading.

## Write and play a two-hand passage

For a new piano score choose Create new score in Library or Reading’s Learning and settings (Control+H then Control+N), and choose Piano. In Compose music, press F3 to Braille music and Enter. The field Braille music cells or numbered dots accepts six-dot Unicode cells or groups of dot numbers separated by spaces. Select Use computer Braille input when a Perkins-style keyboard sends six-dot computer Braille. Leave it clear when typing dot numbers.

Starting at measure 1, beat 1 in 4/4, enter the following two lines in that field. Press Enter between the hands. The first line begins with the right-hand sign and the second with the left-hand sign. In this numeric example a slash separates the measures. In Braille cells use a blank cell.

46 345 5 1456 156 1246 12456 / 5 1256 1246 156 1456

456 345 456 13456 35 / 456 13456 346

Choose Hear passage. The upper line plays C, D, E, F, then G, E, D, C in quarters. The lower line holds C3 and G3 through measure 1, then C3 and E3 through measure 2. Stop passage audio ends the preview. Play the last complete note as you type lets you hear notes during entry.

While the Braille music entry is open, choose Show entered Braille cells to inspect the cells you typed. Choose Close entered Braille music to return to entry. Save entered music as BRF writes those cells to a file. When you are ready to add the passage, choose Preview Braille passage. In Review, check the staves, pitches and durations, then choose Accept these changes (Control+Enter). Back on Compose music, Save project on this device (Control+S) keeps the editable score. To send the applied score to a notation program, use Compose music, Export applied music as MusicXML (Control+H then Control+E).

## Translate a score and learn the signs

In Compose music, choose Braille music, then Translate MusicXML to Braille music. Open the score you want to translate. Read the [Experimental Braille music](#experimental-braille-music) translation preview in computer Braille. Save translated music as BRF writes the generated cells. Close translated music returns to entry. If the app identifies an unsupported sign, inspect that location in the original.

In Braille music choose Braille music course for 22 reading lessons, or Learn Braille music for 20 checked exercises. Select an exercise, type in the cells and choose Check exercise. Its feedback locates the first difference. Show example answer and Braille music signs give you something to compare. Choose another Braille music exercise returns to the list. The reading lessons and exercises are together in [Appendix D](#appendix-d-braille-music-lessons-and-exercises).

A single-staff part takes a single line. Piano and harp can take two hand lines with equal measure counts. Full-measure in-accord (dots 126 345) introduces an independent rhythm on that staff. For guitar, first choose Compose music, Parts and instruments, the guitar part, Write as standard staff notation, Preview part settings and Accept these changes (Control+Enter). Use the written guitar octave, one above its sound. Guitar and violin chord intervals read downwards, cello intervals upwards.

# Repairing a PDF or a damaged score

## Open a printed page

If the music already opens in Reading with the notes you need, continue there. For notes printed on a page or in a scan, open your PDF with Control+O. The button is Open file in Library or in Reading’s Music details and files. SpeakTab opens a saved repair, keeping an original source copy so you can compare the recovered music. For a photograph, first save it as a PDF. Go directly to the ChatGPT repair controls below to transcribe the printed music. Opening the PDF alone does not send it.

To repair a damaged MusicXML score or resume an earlier job, open PDF and score repair in Library or Reading (Control+H then Control+I). The button for a new repair is Choose a PDF or MusicXML to repair. The original can be up to 8 MB. For saved work choose Open saved repair progress and the item’s name. Return to current repair opens the active one.

## Request a transcription

On the repair screen fill in What ChatGPT should recover or repair. Name the part or passage you particularly need. Choose Repaired score format. Automatic normally supplies MusicXML for notation. Guitar Pro plus MusicXML adds a playable companion if possible. Text suits an original chord or lyric chart. Connection and repair model selects the connection and model. Choose Return to PDF repair when ready.

Start or continue ChatGPT repair sends the original and instructions using that connection. PDFs are handled one original page at a time. Look for the count of received passages. Return to score, keep repair available and Main library, keep repair available let the request continue. Cancel repair and retain received work stops the outstanding request and keeps completed pages. Resume with Start or continue ChatGPT repair in the saved repair.

## Check a page and ask for a correction

In the saved repair choose Inspect an individual saved passage, select Original page followed by its number and status, then Open this provisional passage in reader. For the assembled score choose Open recovered score in reader and select the part. Rebuild saved reading locally assembles newly received passages without sending another request. If the Previous assembled result dialog offers Rebuild first, use it to include new passages, or select Open previous result to read the older assembly. Compare the reported page range and the notes in Reading with the original. If a part, measure or marking is missing, ask for a correction below.

For a question choose Read repair conversation or send a concern. In Message to ChatGPT repair identify the page, part, measure and missing detail. Choose Send repair message. Enter inserts a new line. Refresh repair conversation reloads the saved discussion. The discussion and an actual score correction are separate. Choose Repair score using this conversation when your explanation should be used to revise the score. Cancel current repair request stops the request while preserving work received.

## Save the music and its report

In a saved repair choose Export recovered score and reports. Export recovered MusicXML or chart saves the primary result. Export recovered Guitar Pro copy and Export MusicXML and Guitar Pro together are available for a generated companion. Export coverage and format report records gaps and format details. Export original source copy keeps the original. In the conversation, Export repair conversation saves the exchange and unsent text.

For a browser-based repair, in a saved repair choose ChatGPT website prompts for this original. The hub also offers Use ChatGPT website prompts. Choose Copy request to clipboard or Export prepared request as text, then Export original for website attachment. For corrections also use Export current draft for website attachment. Open ChatGPT website, attach the files and send the prepared request in your own conversation.

Download the reply’s score. In the website instructions choose Import returned website score, or in the saved repair choose Import a returned website score, and open the returned score. Open recovered score in reader opens the result. Where available, Open returned Guitar Pro score and Open returned text chart open the companion or chart separately.

# Troubleshooting and help

## A file is refused or opens to the wrong part

An incomplete download or an unsupported file can fail even though you can select it. For a supported music import check its 8 MB limit. In Library or Reading, open your music again with Open file (Control+O). If several parts are available, choose the one you want. A text-only chart needs an actual timed score to produce pitched playback.

For missing notes in Reading, choose Music details and files, Reading information (Control+T) and confirm the instrument. Close or Control+R returns to Reading. Choose Go to measure and beat (Control+G), enter its location and activate Go or press Enter. Music details and files, Full explanation of this beat (Control+Z then Control+E) gives the available voices and markings. Compare that description with the original. For missing practice reminders, open the correct saved title under Library, Your readings. In its Reading screen, choose Practice tools, Review all practice notes or General practice notes.

## Silence or an unresponsive key

In a structured score choose Reading, Playback and looping, Play this beat, or say “play this beat” with local listening active. Check the device media volume and output. In that group, Sound and playback speed (Control+H then Control+S) offers Basic soft tone or Basic plucked tone under Sound. To restore the source’s instrument choose Instrument samples and Sample instrument, From score.

For a shortcut, first choose Keyboard help or press Control+K on the current screen. Leave a text field and clear any selection before using a music shortcut. In Library choose Help and testing, Keyboard check. In Reading find Help and testing under Learning and settings. Last Go input check reports the most recent destination entry, and Detailed Go input events shows whether the key reached the field. Use the adjacent Go button when Enter stays in the field.

In Reading choose Voice and optional AI help, Voice listening status. To try another input, choose Voice commands, Microphone, Automatic, then Start listening and return to reading. Control+V also starts or stops listening in Reading. Wait for the ready message and say “SpeakTab start”. For AI Teacher, use its API key connection settings to check audio access and End conversation (Control+X) to close it.

## A composition sounds different from the entry

In Compose music, Review proposed changes (Control+R outside a field) shows a pending proposal. Look for pitches, octaves, durations, start and part. Choose Accept these changes (Control+Enter) to add it or Cancel proposal and keep entry (Control+H then Control+J) to revise. For a local phrase, “C4 quarter then D4 quarter” sounds successive notes. “C4 plus D4 quarter” sounds them together.

Choose Read or edit applied events (Control+H then Control+V) on Compose music to find overlaps. Two notes of different lengths may need different voices. For a note extending past the end, use Score settings, Number of measures, Preview score settings and Accept these changes (Control+Enter) to add enough time. If saving fails, keep the current project open and choose Export Android composer project to keep a portable copy.

## Find a chapter or practise a task

From Library choose Help and testing, or from Reading choose Learning and settings, Help and testing. Choose Complete Android guide. The guide opens at [Introduction](#introduction). Choose Contents, then a chapter by title. Navigate the headings with your screen reader. Previous chapter and Next chapter are at the end. Android Back (F4 or Space+E on BrailleSense) returns to Contents at that chapter. Back again returns to Help and testing. For a single question, stay in Help and testing and open the question that matches your task, such as How do I move through music? Choose More help topics to return to the list.

Choose Learn by doing in Library or Compose music, or in Reading’s Learning and settings (Control+H then Control+L). The same named button and shortcut also work in Composer projects, Help and testing and How to compose. Select a lesson by title. Continue lesson (Control+H then Control+C) resumes it. Start a fresh practice copy restarts it. On the lesson panel, Open this step's task (Control+H then Control+O) opens the practice reading or editor named in the lesson. Perform the instruction, then choose Check this step and continue (Control+H then Control+C). If the lesson asks for another try, read which part did not match.

In a lesson information topic, Return to lessons (Control+H then Control+R) goes back to the lesson list. Pause lesson (Control+H then Control+Q) keeps your progress. Put lesson example in description copies an offered musical phrase for you to preview in Composer. At the end, Choose another lesson, Return to your practice work and Return to library take you to their named destinations. [Appendix C](#appendix-c-guided-practice-lessons) contains each lesson’s instructions.

When reporting a problem, give the Android and SpeakTab versions, screen heading, button or shortcut, expected result and actual message. A short passage that can be reproduced in a new project is usually enough to illustrate the problem.

# Creating and editing a score

To write music, choose a part, enter an event and review it before adding it to the score. You can describe the music in words or enter each note in a form. For a worked passage or the complete list of phrase commands, see [Appendix E](#appendix-e-composition-lessons-and-phrase-reference).

## Start with an empty score or an existing project

From Library choose Create new score, or from Reading choose Learning and settings, Create new score. Control+H then Control+N starts a score from either, and also while composing. In Composer projects and Compose music, Control+N outside a text field starts a score directly. Choose the instrument for the first part. The new project opens in Compose music with four measures of 4/4 at 88 quarter notes per minute.

To return to earlier work, choose Compose music in Library or in Reading’s Learning and settings (Control+C outside a text field in either). On Composer projects, choose Open composition followed by the title, or Resume followed by the current title. Create a new composition (Control+N or Control+H then Control+N) starts another score. To bring back an exported project, open it with Control+O. The Open file button is in Library, Reading’s Music details and files, Composer projects and Compose music. An editable copy opens in Compose music.

To make an editable copy from MusicXML, open the original score with Open file (Control+O) in Library or Reading. Choose a part if asked. In Reading, press F3 to Music details and files and Enter to expand it; press F3 to Edit as composition and Enter. Read Review editable music copy. Press F3 to Create editable copy and Enter to open the project, or choose Return to reading. The importer examines the whole original. It accepts supported partwise MusicXML with 1–16 parts and 1–500 measures per part, with matching measure counts. Grace notes, unpitched music, repeats or playback jumps can prevent editing even when Reading works. The original is preserved.

## Enter notes and hear the music

In Compose music choose Describe music (Control+D). In Music description type “C4 quarter then D4 quarter then E4 quarter then rest quarter” without the quotation marks. The word “then” puts events in sequence. In an empty score these fill measure 1, with a quarter rest on beat 4.

Choose Preview musical instructions (Control+Enter). In Review composition changes, check the part, position, pitches and durations. Accept these changes (Control+Enter on Review) puts the notes in the score. Cancel proposal and keep entry (Control+H then Control+J) returns to your wording. Return to composer without applying leaves a proposal you can inspect later with Review proposed changes (Control+R outside an edit field).

On Compose music choose Read added music as normal text (Control+H then Control+T) to read the accepted events. To hear the music, press Control+P for Playback and looping. Set First measure and Last measure to 1 to hear only measure 1. For three passes at 60 percent speed, enter 3 in Repetitions and 60 in Starting speed percent and Target speed percent. Set Count-in quarter-note clicks each repetition to 4 and Pause between repetitions in seconds to 2 if you want four clicks before each pass and a two-second break between passes. Choose Play applied composition (Control+H then Control+A). You hear measure 1 three times at 60 percent, with the chosen clicks and breaks. The same settings work for a range of several measures. Stop music (Control+X or Control+H then Control+X) ends playback. If a value is refused, check that the target speed is at least the starting speed, both are 25–200, the count-in is 0–16 and the pause is 0–60 seconds.

## Enter a Nashville number chord

In Compose music, first press F3 and Enter on Nashville major tonic. Press F3 and Enter on the major key center to call 1. Read Review composition changes, then press Control+Enter on Accept these changes. This tonic guides number-chord entry and leaves the score’s written key signature and existing notes unchanged. To remove that choice, press F3 and Enter on Nashville major tonic, then F3 and Enter on Clear Nashville major tonic. Review and accept with Control+Enter. Existing notes remain; choose a tonic again before entering another number chord.

Outside a text field press Control+D for Describe music. For a standard-tuned Guitar part, type “Nashville 6m chord quarter” or “Nashville 5/7 chord quarter.” For a Piano part, give the root register: “Nashville 6m chord octave 4 quarter.” Press Control+Enter to preview. Check the actual pitches or string-fret pairs in Review composition changes; Control+Enter there accepts them. The numbers 1 through 7 can have b or # before them, a quality such as m, 7 or maj7 after them, and a slash bass degree. MusicXML exports the accepted notes; it does not print the original number phrase as a chord symbol.

If SpeakTab reports that the tonic is missing, return to Nashville major tonic and choose one. If Piano reports a missing octave, add “octave 4” or the register you intend. A Guitar shape must exist in the named local catalog; for an unsupported shape or a different voicing, enter exact strings and frets. No music is changed by a rejected preview.

## Enter notes in fields

In Compose music, choose Enter notes, chords or rests (Control+E). Fill in Measure, Beat in quarter-note units and Duration. For a pitched note, use Notes or rest. Enter C4 + E4 + G4 for three pitches together, or rest for silence. For a fretted instrument, Notes, string-fret pairs or rest also accepts a pair such as 2-3 for string 2, fret 3. For a kit, use Choose a percussion sound to add one or more sounds to [Percussion sounds](#percussion-sounds) or rest. Choose a Timpani part to enter pitched drum notes.

More note options contains Staff, Voice, Lyric for this note or chord, Written direction, Dynamic marking, Articulation and Vibrato. Put “gently” in Written direction for words the performer should see. In the Vibrato field, type slight or wide. Leave optional fields blank when they do not apply.

Choose Preview this entry (Control+H then Control+U outside the field). Check the part, pitches or drum sounds, position and duration. On Review, choose Accept these changes (Control+Enter) to add the entry or Cancel proposal and keep entry (Control+H then Control+J) to correct it.

To leave a form unfinished, choose Save unfinished entry and return. The control on Compose music becomes Resume unfinished note entry (Control+E). To replace the draft, choose Start a fresh music entry (Control+H then Control+F). Replace unfinished entry replaces only this draft. Keep unfinished entry cancels. Save description and return serves the same purpose on Describe music.

## Put two rhythms at the same position

The entry coordinates count quarter notes. In 6/8, consecutive eighth notes start at 1, 1.5, 2, 2.5, 3 and 3.5. In Compose music choose Enter notes, chords or rests (Control+E) and set the starting Measure and Beat in quarter-note units. More note options, Staff and Voice distinguish independent musical lines. A voice number here identifies a rhythm on the staff.

For piano or harp, set Staff to the upper or lower staff where the note belongs. Use different Voice numbers for independent rhythms on the same staff. To make two entries start together, give both the same measure and beat. They can have different lengths. Use Preview this entry (Control+H then Control+U) and Accept these changes (Control+Enter in Review) for each.

## Edit a note, tie or marking

In Compose music choose Read or edit applied events (Control+H then Control+V). Find the note, chord or rest by part, measure and beat. Next event page and Previous event page move through longer lists. Select the event, choose Edit this event and change its fields. Choose Preview this entry (Control+H then Control+U), read the comparison and choose Accept these changes (Control+Enter). To delete instead, choose Propose removing this event and check the reviewed position before accepting.

For a violin, viola, cello or harp event, choose Instrument markings (Control+H then Control+G). The form offers the markings for that part, such as bow direction or a harp pedal diagram. Choose Preview instrument markings, then Accept these changes (Control+Enter) in Review. For fretted techniques, see [Choosing a harmonic, hammer-on, pull-off or slide](#choosing-a-harmonic-hammer-on-pull-off-or-slide) in [Appendix E](#appendix-e-composition-lessons-and-phrase-reference).

From the selected event choose Edit note ties. Choose Tie forward from followed by the pitch to connect it to a matching pitch on the same staff and voice. Remove tie forward from and Remove incoming tie to remove the indicated connection. Read the review, then use Accept these changes (Control+Enter). The other pitches of a chord can remain untied.

In Compose music, Undo applied change (Control+Z) and Redo applied change (Control+Y) operate outside text fields. There is room for up to 50 changes within the current session’s memory allowance. A new change after Undo starts a different edit history. Keep a portable editable version with Export Android composer project before making a large revision.

## Set up the score and its parts

On Compose music, press F3 to Score settings and Enter to set the title, opening time signature, quarter-note tempo, key, length and pickup. A sixteenth-note pickup is 0.25 quarter notes. Use Preview score settings and then Accept these changes (Control+Enter). A different key signature leaves the sounding pitches unchanged. A score can hold up to 16 parts, 500 measures and 20,000 events.

On Compose music, press F3 to Parts and instruments and Enter, then F3 to Add a pitched part and Enter. Select the instrument, including Percussion for unpitched sounds, set Part name and choose Preview part settings. Accept these changes (Control+Enter) adds the part. Choose current part on Compose music directs your next entries there. To edit instead, choose the existing part under Parts and instruments. Propose removing this part and its notes takes you to Review before removing its music. At least one part must remain.

For a later meter change choose Compose music, Measure tools (Control+H then Control+M), Time signature at a measure. Enter an existing measure numbered 2 or higher and the new signature, for example 2/4. Choose Preview time signature and Accept these changes (Control+Enter). That meter continues to the next change. To remove the change, empty the signature field for the same measure, preview and accept.

## Insert, copy or remove measures

Open Compose music, Measure tools (Control+H then Control+M). Enter First source measure and Last source measure for the whole score. Preview insert empty measures adds that number of empty measures before the range. Preview delete measures and their music removes the range. For a copy, fill in Destination first measure for copy and choose Preview copy measures to another place. The destination must already contain enough empty measures.

Check every part’s affected range in Review, then choose Accept these changes (Control+Enter). Keep measure choices and return retains the form if you need to check something first. Operations can be refused for changing meters, a pickup, or notes and expressions spanning a boundary. Use Read or edit applied events (Control+H then Control+V) on Compose music to inspect what crosses it.

## Write a crescendo, slur or pedal change

On Compose music, open Choose current part and choose the player or voice whose expression you want to change. Open Expression over a passage (Control+H then Control+P). Enter crescendo or diminuendo in Expression kind, the starting and ending measure and beat, staff and voice, and the dynamic at each end. Choose Preview new expression, check the endpoints and choose Accept these changes (Control+Enter).

For a slur, choose existing note starts in the same staff and voice. Piano pedal can span the piano staves. If the chosen expression overlaps another of the same kind, check the listed ranges. Propose removing expression followed by its range opens a removal for review. Keep expression choices and return leaves your entry for later.

## Ask for help interpreting a longer description

On Compose music choose Connection and ChatGPT models and select your text connection. Return to composition brings you back. Choose Describe music (Control+D), type the passage you want and select Interpret with the selected ChatGPT connection. This action sends your description and applied score. For the built-in phrase interpreter choose Preview musical instructions (Control+Enter) instead.

On Compose music choose Read ChatGPT composition replies. To answer, type in Your reply to ChatGPT and choose Send reply to ChatGPT. Enter adds a line of text. Save reply and return to composer keeps it for later. While a request is waiting, Cancel interpretation and keep reply stops it. Start a new composition request starts another exchange. Read any proposal before choosing Accept these changes (Control+Enter on Review).

## Save an editable version or send a finished score

On Compose music, Save project on this device (Control+S) keeps this project. For a portable .speaktab-android-score containing the applied score and unfinished entries, press F3 until Export Android composer project is focused, then Enter. It has no dedicated shortcut. Choose where to save the file in Android’s chooser. If you cancel the chooser, the project remains on this device; use Control+S to save it here and try the export again. To bring back an exported project, open it with Control+O. The Open file button is in Library, Reading’s Music details and files, Composer projects and Compose music. An editable copy opens in Compose music. After reopening a draft, use its preview again. Undo history and an unaccepted review do not become notes in the saved score.

Export applied music as MusicXML (Control+H then Control+E) on Compose music supplies notation to another program. If a draft is pending, choose Export applied MusicXML for the accepted score or Return to finish composing. Export applied music as readable text sends just the words.

For a playable Guitar Pro copy, press F3 to Export applied music as Guitar Pro on Compose music and Enter. Read the format report. Save Guitar Pro file saves the companion. Save MusicXML master saves the notation master. Save Guitar Pro and MusicXML together puts both in a ZIP with the report. To remove an Android project, choose Composer projects on Compose music with F3 and Enter, then Delete composition followed by the title. Confirm the title in the prompt or choose Keep composition.

# Appendix A. Android menus and controls

Find the heading for the screen you are using. Each heading gives the route there, followed by the controls on that screen. Some choices appear only when you have opened a particular file, selected a part or saved work.

On BrailleSense, F3 moves to the next control and Space+F3 moves back. Enter selects a button or opens a field. Where an action has its own shortcut, it appears after the control name. On a touch screen, move to the named control and activate it using your usual screen reader gesture.

## Library

Press Control+H then Control+Y outside a text field to open Library. Choose a saved title under Your readings to reopen its part and position. To start with a new file, press Control+O.

* Open file (Control+O) — Open your music, including a saved reading or a PDF. An exported Android composition opens as an editable copy.
* Learn by doing (Control+H then Control+L) — Choose a guided lesson or return to the practice copy where you left off.
* Create new score (Control+H then Control+N) — Choose the first instrument for an editable composition.
* Compose music (Control+C) — Open the list of editable projects.
* Optional AI help — Expand this group for typed questions and the spoken teacher.
* AI Teacher (Control+E) — Open a spoken conversation about the music. The screen reports the connection and microphone state.
* Ask ChatGPT inside SpeakTab (Control+Q) — Open a typed conversation.
* Settings and device tools — Expand to change startup and saving, inspect device commands or open the included reading.
* App settings — Choose what opens at startup and how the app saves new imports.
* Device hotkey setup — Inspect commands exposed to the Android device launcher.
* Open the original practice example — Read the included text example without downloading a score.
* Help and testing — Open the user guide, help topics, lessons and keyboard checks.

## App settings and device tools

From Library, use F3 and Enter to expand Settings and device tools. In Reading the group is called Learning and settings. Choose App settings to change how readings open or are saved. Device hotkey setup lists the commands your launcher can discover.

* Open last reading when SpeakTab starts — Toggle whether startup reopens a saved reading.
* Automatically save imports as accessible readings — Toggle automatic keeping of newly imported titles.
* Return to reading or library — Return to the open reading, or Library if there is no open reading.
* Refresh exposed commands — Make SpeakTab’s available commands visible to the device launcher again.

## Reading

Open music with Control+O and choose a part if asked. The Reading screen names the part and your measure and beat. Control+L and Control+J move by beat. Control+M and Control+P move by measure. Other actions are arranged in groups. Press F3 to a group and Enter to expand it, then F3 to its controls.

* Follow playback — Move the text reading by beat during playback, or the experimental Braille view by measure. Switch it off to keep your reading position while the music continues.
* Next measure (Control+M or Control+Down Arrow) — Move forward to the next measure in the selected part.
* Previous measure (Control+P or Control+Up Arrow) — Move back to the preceding measure in the selected part.
* Show experimental Braille music (Control+Z then Control+V) — Switch from the reading text to generated music cells for this supported MusicXML measure.
* Save this reading to Your readings (Control+S) — Keep a temporary reading, its place, bookmarks and practice notes in the local library.
* Previous beat (Control+J or Control+Left Arrow) — Move back to the preceding readable beat position within the selected part.
* Next beat (Control+L or Control+Right Arrow) — Move forward to the next readable beat position within the selected part.
* Go to measure and beat (Control+G) — Enter a measure, or a measure and beat, and check the matching location.
* Play or stop music (Control+D) — Start from the selected position, or stop active playback.
* Write or edit a practice note here (Control+N) — Enter or change the personal note attached to this position.
* Practice tools — Expand for annotations, saved places, passages and Windows practice exchange.
* Add or remove bookmark (Control+B) — Toggle a saved return point at the current beat.
* Bookmarks and practice notes (Control+W) — Choose a saved position by measure and beat, or remove a bookmark while retaining its note.
* Go to most recent bookmark (Control+H then Control+B) — Jump to the most recently added bookmark in this reading.
* General practice notes — Edit a note that applies to the entire reading.
* Review all practice notes — Read an annotation report for the entire reading.
* Saved practice passages (Control+Y) — Choose a named measure range to jump to, play or loop.
* Import Windows practice into this score — Preview position and annotations from a matching Windows saved text reading.
* Previous bookmark — Move back to the preceding bookmarked position in score order.
* Next bookmark — Move forward to the next bookmarked position in score order.
* Previous practice note — Move back to the preceding position with a personal practice note.
* Next practice note (Control+F) — Move forward to the next position with a personal practice note.
* Playback and looping — Choose how much to play, its speed and whether the passage repeats.
* Play this beat — Play the current beat if the score contains pitches and durations.
* Play this measure — Play from the current position to the end of its measure. Move to the first beat to hear the whole bar.
* Stop music (Control+H then Control+X) — Stop practice audio or a running loop.
* Sound and playback speed (Control+H then Control+S) — Select an audio source and set speed as a percentage of the written tempo.
* Loop measures (Control+U) — Enter the measure range, repetitions, speed changes, count-in and pauses.
* Start or stop saved loop (Control+X) — Play the stored range, or stop it if already running.
* Current playback status — Read whether audio is preparing, playing or stopped.
* Music details and files — Expand for the source score, reading details, location changes and file operations.
* Go to beginning of music (Control+Z then Control+B) — Jump to the first readable position of the selected part.
* Go to end of music (Control+Z then Control+T) — Jump to the last readable position of the selected part.
* Show or hide string and fret numbers (Control+I) — Switch between note names with playing positions and short string-fret pairs when the source contains them. Without string and fret data, the reading keeps the pitches.
* Reading information (Control+T) — Read the selected part, written key signature, and any supplied tuning or capo.
* Nashville numbers (F3 and Enter on Music details and files, then F3 and Enter on Nashville numbers) — Choose off, the supplied major key or an explicit major tonic. The original chord name stays in the reading.
* Return to Nashville numbers (F3 and Enter from Choose Nashville major tonic) — Leave the tonic list without changing the current choice.
* Full explanation of this beat (Control+Z then Control+E) — Read all supported details at the current position without changing your place.
* Supplied lyrics at this beat (Control+Z then Control+L) — Read the words supplied at this beat of the selected part.
* Previous chord change (Control+Z then Control+P) — Move back to the preceding written chord change supplied for this part.
* Next chord change (Control+Z then Control+N) — Move forward to the next written chord change supplied for this part.
* Find a musical marking (Control+Z then Control+S) — Choose the kind of marking you want to locate in this part.
* Previous dynamic (Control+Z then Control+F) — Move back to the preceding supplied dynamic marking in this part.
* Next dynamic (Control+Z then Control+D) — Move forward to the next supplied dynamic marking in this part.
* Previous marking (Control+Z then Control+J) — Move back to the preceding supplied musical marking in this part.
* Next marking (Control+Z then Control+M) — Move forward to the next supplied musical marking in this part.
* Edit as composition — Review an editable copy of supported imported MusicXML. The original reading is retained.
* Open file (Control+O) — Open your music, including a saved reading or a PDF. An exported Android composition opens as an editable copy.
* Export readable reading (Control+H then Control+E) — Choose whether to include practice notes and save the selected part as text.
* Export practice notes — Save your annotations in a separate text report.
* Export original file — Copy the retained source so another app can open the actual score.
* Remove this saved reading (Control+H then Control+W) — Open the confirmation for deleting the selected entry from Your readings.
* Voice and optional AI help — Expand for local command listening or a connected AI session.
* Voice commands — Choose the microphone for local spoken navigation.
* Stop voice listening — Turn off the command microphone.
* Voice listening status — Read whether commands are active and which command was last accepted.
* AI Teacher (Control+E) — Open a spoken conversation about the music. The screen reports the connection and microphone state.
* Ask ChatGPT about this reading (Control+Q) — Start a typed question with the current reading as context.
* Learning and settings — Expand for lessons, device preferences and help.
* Learn by doing (Control+H then Control+L) — Choose a guided lesson or return to the practice copy where you left off.
* Create new score (Control+H then Control+N) — Choose the first instrument for an editable composition.
* Compose music (Control+C) — Open the list of editable projects.
* App settings — Choose what opens at startup and how the app saves new imports.
* Device hotkey setup — Inspect commands exposed to the Android device launcher.
* Help and testing — Open the user guide, help topics, lessons and keyboard checks.
* Back to library (Control+H then Control+Y) — Leave Reading and browse your saved titles.

## Go to a position or find a marking

In Reading, Go to measure and beat (Control+G) opens the Destination field. For example, enter 2 1 and press Enter to go to measure 2, beat 1. To look for a marking instead, in Music details and files open Find a musical marking (Control+Z then Control+S). Choose Next or Previous for the marking you want, such as Next Slides. The search wraps around within the current part.

* Go — Move to the entered location if it exists.
* Return to reading — Resume at the current position in the selected music.
* Next [marking type] — Search forward for the selected kind of marking.
* Previous [marking type] — Search backward for the selected kind of marking.

## Reading information and experimental music Braille

In Reading, press Control+T for the part, written key signature and its other source information. For supported MusicXML, Control+Z then Control+V opens the experimental music Braille for the current measure. Use computer Braille on your display to examine the cells. Press the same two chords again to return to the reading.

* Close — Leave this view and return to the screen that opened it.
* Return to text reading (Control+R or Control+Z then Control+V) — Return to the text at the selected musical position.
* Return to reading — Resume at the current position in the selected music.
* Show experimental Braille music (Control+Z then Control+V) — Switch from the reading text to generated music cells for this supported MusicXML measure.

## Practice notes, bookmarks and saved passages

Press Control+N in Reading to attach a reminder to the current beat. Control+W lets you revisit saved notes and bookmarks. For a whole range of measures, press Control+Y and select an existing passage or Save a new practice passage.

* Write your practice note — Type the reminder to attach to this position or the whole reading.
* Save note and return (Control+S) — Keep the reminder with the position or reading where you wrote it.
* Go to most recent bookmark (Control+H then Control+B) — Jump to the most recently added bookmark in this reading.
* Remove bookmark at [measure and beat] — Clear the bookmark at the named location while retaining any practice note there.
* Return to reading — Resume at the current position in the selected music.
* Save a new practice passage — Open a form for the passage name and first and last measures.
* Passage name — Use a name you will recognize in Saved practice passages.
* First measure number or label — Enter the printed measure number or label where the practice range starts.
* Last measure number or label — Enter the printed measure number or label where the practice range ends.
* Save passage (Control+S on Save practice passage) — Keep this named range in the reading’s passage list.
* Cancel and return to passages — Leave the new range unsaved and go back to the saved-passage list.
* Jump to this passage — Move the reading position to the first measure of the saved range.
* Play this passage — Play the saved measure range once.
* Loop this passage — Use the saved start and end measures as the practice loop.
* Remove this saved passage — Remove the named practice range. The underlying score stays in the reading.
* Return to passages — Go back to this reading’s named practice ranges.

## Loop measures

Press Control+U in Reading. Choose the range and number of passes, then the speed for the first and last passes. Set First measure and Last measure to the same number to loop one measure with the same speed, count-in, pause and repetition options. Press Control+S to keep the settings and return to Reading. Control+X starts the saved loop there.

* First measure — Set the start of the playback range.
* Last measure — Set the end of the playback range.
* Repetitions, 0 for until Stop — Enter a fixed pass count, or zero to keep repeating until you stop playback.
* Starting speed percent, 25 to 200 — Set the speed of the first pass as a percentage of the written tempo.
* Target speed percent, at least starting speed — Set the highest practice speed. An equal start and target keeps a constant tempo.
* Increase speed by this percent — Set each increment between the starting and target loop speed.
* Repetitions before each speed increase — Set how many passes play at each speed before the next increment.
* Pause between repetitions in seconds, 0 to 60 — Set the quiet interval between repeated passes.
* Count-in quarter-note clicks each repetition, 0 to 16 — Set the number of quarter-note clicks before each pass.
* Start loop — Save the entered range and begin repeating it.
* Save loop settings and return (Control+S) — Keep the loop without starting playback.
* Clear saved loop (Control+H then Control+D) — Forget the stored range and repetition settings for this reading.
* Return without changing loop settings — Leave the form and retain the previously saved loop.

## Sound and playback speed

Press Control+H then Control+S in Reading. To hear the piece at half its written tempo, for example, enter 50 in Playback speed percent and press Control+S. Sound and Sample instrument change what plays that part.

* Sound: [current choice] — Choose basic plucked tone, basic soft tone or instrument samples.
* Cancel — Leave the current dialog without confirming its proposed choice.
* Sample instrument: [current choice] — Follow the score’s assigned sound or select an instrument override.
* Playback speed percent, 25 to 200 — Set practice speed relative to the written tempo. A value of 100 uses the source tempo.
* Save speed and return (Control+S) — Apply the entered speed and return to your music.
* Return without changing speed — Leave the speed unchanged. Sound and instrument selections already made are retained.

## Reading exports, removal and file exchange

In Reading, expand Music details and files with F3 and Enter. This is where you can save a text copy, export the source, or review an editable copy of a supported score. To bring practice information in from Windows, expand Practice tools instead.

* Include practice notes — Include personal annotations in the exported readable text.
* Save readable text copy (Control+S) — Open Android’s destination chooser for the current text reading.
* Return to reading — Resume at the current position in the selected music.
* Remove reading — Confirm removal of the selected saved reading from this device.
* Keep reading — Remain in the current reading and cancel the proposed change.
* Create editable copy — Create a saved composition project from the reviewed MusicXML while retaining the original reading.
* Apply practice to this score — Merge the reviewed Windows practice information into the selected Android score.
* Cancel and return to the score — Leave the Windows practice preview without merging its notes or positions.
* Open file — Proceed to the file chooser from the temporary-reading prompt.
* Save current first — Save the temporary reading before opening Android’s file chooser.
* Leave without saving — Discard this temporary reading and return to Library.
* Save to Your readings — Keep the temporary reading and its practice work in the local library.

## Voice commands

In Reading, press Control+V to turn local listening on or off. To choose a microphone, use F3 and Enter on Voice and optional AI help and then Voice commands. The commands you can say are under [Spoken commands](#spoken-commands) in [Appendix B](#appendix-b-keyboard-and-braille-commands).

* Start listening and return to reading — Start the local command microphone and go back to the current part.
* Return to reading or library — Return to the open reading, or Library if there is no open reading.
* Microphone: [input] — Select the built-in confirmed input or Android’s automatic input.
* Cancel — Leave the current dialog without confirming its proposed choice.

## Written questions and answers

In Library or Reading, press Control+Q, type into Question and press Enter. Once a reply arrives, the answer screen lets you read it, save it with the original beat, or ask a follow-up.

* Question — Enter the written question you want to send.
* Send (Enter in the question field) — Submit the typed music question with its displayed context.
* Connection — Select or check the account or API key used for the written question.
* Start a new conversation — Begin a fresh written conversation after the current question finishes or is canceled.
* Last answer — Reopen the most recently stored reply.
* Return to library — Leave the current task and browse saved readings.
* Return to reading — Resume at the current position in the selected music.
* Save answer as a practice note at its original position — Attach the answer to the beat included with the question, even if you have since moved.
* Export this answer — Save the written reply as a text file through Android’s destination chooser.
* Ask a follow-up question — Return to the question field with this conversation available.
* Return to reading or library — Return to the open reading, or Library if there is no open reading.
* Cancel — Leave the current dialog without confirming its proposed choice.

## Connections, accounts and models

In the written question screen, use F3 and Enter on Connection. Select ChatGPT plan to sign in through a browser or API key to use your API account. Choose a model using the controls for the connection you selected.

* ChatGPT plan — Use an eligible signed-in ChatGPT account for text requests.
* API key — Use the separately configured API credential for text requests.
* API key settings — Open the local API credential and text-model settings.
* Continue with ChatGPT — Start sign-in through the browser.
* Choose model — Show the models available to the selected signed-in account.
* Account options — Choose a saved account, start another sign-in, or sign out.
* Manage ChatGPT usage — Open the provider’s usage page.
* Check connection — Test the selected connection without sending a music question.
* Return to composition — Go back to the composition you left to configure its connection.
* Return to question — Return to the typed-question field without sending the draft.
* Choose a saved account — Switch to a previously connected account on this device.
* Use a different account — Start browser sign-in for another ChatGPT account.
* Sign out — Disconnect the selected account on this device.
* Return to connection — Go back to the choice between a signed-in plan and an API key.
* Cancel — Leave the current dialog without confirming its proposed choice.
* Cancel sign-in and return — Stop waiting for browser sign-in and return to connection settings.
* Use selected model — Retain the highlighted model for subsequent requests.
* OpenAI API key — Enter a personal API credential or leave this field blank to retain a saved key.
* Model ID — Set the text model for this API connection.
* Save connection settings (Control+S) — Store the valid local key/model settings without sending a question.
* Load available models using the saved key — Request the text model list available to the current API credential.
* Remove the saved API key — Clear the credential stored by this installation.

## AI Teacher

Press Control+E in Library or Reading. Control+O connects the spoken teacher. Read the status to find out whether it is listening. Control+F pauses the microphone, Control+S resumes it, and Control+X ends the conversation.

* Audio model: [model ID] — Select the realtime audio model used for spoken sessions.
* Save model — Keep the realtime model ID entered for the spoken teacher.
* Cancel — Leave the current dialog without confirming its proposed choice.
* AI voice: [current voice] — Choose the spoken voice for the connected teacher.
* API key connection settings — Set the API credential used for the connection. The teacher chooses its audio model separately.
* Connect AI Teacher (Control+O) — Establish the realtime connection to the selected audio model.
* Resume microphone (Control+S) — Allow the connected spoken teacher to receive your next speaking turn.
* Pause microphone (Control+F) — Mute your input while keeping the current spoken teacher conversation.
* End conversation (Control+X) — Close the spoken AI session and release the microphone.
* Return to reading or library — Return to the open reading, or Library if there is no open reading.

## Composer projects

From Library or Reading press Control+C outside a text field. Choose a project by title with F3 and Enter. To begin a new one, press Control+H then Control+N and choose the first instrument.

* Learn by doing (Control+H then Control+L) — Choose a guided lesson or return to the practice copy where you left off.
* Resume [title] — Continue work on the named composition.
* Create a new composition (Control+N or Control+H then Control+N) — Select the project’s first instrument.
* Open file (Control+O) — Open your music. A project opens as an editable copy, a supported score or saved reading opens in Reading, and a PDF opens for repair.
* Open composition [title] — Reopen the named saved score for editing.
* Delete composition [title] — Ask to remove the selected local project and its lesson progress, if any.
* Keep composition — Dismiss the deletion confirmation and keep the project.
* Cancel — Leave the current dialog without confirming its proposed choice.

## Compose music

After you open a project, Compose music gives you access to its parts, your entry drafts and changes already accepted into the score. Press Control+D for a musical phrase, Control+E for entry fields or Control+R for a pending proposal. Use these keys outside a text field.

Open file (Control+O) — Open your music the same way you do in Library.

* Add guitar harmonic — Open the form for the base string, base fret, touching fret and duration.
* Describe music (Control+D) — Type notes, positions and markings as a phrase for local preview or connected interpretation.
* Braille music — Open experimental cell entry, review, export and exercises.
* Resume unfinished note entry (Control+E) — Open the saved note-entry fields so you can finish or correct them.
* Enter notes, chords or rests (Control+E) — Open the structured entry fields for a note, a simultaneous chord or silence.
* Review proposed changes (Control+R outside editable fields) — Read the pending changes before accepting them.
* Resume unfinished instrument markings — Reopen the saved markings draft for the event it belongs to.
* Discard unfinished marking choices — Review the confirmation for clearing an unaccepted marking draft.
* Discard draft — Confirm that the pending marking selections can be cleared.
* Keep draft — Dismiss the confirmation and retain the unfinished markings.
* Start a fresh music entry (Control+H then Control+F) — Start new structured entry and review a confirmation if it would replace unfinished fields.
* Read added music as normal text (Control+H then Control+T) — Read the accepted notes and expression boundaries as an ordinary text report.
* Read or edit applied events (Control+H then Control+V) — Select an accepted note, chord or rest to inspect or edit.
* Choose current part — Direct the next entry to an existing instrument in this score.
* Score settings — Change the project title, key, meter, tempo, length or pickup through review.
* Nashville major tonic (F3 and Enter on Compose music) — Choose the major-key center called 1 for number-chord entry. Review and accept the choice; it does not change the score key signature.
* Clear Nashville major tonic (F3 and Enter on Nashville major tonic) — Review removal of the number-chord key center. Accepted notes and the written key signature stay in the score.
* Expression over a passage (Control+H then Control+P) — Prepare a crescendo, diminuendo, pedal or slur over a specified range.
* Measure tools (Control+H then Control+M) — Prepare an insert, copy or removal of measures.
* Parts and instruments — Add or change a part, its instrument, tuning or capo.
* AI Teacher about this composition — Start a spoken question with the current composition as context.
* Playback and looping (Control+P in Composer) — Choose how much to play, its speed and whether the passage repeats.
* Stop music (Control+X or Control+H then Control+X) — Stop the music the composer is playing.
* Undo applied change (Control+Z) — Reverse the latest applied edit within this session.
* Redo applied change (Control+Y) — Restore an edit that was undone in this session.
* Save project on this device (Control+S) — Store the editable score and its unfinished work in Composer projects.
* Export Android composer project (F3 to this button on Compose music, then Enter) — Keep an editable backup, including unfinished work.
* Export applied music as MusicXML (Control+H then Control+E) — Write applied notation for a compatible score reader or editor.
* Export applied music as Guitar Pro — Prepare a Guitar Pro companion, MusicXML master and format report.
* Export applied music as readable text — Write a text report of the applied score for reading outside SpeakTab.
* Learn by doing (Control+H then Control+L) — Choose a guided lesson or return to the practice copy where you left off.
* How to compose — Open topic help for entering, reviewing and saving music.
* Composer projects — Browse saved editable scores or start another project.
* Return to reading or library — Return to the open reading, or Library if there is no open reading.
* Read ChatGPT composition replies — Open the saved replies for the current composition request.
* Connection and ChatGPT models — Keep the current composition draft and open text-connection and model settings.
* Cancel — Leave the current dialog without confirming its proposed choice.

## Music description, conversation and review

Press Control+D in Composer and enter a phrase in Music description. Control+Enter previews the phrase. In Review composition changes, Control+Enter accepts the proposal. To revise the wording, press Control+H then Control+J. Interpret with the selected ChatGPT connection sends a separate request.

* Music description — Enter a musical instruction for preview.
* Preview musical instructions (Control+Enter in Describe music) — Interpret a supported local phrase and show the proposed score change.
* Interpret with the selected ChatGPT connection — Send a description through the selected connection for interpretation and review.
* Review proposed changes (Control+R outside editable fields) — Read the pending changes before accepting them.
* Save description and return — Keep the editable wording for later without applying a change.
* How to compose — Open topic help for entering, reviewing and saving music.
* Cancel interpretation and keep reply — Stop the interpretation request and retain text received so far.
* Your reply to ChatGPT — Type a clarification about the pending interpretation.
* Send reply to ChatGPT — Submit your answer to the composer’s pending clarification.
* Start a new composition request — Start another composition discussion while keeping the applied score.
* Save reply and return to composer — Keep the composition conversation and return to the project.
* Accept these changes (Control+Enter on Review) — Apply the score changes displayed in the review.
* Cancel proposal and keep entry (Control+H then Control+J) — Discard the preview and keep the entry behind it for revision.
* Return to composer without applying — Leave review with the displayed changes unaccepted.

## Note entry and guitar harmonics

Press Control+E in Composer and select the pitch or rest, measure, beat and duration. A fretted part can use string and fret numbers. To write a harmonic in a Guitar part, open Add guitar harmonic with F3 and Enter and supply both its base and touching fret.

* Replace unfinished entry — Clear the previous entry draft so you can start the new one.
* Keep unfinished entry — Retain the existing event-entry draft when a new entry would replace it.
* Measure — Enter the bar number where this event begins.
* Beat in quarter-note units — Enter the starting position, counting one unit per quarter note.
* Duration such as quarter dotted half or eighth triplet — Set the event’s written length.
* Choose a percussion sound — Select a named unpitched instrument for the current entry.
* Cancel — Leave the current dialog without confirming its proposed choice.
* Staff 1 or 2 for piano and harp — Select the notation staff that receives the event.
* Voice 1 to 4 — Choose the independent rhythmic line on the selected staff.
* Lyric for this note or chord optional — Attach a word or syllable to this note or chord. Leave this field blank for a rest.
* Written direction optional — Attach optional performance words to the entered note or chord.
* Dynamic marking optional — Set the written loudness at this note, such as p, mf or f.
* Articulation optional — Set the attack or separation for this event, such as staccato or tenuto.
* Vibrato optional slight or wide — Set the pitch variation for a supported pitched event.
* Connection from preceding fretted note optional — On the second note of a pair, specify a hammer-on, pull-off or slide from the first note on the same string.
* Preview this entry (Control+H then Control+U) — Read the proposed event before adding it to the score.
* Save unfinished entry and return — Keep the event fields for later without adding an event to the score.
* Harmonic type: natural or artificial — Choose an open-string natural harmonic or a fretted artificial harmonic.
* Harmonic string — Enter the numbered string for the harmonic.
* Harmonic base fret — Enter the fret held by the fretting hand, or zero for an open base string.
* Harmonic touching fret — Enter the actual fret touched for the overtone.
* Harmonic duration — Enter how long the sounding note lasts.
* Preview harmonic — Review the note and sounding overtone implied by the entered string and frets.
* Keep harmonic choices and return — Retain the entered string, frets and duration without applying a harmonic.

The note field is named for the active instrument. Enter note names such as C4, supplied string–fret pairs on a fretted part, rest for silence, or a named percussion sound. F3 reaches the field and Enter starts editing.

## Score, part and time-signature settings

In Compose music, use F3 and Enter on Score settings for the opening meter, key or tempo. Open Parts and instruments for an instrument’s tuning or capo. For a meter change later in the piece, press Control+H then Control+M and choose Time signature at a measure.

* Score title — Set the name of the editable composition.
* Time signature such as 4/4 — Set the opening meter.
* Tempo in quarter notes per minute — Set the quarter-note playback pulse for the composition.
* Number of measures 1 to 500 — Set the score length. A change that would remove entered notes needs correction.
* Key such as C major or A minor — Set the written key signature.
* Pickup length in quarter notes, 0 for none — Set a shortened opening measure in quarter-note units, or use zero for a full bar.
* Preview score settings — Review the score-wide settings before committing them.
* Return without applying settings — Leave the score settings without accepting them.
* Add a pitched part — Name a new part, choose its instrument and review the proposed addition.
* Return to composer — Go back to the current project.
* Replace unfinished part settings — Start a settings draft for the selected part and replace the previous unfinished settings.
* Keep unfinished settings — Keep the pending part settings when another part would replace that draft.
* Part name — Enter the instrument or singer name used to identify this part in the score.
* Instrument: [instrument] — Choose the part’s instrument and its default tuning.
* Tuning with string 1 first separated by spaces — Enter each open string’s pitch in string-number order, starting with string 1.
* Capo 0 to 12 — Set the capo fret used to calculate pitches from fretted entries. Zero selects no capo.
* Write as standard staff notation — Select written staff notation for the fretted part.
* Cancel — Leave the current dialog without confirming its proposed choice.
* Preview part settings — Review the proposed instrument, tuning, name and capo for this part.
* Propose removing this part and its notes — Review removal of the chosen instrument and its applied music.
* Return to parts without applying — Go back to the parts list and leave the proposed settings unaccepted.
* Measure for the time signature — Set the first measure that should use the new meter.
* Time signature such as 2/4 — Enter the meter that should take effect at this measure.
* Preview time signature — Check where the new meter starts and whether the proposed change fits.
* Return to measure tools — Go back to measure tools.

## Applied events, ties and written markings

From Composer, press Control+H then Control+V, select the event with F3 and Enter, and listen to its part, position and pitches. Edit note ties works on individual pitches. On a supported bowed-string or harp event, Control+H then Control+G opens Instrument markings.

* Previous event page — Move back to the preceding page of applied events in a long project.
* Next event page — Move forward to the next page of applied events in a long project.
* Read complete applied score — Open a text report of all accepted parts and events.
* Return to composer — Go back to the current project.
* Edit this event — Load the selected applied event into the entry form for a reviewed replacement.
* Edit note ties — Choose an individual pitched note to connect to or separate from its continuation.
* Instrument markings (Control+H then Control+G) — Review written bow, finger, string or harp indications for a selected event.
* Propose removing this event — Review deletion of the selected note, chord or rest.
* Play this measure — Hear the entire measure containing the selected event, starting at its beginning, for that event’s instrument part.
* Return to applied events — Go back to the list of accepted events to inspect a different one.
* Remove tie forward from [pitch] — Propose separating the named pitch from its tied continuation.
* Tie forward from [pitch] — Propose connecting the selected pitch to its matching continuation.
* Remove incoming tie to [pitch] — Propose ending the tie from the preceding event to the named pitch.
* Return to selected event — Review the selected event again after inspecting its ties.
* Start new choices — Begin a markings draft for the selected event in place of the previous unfinished choices.
* Keep unfinished choices — Preserve the current markings draft instead of starting choices on another event.
* Written direction for this event — Attach written performance words to the selected event.
* Bow direction: [mark] — Choose up bow, down bow or no written bow mark.
* Cancel — Leave the current dialog without confirming its proposed choice.
* Write a seven-pedal harp diagram at this event — Toggle the seven written pedal-position choices for the selected harp event.
* Pedal diagram settings — When the harp diagram is selected, expand this group to choose each pedal’s flat, natural or sharp position.
* Preview instrument markings — Check the selected event and written markings before accepting them.
* Save unfinished markings and return — Keep the marking selections as a draft without changing the applied event.

Each pitch in a supported bowed-string chord has a finger field (0–4 or blank) and a written string field (1–4 or blank). In a harp diagram each named pedal, in D, C, B, E, F, G, A order, offers Flat, Natural or Sharp. Each choice changes the pending markings until review.

## Expressions and measure operations

In Composer, press Control+H then Control+P to mark an expression spanning a passage. Control+H then Control+M opens Measure tools to change the measure layout. Each operation has a preview. Check its start and end before accepting.

* Expression kind crescendo diminuendo pedal or slur — Choose which written expression will span the entered range.
* Start measure — Set the measure where the expression begins.
* Start beat — Set the starting position within the expression’s first measure.
* End measure — Set the measure where the expression ends.
* End beat — Enter the final beat position for the expression.
* Staff — Select the notation staff on which this expression belongs.
* Voice — Choose the rhythmic line to which the expression belongs.
* Starting dynamic for crescendo or diminuendo — Set the loudness at the beginning of the gradual change.
* Ending dynamic for crescendo or diminuendo — Set the loudness at the end of the gradual change.
* Preview new expression — Read the proposed span and endpoints before accepting an expression.
* Propose removing expression [range] — Review deletion of the expression identified by its part and range.
* Keep expression choices and return — Leave expression entry with its unfinished selections available.
* First source measure — Set the start of the measures to copy, insert before or delete.
* Last source measure — Set the end of the source range.
* Destination first measure for copy — Set where the copied passage begins.
* Preview [measure operation] — Check the measure operation and its affected range before applying it.
* Time signature at a measure — Specify a meter change beginning at the named measure.
* Keep measure choices and return — Save the pending measure-tool selections without changing the score.

Only the copy operation uses Destination first measure for copy. Insertion and deletion act on the source range.

## Composition playback and exports

On Compose music, press Control+P for Playback and looping. Set First measure and Last measure, then choose Play applied composition (Control+H then Control+A) to hear the music. Return to Compose music for the export controls. Export applied music as MusicXML saves the notation. Export applied music as Guitar Pro offers the playable companion, its MusicXML master or both together.

* First measure — Set the start of the playback range.
* Last measure — Set the end of the playback range.
* Starting speed percent 25 to 200 — Set the speed of the first pass as a percentage of the written tempo.
* Repetitions 0 for until Stop — Enter a fixed pass count, or zero to keep repeating until you stop playback.
* Target speed percent at least starting speed — Set the highest practice speed. An equal start and target keeps a constant tempo.
* Increase speed by this percent — Set each increment between the starting and target loop speed.
* Repetitions before each speed increase — Set how many passes play at each speed before the next increment.
* Pause between repetitions in seconds — Set the quiet interval between repeated passes.
* Count-in quarter-note clicks each repetition — Set the number of quarter-note clicks before each pass.
* Play applied composition (Control+H then Control+A) — Audition accepted music using the selected measure range, repeats and practice speeds.
* Stop music (Control+X or Control+H then Control+X) — Stop the music the composer is playing.
* Current playback status — Read whether audio is preparing, playing or stopped.
* Return to composer — Go back to the current project.
* Export applied MusicXML — Confirm export of accepted notation while retaining unfinished forms in the project.
* Return to finish composing — Cancel the applied-only export so you can complete the unfinished work.
* Export applied music — Confirm preparation of the accepted score despite unfinished work.
* Save Guitar Pro file — Choose a destination for the playable GP companion.
* Save MusicXML master — Keep the notation master separately from its GP companion.
* Save Guitar Pro and MusicXML together — Create one ZIP with both score formats and the format report.

## Braille music entry, translation and exercises

On Compose music, use F3 and Enter on Braille music. Enter your own passage in Braille music cells or numbered dots, or choose Translate MusicXML to Braille music to examine the experimental output for a supported score. Choose Learn Braille music to try checked exercises.

* Play the last complete note as you type — Toggle the audio cue for the latest complete Braille note during entry.
* Use computer Braille input — Interpret Perkins-keyboard input as six-dot computer Braille.
* Preview Braille passage — Parse the entered cells and show the proposed pitches, rhythm, staff and voice for review.
* Check exercise — Compare the answer with the expected music and locate its first difference.
* Close — Leave this view and return to the screen that opened it.
* Show example answer — Read the exercise’s worked passage for comparison.
* Hear passage — Audition the music parsed from the current Braille cells.
* Stop passage audio — Stop the Braille passage audition.
* Show entered Braille cells — Inspect the exact six-dot cells entered in the Braille field.
* Save entered music as BRF — Write the entered cells to a Braille Ready Format file.
* Translate MusicXML to Braille music — Open your score for an experimental music Braille translation. This command reads supported MusicXML.
* Braille music signs — Consult the dot patterns used in the entry or exercise.
* Braille music course — Read the sequence of music Braille lessons.
* Learn Braille music — Choose a Braille exercise and compare your answer with its expected passage.
* Choose another Braille music exercise — Return to the exercise titles and start another checked passage.
* Return to Composer — Go back to the current project.
* Return to Braille music — Leave the exercise or reference and reopen Braille entry for the project.

Translated music has separate controls. Save translated music as BRF writes the generated cells in Android’s destination chooser. Close translated music returns to entry. Close entered Braille music returns from a preview of cells you entered yourself.

## PDF and score repair

Open a printed score from Library or Reading with Control+O. A PDF opens the repair screen. To resume an earlier job or repair a damaged MusicXML score, open PDF and score repair (Control+H then Control+I) and choose Open saved repair progress or Choose a PDF or MusicXML to repair. On the repair screen, review Connection and repair model. Start or continue ChatGPT repair sends the request.

* Choose a PDF or MusicXML to repair — Open Android’s file chooser for the original source.
* Return to current repair — Reopen the saved recovery that was last active.
* Open saved repair progress — List previously started repairs by original source.
* Use ChatGPT website prompts — Prepare files and instructions for manual website use.
* PDF repair instructions — Read the recovery workflow and output formats.
* Repaired score format: [format] — Select the preferred output for the repair, such as notation or a text chart.
* What ChatGPT should recover or repair — Describe the music to recover and anything uncertain in the source.
* Repair is running; read progress — Inspect work already received while the request continues.
* Start or continue ChatGPT repair — Send the next recovery work, resuming received pages when reopening an existing repair.
* Cancel repair and retain received work — Stop the outstanding network request and keep already received pages.
* Read repair conversation or send a concern — Review the saved discussion and enter a question or score correction.
* Rebuild saved reading locally — Combine received passages into a reading without sending another AI request.
* Open recovered score in reader — Read the assembled result. When prompted, select the part you want to inspect.
* Open returned Guitar Pro score — Read a GP file received through the website repair workflow.
* Open returned text chart — Read the separate text chart returned by the website.
* Inspect an individual saved passage — Read coverage information for one original page and open its provisional passage.
* Export recovered score and reports — Open the choices for recovered music, coverage, source and companion formats.
* Import a returned website score — Select a recovered file from device storage and attach it to the saved repair.
* ChatGPT website prompts for this original — Prepare instructions and copies of this repair’s files for manual website attachment.
* Connection and repair model — Choose the account or key and model for score repair.
* Open another saved repair — Choose a different original and reopen its dashboard.
* Keep current format — Dismiss the requested-format choices and preserve the previous repair format.
* Choose a new original — Open the file chooser for another score or PDF to repair.
* Return to score, keep repair available — Go back to the active reading and retain this repair’s saved progress.
* Main library, keep repair available — Go back to Library with the saved recovery still available.
* Open previous result — Read the last assembled result while newer passages await assembly.
* Rebuild first — Assemble newly received passages before opening the reading.
* Keep current score — Leave the existing reading open without replacing it with an older or provisional result.

If you opened connection settings from a repair, press F3 to Return to PDF repair and Enter to restore that repair’s controls.

## Repair conversation, passages and exports

In an open repair, choose Read repair conversation or send a concern to discuss what is missing. Inspect an individual saved passage lets you check a source page. Export recovered score and reports offers separate files for the assembled music, original and coverage report.

* Message to ChatGPT repair — Enter a question or explain a correction to the recovered score.
* Send repair message — Discuss the source with the model and keep the conversation alongside the repair.
* Repair score using this conversation — Request a new correction using the saved concerns, original and current draft.
* Refresh repair conversation — Reload the most recently saved repair discussion without changing recovered music.
* Cancel current repair request — Stop the outstanding request and retain work already received.
* Export repair conversation — Save the discussion and any unsent repair message in a text file.
* Return to repair controls — Go back to the selected repair and its saved progress.
* Original page [number and status] — Inspect recovery status and saved music from this particular source page.
* Open this provisional passage in reader — Read just the selected page before deciding whether its coverage is sufficient.
* Export recovered MusicXML or chart — Save the assembled notation or the received text chart.
* Export recovered Guitar Pro copy — Save the Guitar Pro companion when the recovery has one.
* Export MusicXML and Guitar Pro together — Save the paired score formats in one archive.
* Export coverage and format report — Keep the record of recovered pages, omissions, uncertainty and format checks.
* Export original source copy — Keep a separate copy of the original used for the recovery.

## Website repair and instructions

From PDF and score repair choose Use ChatGPT website prompts. In a saved repair choose ChatGPT website prompts for this original. SpeakTab prepares a request and attachment files. You choose them in the browser, then bring the returned music back to the same repair.

* Copy request to clipboard — Put the prepared instructions on the clipboard for pasting on the website.
* Export prepared request as text — Save the repair instructions in a text file you can review before sending.
* Open ChatGPT website — Open the browser so you can attach the files and send the prepared request yourself.
* Export current draft for website attachment — Choose a destination for the current repair draft to attach with the original.
* Export original for website attachment — Choose a destination for the original to attach on the external website.
* Import returned website score — Select the file recovered on the website and associate it with this repair.
* Return to repair controls — Go back to the selected repair and its saved progress.

## Guided lessons

Press Control+H then Control+L where Learn by doing is available. Select a lesson with F3 and Enter. You work on the lesson’s own reading or score. Control+H then Control+O opens the current activity, and Control+H then Control+C asks the lesson to check your work.

* Braille music course — Read the sequence of music Braille lessons.

Choose a topic with F3 and Enter. Its title tells you what the directions cover.

Piano wording lengths and separate rhythms

Guitar strums harmonics hammer ons pull offs and slides

Dynamics directions vocal lyrics and other instruments

Read and answer composition questions

Repairing a PDF or a damaged MusicXML score

Finding a particular kind of marking

Adding vibrato you can hear

Named percussion sounds and pitched timpani

Expressions across a passage

Inserting copying and deleting measures

Exporting a real Guitar Pro companion

MusicXML import and reading exchange

Try short spoken commands

Opening your own music

* Return to reading or library — Return to the open reading, or Library if there is no open reading.
* Continue lesson (Control+H then Control+C) — Resume the lesson's existing practice copy, or advance past an introductory instruction on the lesson panel.
* Start a fresh practice copy — Restart this guided lesson with separate music and retain the earlier practice copy.
* Cancel — Leave the current dialog without confirming its proposed choice.
* Check this step and continue (Control+H then Control+C) — Check the current practice work and move on when it meets the lesson’s condition.
* Open this step's task (Control+H then Control+O) — Move from the lesson instructions to the real control used by this step.
* Put lesson example in description — Copy the example into the editable description so you can inspect it before preview.
* Pause lesson (Control+H then Control+Q) — Retain progress and hide the lesson prompts.
* Choose another lesson — Return to the lesson list after completing the current task.
* Return to your practice work — Close the lesson instructions and reopen its saved reading or composition.
* Return to library — Leave the current task and browse saved readings.
* Return to lessons (Control+H then Control+R) — Leave the topic and browse the guided lesson list again.
* Save and continue — Keep the temporary reading before entering the lesson’s separate practice work.
* Keep this reading open — Cancel the switch to lesson work so a temporary reading stays on screen.

## Help, complete guide and keyboard diagnostics

From Library use F3 and Enter on Help and testing. From Reading, expand Learning and settings first. For shortcuts that work on your current screen, press Control+K. Press it again to close Keyboard help.

* Learn by doing (Control+H then Control+L) — Choose a guided lesson or return to the practice copy where you left off.
* Braille music course — Read the sequence of music Braille lessons.
* Complete Android guide — Read the complete Android user guide inside SpeakTab.

Choose a topic with F3 and Enter. Its title tells you what the directions cover.

How do I move through music?

Practice note or musical note?

How do I hear or repeat a passage?

How do I keep my work?

Voice commands or AI Teacher?

A button or shortcut does not work

* Keyboard check — Inspect the key events the device sends to SpeakTab.
* Return to reading or library — Return to the open reading, or Library if there is no open reading.
* More help topics — Return to the list of task questions.
* Close keyboard help (Control+K) — Return focus to the screen from which you requested shortcuts.
* Contents — Choose a chapter by name.
* Previous chapter — Read the preceding major topic.
* Next chapter — Read the following major topic.
* Help and testing — Open the user guide, help topics, lessons and keyboard checks.
* Detailed Go input events — Inspect which key and text events reached the Go entry screen.
* Return to Keyboard check — Leave the detailed Go event list and return to the keyboard diagnostic.

In Keyboard help, Show shortcuts for all screens expands the list. Show shortcuts for this screen restores the current scope. Show Braille dot numbers and Hide Braille dot numbers change the key descriptions. Press Control+K to close help.

In the complete guide, Contents lists each chapter by title, including the appendices. Select a name with F3 and Enter. Android Back returns to the chapter list and restores focus to its name.

## Composer help

On Compose music choose How to compose with F3 and Enter. Select a topic when you want an example, or choose Learn by doing for a practice project with feedback.

* Learn by doing (Control+H then Control+L) — Choose a guided lesson or return to the practice copy where you left off.
* Braille music — Open experimental cell entry, review, export and exercises.

Choose a topic with F3 and Enter. Its title tells you what the directions cover.

Different ways to write the same music

Enter a passage in quick form

Extended and slash chords

Nashville number chords

Adding vibrato you can hear

Named percussion sounds and pitched timpani

Expressions across a passage

Inserting copying and deleting measures

Exporting a real Guitar Pro companion

Starting positions and separate rhythms

Writing note lengths in different ways

Choosing exact pitches or a named chord

Natural and artificial harmonics

Hammer ons pull offs and slides

Dynamics and articulation on every pitched part

A vocal line with lyrics and changing dynamics

Read and answer composition questions

String pairs repeated chords and strums

Worked examples for the other instruments

Enter a note chord or rest

What do part staff and voice mean?

Describe a musical phrase

Preview accept cancel or Undo?

Add written instrument markings

Save export or reopen a composition

* Return to composer — Go back to the current project.
* More composition help — Return to the list of composition topics.

# Appendix B. Keyboard and Braille commands

Find the screen where you want to use a key. Control+E, for example, opens the spoken teacher in Reading and opens note entry in Composer. While typing, your keyboard’s usual editing keys take precedence.

For Control+L, hold Control and enter L. For Control+Z then Control+B, release the first chord before pressing the second. Complete both within ten seconds. On a Braille keyboard, enter the letter dots with Control. Leave out the space bar.

## Library and Reading screens

* Control+O — Open your music. The button is Open file in Library or Reading’s Music details and files. It also opens from Composer projects and Compose music. The file determines which screen opens next.
* Control+Q — Open the screen for typing a question to ChatGPT.
* Control+C — Open Composer projects from Library or Reading outside a text field.
* Control+E — Open AI Teacher to ask questions aloud.

## Reading music

* Control+J — Move to the previous beat.
* Control+L — Move to the next beat.
* Control+P — Move to the previous measure.
* Control+M — Move to the next measure.
* Control+Left Arrow — Move to the previous beat.
* Control+Right Arrow — Move to the next beat.
* Control+Up Arrow — Move to the previous measure.
* Control+Down Arrow — Move to the next measure.
* Control+G — Open Go to measure and beat.
* Control+R — Return to the music text at your current place.
* Control+I — Switch between note names with playing positions and short string-fret pairs. Where a beat has no string and fret information, you still see its notes.
* Control+T — Open Reading information. For fretted parts, it includes any supplied tuning and capo.
* F3 then Enter on Music details and files, then F3 then Enter on Nashville numbers — Choose how supplied chord names appear as Nashville numbers.
* Control+S — Save the current reading and its practice work. For a temporary reading, this adds its title to Library under Your readings.

## Two-step music commands in Reading

* Control+Z then Control+B — Go to the beginning of this music part.
* Control+Z then Control+T — Go to the end of this music part.
* Control+Z then Control+E — Open Full explanation of this beat.
* Control+Z then Control+L — Read supplied lyrics at this beat.
* Control+Z then Control+N — Move to the next supplied chord change.
* Control+Z then Control+P — Move to the previous supplied chord change.
* Control+Z then Control+M — Move to the next supplied marking.
* Control+Z then Control+J — Move to the previous supplied marking.
* Control+Z then Control+V — Switch between the main text reading and experimental Braille music output for the current measure of an open MusicXML score.
* Escape — Cancel the pending sequence. Finish both chords within ten seconds, outside editable fields.
* Control+Z then Control+D — Move to the next supplied dynamic. The search wraps within the part.
* Control+Z then Control+F — Move to the previous supplied dynamic. The search wraps within the part.
* Control+Z then Control+S — Open Find musical markings and choose a type.

## Practice notes and bookmarks in Reading

* Control+N — Write a practice note at your current place, or edit it.
* Control+B — Bookmark your current place. Press again here to remove it.
* Control+F — Move to the next place with a practice note.
* Control+W — Open the list of bookmarks and places with practice notes.

## Playing and repeating music in Reading

* F3 then Enter from the score — Toggle Follow playback. Text follows by beat and experimental Braille follows by measure.
* Control+D — Play music from your current place. Press again to stop.
* Control+U — Open settings for repeating a range of measures.
* Control+X — Start the saved loop, or stop music that is playing.
* Control+Y — Open your saved, named ranges of measures.

## Voice commands in Reading

* Control+V — Start listening for spoken commands. Press again to stop listening.

## AI Teacher screen

* Control+O — Connect AI Teacher using your saved API key.
* Control+S — Turn on the microphone so you can ask a question.
* Control+F — Pause the microphone while keeping the spoken conversation open. Control+S resumes listening.
* Control+X — End the conversation and turn off the microphone.

## Composer when you are not typing

* Control+N — Create a new composition.
* Control+E — Enter musical notes, chords or rests.
* Control+D — Open Describe music to write a musical instruction.
* F3 then Enter on Nashville major tonic — Choose the key center for number-chord entry. Review and accept it before using Describe music.
* Control+R — Review the changes you have prepared.
* Control+P — Open playback and repeat settings for your composition.
* Control+X — Stop music playback.
* Control+Z — Undo the last change to your music.
* Control+Y — Redo the change you just undid.

## Saving and opening Composer projects

* Control+S — Save the composition and your unfinished work.
* Control+O — Open file in Composer projects or Compose music. An exported Android project opens as an editable copy. Other supported files open in Reading or repair.

## Describe music screen

* Control+Enter — Preview your musical instruction without changing the music.

## Review composition changes screen

* Control+Enter — Accept the changes shown here and save the updated music.

## ChatGPT question field

* Enter — Send the question you have typed.

## Practice note editing screen

* Control+S — Save the practice note and return to reading music.

## When typing text

* Control+A — Select all text in the field.
* Control+C — Copy the selected text.
* Control+V — Paste text from the clipboard.

## BrailleSense navigation key reference

* F3 — Move to the next control.
* Space+F3 — Move to the previous control.
* Enter — Activate the selected button, or open a text field for editing.
* F4 or Space+E — Go back to the previous screen.

## Opening and closing keyboard help

* Control+K — Open keyboard help. Press again to close it. To read the in-app manual, use F3 and Enter in Library to open Help and testing, then Complete Android guide. Choose the chapter from Contents. F4 or Space+E returns to its entry.

## Braille letter dots

* A — dots 1.
* B — dots 1-2.
* C — dots 1-4.
* D — dots 1-4-5.
* E — dots 1-5.
* F — dots 1-2-4.
* G — dots 1-2-4-5.
* H — dots 1-2-5.
* I — dots 2-4.
* J — dots 2-4-5.
* K — dots 1-3.
* L — dots 1-2-3.
* M — dots 1-3-4.
* N — dots 1-3-4-5.
* O — dots 1-3-5.
* P — dots 1-2-3-4.
* Q — dots 1-2-3-4-5.
* R — dots 1-2-3-5.
* S — dots 2-3-4.
* T — dots 2-3-4-5.
* U — dots 1-3-6.
* V — dots 1-2-3-6.
* W — dots 2-4-5-6.
* X — dots 1-3-4-6.
* Y — dots 1-3-4-5-6.
* Z — dots 1-3-5-6.

## Two-step shortcuts for app actions

Press Control+H, release the chord, then press the second Control chord within ten seconds. These actions work outside text fields. Escape cancels. Control+H then Control+H lists the buttons available on the current screen. Choose one with F3 and Enter. Control+K opens keyboard help.

* Control+H then Control+L — Open Learn by doing from Library, Reading, Help and testing, Composer projects, Compose music or How to compose. Select a lesson to begin or reopen its practice copy.
* Control+H then Control+O — Open the current activity from the lesson panel. After doing the task, use Control+H then Control+C to check it.
* Control+H then Control+C — On an active lesson panel, continue an introductory step or check your practice work. A successful check advances the lesson or completes its final step. An unmet condition leaves the current step open with feedback.
* Control+H then Control+Q — On an active lesson panel, pause the instructions and keep your place and practice work. Resume from Learn by doing.
* Control+H then Control+N — Open Instrument for the first part to create a score. This works outside text fields while SpeakTab is ready for another action, including in Library, Reading or Composer. Cancel leaves the current project in place.
* Control+H then Control+B — From Reading’s Practice tools or Bookmarks and notes, move to the most recently added bookmark in this reading. The bookmark choice in the list appears once a bookmark exists.
* Control+H then Control+X — In Reading’s Playback and looping group, on Compose music or on Composition playback and looping, stop audio that is preparing or playing. The current score and saved loop settings are retained.
* Control+H then Control+S — From Reading, open Sound and playback speed to change the sound source, sample instrument or practice speed for playback.
* Control+H then Control+D — On Loop measures, remove this reading’s saved loop settings. Clear saved loop appears only after settings have been saved for this reading.
* Control+H then Control+F — On Compose music, open a fresh note-entry form. If entry work would be replaced, review the Replace unfinished entry and Keep unfinished entry choices before continuing.
* Control+H then Control+U — In Enter notes, chords or rests, leave the field you were editing and preview the entered event. A valid entry opens its review. Invalid input remains available to correct.
* Control+H then Control+J — On Review composition changes, cancel the pending proposal while retaining the entry that produced it. The applied score is unchanged.
* Control+H then Control+A — On Composition playback and looping, play the applied score over the selected measure range using the displayed playback settings.
* Control+H then Control+E — From Reading, open Export readable reading to write a text copy. On Compose music, export applied music as MusicXML. If unfinished work is present, review the applied-only export choice.
* Control+H then Control+M — On Compose music, open Measure tools. Choose the source range and operation, then preview an insertion, copy or deletion before it changes the score.
* Control+H then Control+P — On Compose music, open Expression over a passage. Enter the kind and endpoints, then preview the written change.
* Control+H then Control+V — On Compose music, open Applied composition events. Select an applied event to read it, edit it or propose its removal.
* Control+H then Control+T — On Compose music, open Added music as normal text. Read the applied score, including its notes and expression boundaries.
* Control+H then Control+G — On Selected composition event, open Instrument markings for an applied Violin, Viola, Cello or Harp event. The fields depend on the part. Preview the markings before accepting them.
* Control+H then Control+I — From Library or Reading, open PDF and score repair. Choose a PDF or MusicXML original, continue saved work or prepare a website request.
* Control+H then Control+R — From an information topic opened in Learn by doing, return to the lesson list and choose another topic or lesson.
* Control+H then Control+W — From Reading’s Music details and files, request removal of this saved reading. Review Remove reading or Keep reading. A temporary reading has no saved library entry to remove.
* Control+H then Control+Y — Outside a text field while SpeakTab is ready for another action, return to Library. If the active reading is temporary, respond to the save prompt. If Library is already open, SpeakTab reports that you are there.

## Spoken commands

From Reading, press Control+V and wait for the microphone’s ready message. Say “SpeakTab start”, then speak one command and pause. Say “SpeakTab stop” to pause commands while leaving the microphone on, or “SpeakTab stop listening” to switch it off. While commands are active, you can also say “Speak tab” before a command.

### Moving through a part

“Next beat” and “previous beat” move one readable position. “Next measure” and “previous measure” move by measure.

“Go to beginning” and “go to end” stop playback and select the first or last position of the part. The accepted longer forms are “go to the beginning”, “go to beginning of music”, “go to the beginning of the music”, “go to the end”, “go to end of music” and “go to the end of the music”.

“Read music” or “read current music” returns attention to the text at your position.

### Jumping to a measure, beat or bookmark

Say “go to measure four” or “go to bar four” for the first position of measure 4. For a particular beat, say “go to measure four beat three” or “go to measure four and beat three”.

Say decimal digits separately after the word point. “Go to measure four beat three point two five” selects measure 4, beat 3.25 if it exists. Use Control+G for printed measure labels that are not numbers.

“Next bookmark” and “previous bookmark” move in score order. “Go to most recent bookmark” goes to the last one you added.

### Playing and repeating

“Play music” or “play” starts at your place. Saying it again while music is playing lets playback continue. “Play this beat” plays just that beat. “Play this measure” plays from your position to the end of the measure.

“Stop”, “stop music” and “stop loop” stop playback and retain saved loop settings. “Start loop” plays the saved loop when playback is stopped.

“Loop settings” opens the loop form. “Voice commands help” opens the list of phrases. Both actions stop command listening. To begin again, return to Reading and press Control+V.

# Appendix C. Guided practice lessons

From Library, Reading or Composer, press Control+H then Control+L for Learn by doing. Choose a lesson with F3 and Enter. Each lesson supplies its own music and remembers your place. If you resume a lesson, read the current activity before changing the score.

Control+H then Control+O opens the task named in the lesson. After doing it, press Control+H then Control+C from the lesson panel. SpeakTab checks the practice copy or advances an instruction that asks only for reading. If the check asks you to try again, read its feedback. Control+H then Control+Q pauses the lesson and keeps your work.

## Read your first score

### Meet the Reading screen

From the lesson panel, press Control+H then Control+O to open the example. Find the current location immediately before the music text. Read its measure, beat and note.

The two-measure melody starts on middle C (C4), a quarter note at measure 1, beat 1.

### Move one beat

Press Control+L for Next beat. Compare the note and location with the ones you just read.

You reach D4 at measure 1, beat 2. Control+J takes you back one beat if you overshoot.

### Move one measure

Press Control+M for Next measure. To move a measure in the opposite direction, use Control+P.

You reach F4 at measure 2, beat 1.

### Choose an exact place

Press Control+G. In Destination enter 1 1 and press Enter. On BrailleSense you can also move to Go with F3 and press Enter.

Reading returns to the opening C4 at measure 1, beat 1.

### Compare beat and measure movement

Try the two ways to move through the melody. Control+J and Control+L move by beat. Control+P and Control+M move by measure. Press Control+T for Reading information or Control+Z then Control+E for a full explanation of the beat. Control+R returns to the music.

After you return to the music, continue with the last two activities to find the end and the beginning of the part.

### Go to the last beat

Outside a text field in Reading, press Control+Z, release the chord, then press Control+T within ten seconds. Escape cancels an unfinished sequence.

You reach the last note, C4 at measure 2, beat 4.

### Go back to the first beat

Press Control+Z then Control+B to return to the beginning of the selected part.

You are back on C4 at measure 1, beat 1. After you finish the lesson, open your own music with Open file (Control+O) in Library or Reading’s Music details and files.

## Find written markings in MusicXML

### Find a dynamic

In the lesson’s MusicXML reading, press Control+Z then Control+D to find the next dynamic, a written change of loudness. Control+Z then Control+E opens the details of the beat. Control+R takes you back.

Measure 1, beat 2 carries mezzo forte, or moderately loud.

### Choose a marking type

Press Control+Z then Control+S for Find a musical marking. Use F3 to find Next Dynamics and press Enter.

The search stays in this part and takes you to piano, or soft, at measure 2, beat 1.

### Find the previous dynamic

Press Control+Z then Control+F to find the preceding dynamic. Use Control+J or Control+L to read the beats around it.

You return to the mezzo forte at measure 1, beat 2.

## Listen and change speed

### Start a practice preview

From the lesson’s reading, press Control+D to play from your current place. Read the playback status as the melody starts.

The status reports playback. With Follow playback off, the reading position stays where you left it. If the status changes but the device is silent, check the media volume.

### Stop playback

Press Control+H then Control+X for Stop music. This works even if the short melody has already ended.

Playback stops. Control+D would start the melody again if it had already finished.

### Choose a slower speed

Press Control+H then Control+S for Sound and playback speed. Move to Playback speed percent, open the field, replace its value with 60 and press Control+S.

You return to Reading with the playback speed set to 60 percent. The written note lengths stay the same.

### Listen again

Press Control+D to play the melody at the speed you just saved. Use the same command to stop it while it plays.

The preview runs at 60 percent of the written tempo. Set the speed back to 100 when you want the original tempo.

## Repeat a practice passage

### Choose the passage

Press Control+U in Reading. On Loop measures, enter 1 for both First measure and Last measure, 3 for Repetitions and 60 for both speed fields. Leave count-in and pause at zero. Press Control+S.

The saved loop covers measure 1 for three passes at 60 percent. Saving takes you back to Reading.

### Start the saved loop

Press Control+X in Reading for Start or stop saved loop.

The first measure plays three times in total.

### Stop whenever you need

Press Control+H then Control+X for Stop music. Use it whenever you need to interrupt a loop.

The sound stops. Starting the saved loop again uses the same measure range and speed.

### Try other loop choices later

Press Control+U in Reading to return to Loop measures. Count-in gives you time to get ready. A pause leaves silence between passes. To remove the saved loop, press Control+H then Control+D on this screen.

To repeat that first measure later, keep the loop settings and reopen this practice reading from Your readings.

## Keep a practice note and bookmark

### Write a reminder

At the opening beat, press Control+N and type a reminder, such as Practise slowly. Control+S saves it and returns to the music.

The reminder is attached to measure 1, beat 1 of the lesson reading.

### Bookmark the place

Press Control+B at the same beat to add a bookmark.

Reading marks that position. Pressing Control+B again at this beat would remove the bookmark.

### Move away

Press Control+M to move ahead a measure.

You are now in measure 2. Your reminder and bookmark belong to measure 1.

### Return to the newest bookmark

Press Control+H then Control+B for Go to most recent bookmark. Control+W is the alternative if you need to choose from a list.

You return to measure 1, beat 1, where you can read the reminder.

### Remove the bookmark and keep the note

Press Control+W. Use F3 and Enter on Remove bookmark at Measure 1 beat 1. Leave the practice note in place for the check.

The bookmark disappears and the reminder remains. To remove the note later, open it with Control+N, select its text with Control+A, press Delete, then save with Control+S.

## Enter your first musical note

### Meet a composition

Open the lesson’s Piano project and read the part, time signature and measure count. Its upper staff is staff 1. The score will stay empty until you accept your first note.

The practice project opens with four empty measures in 4/4.

### Prepare one note

In Composer press Control+E. Enter C4 in the note field, set Measure to 1, Beat to 1 and Duration to quarter. Leave the other choices as they are. Move outside the field, then press Control+H then Control+U to preview.

Review composition changes shows one proposed middle C quarter note at measure 1, beat 1.

### Accept the reviewed note

In Review, check that the part is Piano, staff 1, voice 1, with C4 quarter at measure 1, beat 1. Press Control+Enter to accept. If the location or note is wrong, Control+H then Control+J keeps the entry for correction.

The project now contains one accepted note.

### Hear the note

Press Control+P in Composer. On Playback and looping, leave Repetitions at 1 and press Control+H then Control+A. Control+X outside a field stops playback.

Playback starts for your accepted middle C.

## Write a chord and a second staff

### Prepare an upper-staff chord

Press Control+E in Composer. Enter C4 + E4 + G4 in the note field, with Measure 1, Beat 1 and Duration half. In More note options use staff 1 and voice 1. Outside the fields, press Control+H then Control+U. Check the pitches together in Review, then accept with Control+Enter.

The upper staff contains a half-note C-major chord beginning on beat 1.

### Add the lower-staff note

Press Control+H then Control+F for a fresh entry. Enter C3, Measure 1, Beat 1 and Duration whole. Open More note options and choose staff 2, voice 1. Preview with Control+H then Control+U outside the fields, then accept in Review with Control+Enter.

The lower C starts with the chord but lasts four beats. Staff 2 puts it in the other hand.

### Hear both staves

Press Control+P in Composer, then Control+H then Control+A on Playback and looping.

The lower C and upper chord begin together. After two beats the lower C continues alone.

### Remove the lower note

Press Control+H then Control+V and choose C3 at measure 1, beat 1 on staff 2. Use F3 and Enter on Propose removing this event. Check that only C3 is named before pressing Control+Enter in Review.

The upper chord remains. If you selected the chord instead, cancel the proposal and choose the lower C.

### Restore the deleted note

In Compose music, press Control+Z outside a text field to undo the removal.

The lower C sounds with the chord again. Control+Y redoes an edit you just undid during this session.

## Type a short violin phrase

### Enter the musical instruction

Press Control+D for Describe music and type the following line, or select Put lesson example in description with F3 and Enter.

measure 1 beat 1 D5 eighth then E5 eighth then F#5 quarter then rest half

The line describes one 4/4 measure. The equivalent shorthand is “m1 b1 D5 en then E5 en then F#5 qn then rest hn”.

### Preview locally

Press Control+Enter in Describe music for a local preview.

Review lists D5 at beat 1, E5 at 1.5, F-sharp 5 at 2 and a half rest at 3.

### Read and accept the phrase

Check the three pitches, the final rest and their positions. Press Control+Enter in Review to accept. If you need to revise the entry first, press Control+H then Control+J.

The accepted Violin part fills the first measure with three notes and a rest.

### Hear and keep the phrase

Press Control+P, then Control+H then Control+A to hear the three violin notes followed by the rest. Back in Composer, Control+S saves the editable project.

Playback begins. Export Android composer project keeps an editable backup. Export applied music as MusicXML makes a notation copy.

## Write and hear vibrato

### Prepare a marked note

Press Control+D in Composer. Type “measure 1 beat 1 C4 half wide vibrato”. Press Control+Enter to preview and check the pitch, length and vibrato. Press Control+Enter in Review to accept.

The applied note is a half-note C4 marked wide vibrato.

### Hear the expression

Press Control+P, then Control+H then Control+A to play your note. Control+X stops it.

The preview varies the pitch around C4. Wide vibrato has a greater pitch variation than slight vibrato. Both preserve the note’s length.

### Keep editable and exchange copies

From Composer press Control+S to keep the project. Control+H then Control+E opens the MusicXML export. For Guitar Pro, find Export applied music as Guitar Pro with F3 and press Enter.

The Guitar Pro screen offers Save Guitar Pro file, Save MusicXML master and Save Guitar Pro and MusicXML together. The project remains available to edit.

## Add and remove a passage expression

### Enter music to mark

Press Control+D. Enter “measure 1 beat 1 C4 quarter then D4 quarter”. Press Control+Enter to preview and again in Review to accept.

Measure 1 contains C4 on beat 1 and D4 on beat 2.

### Add a crescendo

In Describe music, opened with Control+D, type “crescendo from beat 1 to beat 2”. Press Control+Enter, check the displayed endpoints, then press Control+Enter in Review.

The crescendo extends from beat 1 to beat 2 of measure 1, from p (soft) to f (loud).

### Remove the crescendo

From Composer press Control+H then Control+P. Use F3 and Enter on Propose removing expression for the crescendo you added. Read the range and press Control+Enter in Review.

The two notes remain and the crescendo is removed.

## Insert and delete an empty measure

### Prepare a note

Press Control+D. Enter “measure 2 beat 1 C4 quarter”, preview with Control+Enter and press Control+Enter in Review.

C4 appears at measure 2, beat 1.

### Insert a measure before the note

In Composer press Control+H then Control+M. Set First source measure and Last source measure to 2. Use F3 and Enter on Preview insert empty measures, read the change and accept with Control+Enter.

The new empty bar is measure 2. The note moves to measure 3, and the piece now has five measures.

### Delete the empty measure

Open Measure tools again with Control+H then Control+M. Enter 2 for both ends of the range. Choose Preview delete measures and their music. Confirm that the selected bar is empty, then press Control+Enter.

The piece has four measures again and C4 returns to measure 2. Control+Z in Composer undoes an accepted edit.

## Write named percussion hits

### Prepare a drum attack

In the Percussion practice project, press Control+D. Enter “measure 1 beat 1 Bass Drum 1 plus Closed Hi-Hat quarter then Acoustic Snare quarter”. Press Control+Enter to preview, then accept in Review with Control+Enter.

The bass drum and closed hi-hat share beat 1. The snare starts on beat 2.

### Hear the named sounds

Press Control+P and then Control+H then Control+A to play the percussion part. Use Control+X to stop.

The drum preview starts with two simultaneous hits, followed by the snare.

### Inspect the hit choices

Press Control+H then Control+V. Select the first event, then Edit this event. On the form, use F3 and Enter on Choose a percussion sound. If you change a sound, move outside the text fields, preview with Control+H then Control+U, and accept in Review with Control+Enter.

The form offers drum sound names. Timpani has a separate pitched instrument part.

## Write fractional rhythms over a held bass

### Write and review the example

From Composer press Control+D. In Music description enter the following lines.

measure 1 beat 1 left hand C3 whole note

measure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats

beat 2.5 E4 eighth note

Press Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.

The left-hand C3 lasts four beats. In the right hand, E4 starts when the 1.5-beat chord ends.

### Play the applied example

Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for the lower C beneath the change in the upper staff.

The preview plays the notes you accepted. Use Control+X to stop.

### Inspect the applied music

From Composer press Control+H then Control+T to open Read added music as normal text. Check that E4 starts at beat 2.5 on the upper staff while C3 is still sounding.

Control+S in Composer saves the editable project with these events.

## Write and repeat a guitar strum

### Write and review the example

From Composer press Control+D. In Music description enter the following phrase.

measure 1 beat 1 G chord for 1.5 beats then upstrum repeat chord for 2.5 beats

Press Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.

Two G chords use the same six-string shape. The second is an upstrum on beat 2.5.

### Play the applied example

Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for two attacks of the same chord. The second one comes before beat 3.

The preview plays the notes you accepted. Use Control+X to stop.

### Inspect the applied music

From Composer press Control+H then Control+T to open Read added music as normal text. Find the upstrum on the second attack and compare its frets with the first chord.

Control+S in Composer saves the editable project with these events.

## Write a guitar natural harmonic

### Write and review the example

From Composer press Control+D. In Music description enter the following phrase.

measure 1 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1 beat

Press Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.

On the open first string, touching fret 12 produces E5 for one beat.

### Play the applied example

Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for the harmonic an octave above the open first string.

The preview plays the notes you accepted. Use Control+X to stop.

### Inspect the applied music

From Composer press Control+H then Control+T to open Read added music as normal text. Check for a natural harmonic, base fret 0 and touching fret 12.

Control+S in Composer saves the editable project with these events.

## Write a guitar hammer-on

### Write and review the example

From Composer press Control+D. In Music description enter the following phrase.

measure 1 beat 1 string 1 fret 3 for 0.5 beats then hammer-on to fret 5 for 0.5 beats

Press Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.

On string 1 the two notes occupy half a beat each. The second note is joined to the first by a hammer-on.

### Play the applied example

Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for the change from G4 to A4 on the same string.

The preview plays the notes you accepted. Use Control+X to stop.

### Inspect the applied music

From Composer press Control+H then Control+T to open Read added music as normal text. Find fret 3 on the first note and fret 5 with the hammer-on marking on the second.

Control+S in Composer saves the editable project with these events.

## Write a sung word and dynamic

### Write and review the example

From Composer press Control+D. In Music description enter the following phrase.

measure 1 beat 1 C4 quarter mf lyric "blue"

Press Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.

The C4 quarter note carries the word blue and the dynamic mf.

### Play the applied example

Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen to the pitch and loudness. The practice voice uses a wordless sound.

The preview plays the notes you accepted. Use Control+X to stop.

### Inspect the applied music

From Composer press Control+H then Control+T to open Read added music as normal text. Read the word blue and the mezzo forte marking at measure 1, beat 1.

Control+S in Composer saves the editable project with these events.

## Add a written bow marking

### Enter the note

In the bowed-string practice project press Control+D and enter “measure 1 beat 1 A4 quarter”. Preview with Control+Enter and accept with Control+Enter in Review.

There is one quarter-note A4 to mark.

### Set the bow direction

Press Control+H then Control+V, select the A4 with F3 and Enter, then press Control+H then Control+G for Instrument markings. Choose Bow direction, then Down bow. Activate Preview instrument markings, check the pitch and mark, and press Control+Enter.

The down-bow mark belongs to the A4.

### Find the marking again

Press Control+H then Control+T to find the down bow in the applied text. Keep the mark for the lesson check. To clear it afterwards, select the event with Control+H then Control+V, open its markings with Control+H then Control+G, choose No bow mark, preview and accept.

The applied text identifies the written bow direction at the note.

## Write a harp pedal diagram

### Enter the note

From the Harp project press Control+D. Type “measure 1 beat 1 C4 quarter”, preview with Control+Enter and accept with Control+Enter in Review.

The first measure contains a quarter-note C4.

### Write the pedal setting

Press Control+H then Control+V, select C4, then press Control+H then Control+G. Turn on Write a seven-pedal harp diagram at this event. With F3 and Enter set B pedal to Flat and F pedal to Sharp. Leave D, C, E, G and A natural. Choose Preview instrument markings and accept in Review with Control+Enter.

The diagram has B flat, F sharp and five naturals. It is attached to C4.

### Inspect the applied setting

Press Control+H then Control+T to inspect the diagram in Read added music as normal text. To keep a notation copy, press Control+H then Control+E from Composer and choose a destination for the MusicXML file.

Both the editable project and the exported notation retain the diagram.

## Write pitched timpani

### Write and review the example

From Composer press Control+D. In Music description enter the following phrase.

measure 1 beat 1 D2 quarter then A2 quarter

Press Control+Enter to preview. Compare the notes and their starting beats with the example. Press Control+Enter in Review to accept, or Control+H then Control+J to correct your entry.

The Timpani part contains D2 on beat 1 and A2 on beat 2.

### Play the applied example

Press Control+P in Composer, then Control+H then Control+A for Play applied composition. Listen for two different pitches on the timpani.

The preview plays the notes you accepted. Use Control+X to stop.

### Inspect the applied music

From Composer press Control+H then Control+T to open Read added music as normal text. Read back D2 and A2, each lasting a quarter note in the Timpani part.

Control+S in Composer saves the editable project with these events.

# Appendix D. Braille music lessons and exercises

These lessons teach music Braille for reading and playing. The first 22 ask you to work out a musical passage and compare your answer. The exercises after them let you enter a passage and ask SpeakTab to check it. SpeakTab’s music Braille tools are experimental.

For the 22 reading lessons, open Help and testing in Library, then choose Braille music course. In Reading, find Help and testing under Learning and settings. You can also open the course from Compose music. Choose Braille music, then Braille music course. For the 20 checked exercises, choose Braille music in Compose music and then Learn Braille music. Move to a button with F3 and press Enter. You can read numbered examples on a display using your usual text settings.

Six dots form a music Braille cell. Dots 1, 2 and 3 run down the left column, and 4, 5 and 6 down the right. Here, 1456 means dots 1, 4, 5 and 6 in one cell. Spaces separate the numbered cells. In SpeakTab’s numbered answers a slash separates measures and a new line separates hands. In Braille notation a blank cell marks the measure boundary.

The references below are to sections and tables of Music Braille Code, 2015, published by the Braille Authority of North America (BANA). You can download the code in BRF or PDF at <https://brailleauthority.org/music-braille-code>.

## Braille music reading lessons

### Lesson 1. Play a two measure piano melody

Begin with the seven quarter notes. From C through B their cells are 1456, 156, 1246, 12456, 1256, 246 and 2456. The octave sign before a note locates it on the keyboard. Dot 5 sets octave 4, which starts on middle C. This first example repeats the octave sign at the start of each measure so that you can read either bar on its own.

Write and play this right-hand line in 4/4. In measure 1 play C4, D4, E4, F4. In measure 2 play G4, E4, D4, C4. All notes are quarters. Count four beats per measure, then play both measures without stopping.

Worked answer. Measure 1 is 5 1456 156 1246 12456. Measure 2 is 5 1256 1246 156 1456. Beat 1 of measure 2 is G4. Beat 4 of that measure is middle C.

Music Braille Code, 2015, sections 1, 2.1, 3 and 29.3.

### Lesson 2. Put both piano hands together

The right-hand sign is two cells, 46 then 345. The left-hand sign is 456 then 345. Write the hands on separate lines, right above left. The first note after a hand sign needs an octave sign. If the cell immediately after the hand sign contains dot 1, 2 or 3, insert dot 3 between them. That separator does not add time. In this exercise, each left-hand chord has two pitches that begin together and last for the same time. Write one pitch as a note and the other as an interval from it. In ordinary piano writing the left hand reads intervals upward and the right hand downward. Dots 35 give a fifth and 346 a third. Use 456 for octave 3.

Put the right hand from Lesson 1 on the first line after its hand sign. In the left hand, hold C3 and G3 through all of measure 1. Hold C3 and E3 through all of measure 2. Write the bass note first, add the interval, and sound each left-hand chord with the first right-hand note of that measure.

Worked answer. The right-hand line begins 46 345, then the two measures from Lesson 1. The left-hand line begins 456 345. Its measure 1 is 456 13456 35. Its measure 2 is 456 13456 346. Four right-hand notes sound against each sustained left-hand chord.

Music Braille Code, 2015, sections 2.1, 9.2 and 29.1–29.3.

### Lesson 3. Vary the rhythm across two measures

Change the rhythm while the other hand sustains its chord. Eighth notes C through B use 145, 15, 124, 1245, 125, 24 and 245. Add dot 6 for a quarter, dot 3 for a half, or both for a whole. For silence, use 1346 for an eighth rest or 1236 for a quarter rest. A separate dot 3 after the note or rest adds half its value.

Keep the left hand from Lesson 2. Rewrite measure 1 of the right hand as C4 dotted quarter, eighth rest, then D4 half. Rewrite measure 2 as E4 and F4 eighths, G4 quarter, quarter rest, then C4 quarter. Count both measures and notice where the right hand falls silent while the left hand continues.

Worked answer. Right-hand measure 1 is 5 1456 3 1346 135. D4 starts at beat 3. Right-hand measure 2 is 5 124 1245 1256 1236 1456. The two eighths share beat 1, G4 starts at beat 2, and the right hand takes a rest on beat 3.

Music Braille Code, 2015, sections 2.1, 2.3 and 5.

### Lesson 4. Read long and short values

A cell’s rhythm depends on context. The same note cell can represent a whole or a sixteenth, a half or a thirty-second, a quarter or a sixty-fourth, or an eighth or a hundred twenty-eighth. Count the measure first. When needed, the three-cell sign 45 126 2 selects the larger values and 6 126 2 the smaller ones. The 256th-note group has its own prefix.

In 4/4, read 5 1456 156 1246 12456 as a complete bar. What duration fits? Then explain why the isolated opening 5 1456 156 needs more context.

Worked answer. Four quarter notes fill the complete 4/4 measure. The shorter fragment has three cells: an octave sign and two note cells. The two notes could be quarters or sixty-fourths. Placing the larger-value sign before the fragment specifies quarters.

Music Braille Code, 2015, sections 2.4 and 8.1.

### Lesson 5. Find the octave from the interval

An octave sign establishes the starting pitch. For a second or third, the distance to the next note determines its octave. For a fourth or fifth, write an octave sign when the octave changes. A sixth or larger leap needs an octave sign. Give the opening note of a new music line its octave. Octave 4 uses dot 5 and octave 5 uses 46.

Read 5 2456 1456. Then choose how to write C4 followed by G4 as quarter notes.

Worked answer. The first example is B4 to C5, a rising second. The second is 5 1456 1256. C4 to G4 is a fifth in the same octave.

Music Braille Code, 2015, sections 3.1 and 3.2.

### Lesson 6. Use accidentals and key signatures

Read an accidental before its note. A sharp is 146, a flat 126 and a natural 16. If an octave sign is required, it comes between the accidental and the note. The key signature tells you the usual accidentals for the piece.

Write an F-sharp quarter in octave 4 followed by an F-natural quarter in the same bar. Locate the double-sharp, double-flat and quarter-tone signs in Table 6.

Worked answer. 146 5 12456 16 12456. Double sharp repeats 146 and double flat repeats 126. Use Table 6 for the separate microtonal forms.

Music Braille Code, 2015, sections 6.1–6.5.

### Lesson 7. Read meter and silence

In a numerical time signature, the number sign precedes the upper-cell digits for the numerator and the lower-cell digits for the denominator. The meter also determines how long a full measure of silence lasts.

From Table 7, compare the numeric 4/4 and 6/8 signs. Then explain how long a whole-measure rest lasts in 3/4.

Worked answer. Both begin with the numeric indicator, dots 3456. The remaining cells are 145, 256 for 4/4 and 124, 236 for 6/8. A whole-measure rest in 3/4 lasts three quarter-note beats.

Music Braille Code, 2015, sections 5.1, 5.3 and 7.1.

### Lesson 8. Write tuplets and beamed groups

A tuplet fits a group of notes into a different time span. For three eighths in the time of two, put the triplet sign, dots 23, before the first note. Numbered tuplet signs and beam grouping allow more complex rhythms to be written. Count the duration of the whole group before dividing it among the notes.

Place a triplet sign before the first of three eighth notes. If the ordinary span holds two eighths, what is the duration of each triplet eighth in quarter-note beats?

Worked answer. Use dots 23 before the first note. Each triplet eighth lasts one third of a quarter-note beat. Three of them fill one quarter-note beat.

Music Braille Code, 2015, sections 8.1–8.6.

### Lesson 9. Build chords with intervals

To read a keyboard chord, find the written note first, then use the interval signs to find the remaining pitches. In the right hand a third below the highest note uses 346. In the left hand the same sign gives a third above the lowest note. The notes share their duration.

Write a C4 and E4 quarter-note chord for the right hand, using E4 as the written pitch. Then name the equivalent left-hand anchor.

Worked answer. 5 1246 346 is E4 with a third below. With intervals ascending in the left hand, C4 is the anchor and the third adds E4.

Music Braille Code, 2015, sections 9.1–9.5.

### Lesson 10. Hold a note across a beat or bar

A single-note tie uses dots 4 then 14. Play one attack and hold the pitch through the duration of the next tied note, even across a bar line. Tying a whole chord and tying one pitch within it are different instructions.

Write two whole middle Cs across two bars with a single attack. What should you hear?

Worked answer. 5 13456 4 14, then a bar boundary and 13456 on the same line. It should sound as one held C4 through both bars. A new line requires its opening octave sign.

Music Braille Code, 2015, sections 10.1–10.3.

### Lesson 11. Add a second voice to the right hand

An in-accord lets one hand play two independent rhythms. For a full measure, write one voice, then 126 345, then the other voice from beat 1. In the right hand write the higher voice first. Write an octave sign for the first note after the in-accord and the opening note of the following measure. Part-measure in-accords let a second rhythm start later.

Return to Lesson 2. In measure 1, add a held G3 below the four right-hand quarters. In measure 2, add an A3 half and a B3 half below the moving right hand. For this version, write the left hand an octave lower than in Lesson 2. Listen for the held G3 and for the change from A3 to B3 at beat 3 in measure 2.

Worked answer. On the right-hand line, append 126 345 456 12356 to measure 1 and 126 345 456 234 2345 to measure 2. Octave 2 uses dots 45, so the left-hand measures are 45 13456 35 and 45 13456 346 after the left-hand sign. Each measure now has two rhythms in the right hand and a separate left-hand chord.

Music Braille Code, 2015, sections 11, 12 and 29.

### Lesson 12. Distinguish slurs and tremolo

A slur joins notes to be played smoothly together. The short slur uses dots 14 between notes. A tremolo asks for repeated attacks on one pitch or alternation between pitches. In this lesson, trace the slur first, then compare the two tremolos in BANA Table 14.

Write a short slur from C4 quarter to D4 quarter. Then use Table 14 to find the sign for repeated sixteenths and compare it with the alternation sign.

Worked answer. 5 1456 14 156 gives a short slur. In Table 14, repeated sixteenths use dots 45 then 123. Alternating sixteenths use dots 46 then 123.

Music Braille Code, 2015, sections 13 and 14.

### Lesson 13. Add fingering and ornaments

A fingering sign tells the player which finger to use. An ornament changes how a note is played. Finger 1 is dot 1, and a trill uses 235. Look at both the sign and its position relative to the note.

Find the fingering sequence for fingers 1, 2 and 3. Compare an ordinary trill with a trill that specifies a sharp inflection.

Worked answer. Fingers 1, 2 and 3 use dots 1, 12 and 123. The sharp-inflected trill adds the sharp cell, dots 146, before the trill cell.

Music Braille Code, 2015, sections 15 and 16.

### Lesson 14. Follow repeats and jumps

Work out the order in which the measures will sound before playing a repeated passage. Opening and closing repeats mark the section to repeat. Da capo sends you to the beginning and dal segno to a marked point. Alternate endings, Fine and coda directions can change the route.

Imagine measures 1 and 2 are within a repeat and measure 3 follows it. Write the played order with one repeat and no alternate endings. Then find the Braille signs representing the two print repeat signs in Table 17.

Worked answer. The played order is 1, 2, 1, 2, 3. The opening repeat uses 126 then 2356. The closing repeat uses 126 then 23.

Music Braille Code, 2015, sections 17–20.

### Lesson 15. Read expression and alternatives

A letter dynamic such as p (piano) or f (forte) marks the loudness at that point. A hairpin gives a gradual change with a beginning and an end. Trace each hairpin to its closing sign to find which notes grow louder or softer. An editorial or alternative reading can carry separate annotations.

Write C4, D4, E4 and F4 as quarter notes in the right hand. Grow louder over C4 and D4, then softer over E4 and F4. In the left hand, hold C3 and G3 for the measure. Find both pairs of hairpin signs in Table 22.

Worked answer. The right hand is 46 345 3 345 14 5 1456 156 345 25 345 145 5 1246 12456 345 256. The left hand is 456 345 456 13456 35. Crescendo opens with 345 14 and closes with 345 25. Diminuendo opens with 345 145 and closes with 345 256. Give the next note its octave at either opening or closing. Piano uses 345 1234 and forte uses 345 124.

Music Braille Code, 2015, sections 21 and 22.

### Lesson 16. Read chord symbols and lead sheets

A chord symbol names a harmony. Its voicing is the actual group of pitches you play. In a slash chord the name after the slash specifies the bass. In a lead sheet the position of each chord symbol tells you where the harmony changes against the melody or lyrics.

Compare C/E and C/G. Which note is in the bass in each? Find the slash in Table 23, then choose where a new chord would be aligned over a lyric line.

Worked answer. C/E has E in the bass. C/G has G in the bass. The slash uses dots 34. Align a chord with the syllable or rhythmic position where that harmony begins, following the format in the code.

Music Braille Code, 2015, sections 23, 27 and 36.

### Lesson 17. Read bowed strings and guitar

Standard guitar notation is written an octave above its sound. Read guitar chord intervals down from the written note. A guitar string sign has two cells beginning with 146. String 3 uses 146 123, string 4 uses 146 2 and string 6 uses 146 23. A string sign precedes its note or interval. Fingering follows the pitch. Finger 2 is 12, finger 3 is 123 and open string uses 13. On cello, read chord intervals upward, including in treble clef.

On guitar, identify the string-number signs for strings 3, 4 and 6 separately. Then write the pitch and fingering cells for a whole-note A4 with F4 a third below it: A uses finger 2 on string 3, F uses finger 3 on string 4. In a second voice, use an open low E on string 6, written E3. Consult Table 24 and section 26.5 when inserting the string signs into a full chord. On cello, write C3 and a fifth above it with a down-bow.

The string signs are 146 123 for string 3, 146 2 for string 4 and 146 23 for string 6.

Read the guitar pitches and fingerings separately from those string signs. The sequence 5 2346 12 346 123 126 345 456 12346 13 gives the chord, fingers and open bass. The written A4, F4 and E3 sound A3, F3 and E2. To place the string labels within a complete chord, consult BANA Table 24 and section 26.5.

For the cello, 126 12 456 13456 35 gives the down-bow and C3 with a fifth above.

Music Braille Code, 2015, sections 24–26.

### Lesson 18. Read keyboard and harp layout

In bar-over-bar layout, the parts or hands for the same measure line up. Use the hand sign and the interval direction to identify the pitches. A harp pedal diagram records seven positions. Read the left group of pedals and then the right group across their dividing sign.

For this printed-score reading example, write a seven-pedal harp diagram for D flat, C natural, B sharp, E natural, F flat, G natural and A sharp. Follow the diagram with a right-hand quarter note on middle C.

Worked answer. The diagram is 345 36 12 2 23 123 2 12 2 23 3. Dots 12 mean flat, 2 means natural and 23 means sharp. Dots 123 divide the two pedal groups. After the printed diagram, 46 345 marks the right hand, dot 5 marks octave 4, and 1456 gives the quarter note on middle C.

To enter a complete two-hand measure in SpeakTab, use a Harp part in 4/4 at beat 1. In Compose music choose Braille music. Begin the first line with the right-hand sign 46 345 and the separating dot 3 before the diagram. The following example holds middle C for four beats in the right hand and C3 with G3 in the left.

46 345 3 345 36 12 2 23 123 2 12 2 23 3 5 13456

456 345 456 13456 35

Press Enter between the two lines. Choose Preview Braille passage and check the pitches, both staves and the seven pedal settings. Choose Accept these changes (Control+Enter) to add the measure.

Music Braille Code, 2015, sections 28–32.

### Lesson 19. Read ensemble parts and percussion

In an ensemble score, follow the part name, its transposition and any silent measures. For unpitched percussion a letter-shaped note cell can carry the rhythm. The instrument and notehead identify the sound. A sticking indication tells you which hand to use when one is given.

From Table 30, find the right- and left-hand percussion signs. Then decide whether the letter name used to carry an unpitched rhythm by itself identifies a sounding pitch.

Worked answer. Right hand uses dots 123 and left hand uses dot 1. An unpitched carrier cell expresses timing while its instrument and notehead context identify the percussion sound.

Music Braille Code, 2015, sections 24, 33 and 34.

### Lesson 20. Align sung words with notes

In vocal music, find the syllable that belongs to each note. One syllable can continue across several notes. A syllabic slur distinguishes this from a different syllable on each attack. Part names help you follow the same singer through a choral score.

Imagine singing C, D and E on the single word “go”. Now sing the same notes to “come with me”. Where does the singer change syllable in each version?

Worked answer. In the first version, begin “go” on C and carry its vowel across D and E. A syllabic slur groups the three notes on that one syllable (section 35.2). In “come with me”, begin a new word on each note (section 35.1).

Music Braille Code, 2015, sections 35–38.

### Lesson 21. Recognize historical layouts

An older transcription may use a layout such as line-over-line, section-by-section, vertical score or note-for-note. First identify the layout. It affects how you interpret cells that look familiar from a modern keyboard part.

Look up note-for-note in §43. Compare its use of the interval cells with a current piano chord. Why is the format important before interpreting the dots?

Worked answer. Note-for-note writes chord tones as notes and can repurpose familiar interval signs. The same dots can carry different meanings under the two formats. Identify the format before translating.

Music Braille Code, 2015, sections 39–43.

### Lesson 22. Compose a four measure piano piece

For the final piece write four measures of 4/4 for both hands. The right-hand line begins 46 345 and the left-hand line 456 345. Leave a blank cell between measures in Braille. A chord tie uses 46 14 after the completed chord. Pedal down, 126 14, precedes its event. Pedal up, 16 14, follows the event where you release. The in-accord sign 126 345 starts an independent rhythm at beat 1. Give that voice its opening octave.

Measure 1. Play C4, D4, E4 and F4 as right-hand quarters, piano. Hold C3 and G3 together with the left hand for four beats.

Measure 2. Change to forte for right-hand quarters G4, E4, D4 and C4. Hold C3 and E3 in the left hand.

Measure 3. In the right hand tie an E4–C4 quarter-note chord to the same chord on beat 2. Play G4 on beat 3 and rest on beat 4. In the left hand put pedal down for a dotted quarter on C3, play an eighth on G3, lift the pedal and play an E3 half.

Measure 4. In the right hand write C4 dotted quarter, an eighth rest and D4 half. Add an in-accord voice holding G3 through the measure. Hold C3 and G3 in the left hand. Count each measure and play the hands together.

Right-hand line begins 46 345.

Measure 1 is 3 345 1234 5 1456 156 1246 12456: p, then C4, D4, E4 and F4 on beats 1 through 4.

Measure 2 is 345 124 5 1256 1246 156 1456: f, then G4, E4, D4 and C4 on beats 1 through 4.

Measure 3 is 5 1246 346 46 14 1246 346 1256 1236: the E4 and C4 chord on beat 1 ties to the same chord on beat 2, G4 sounds on beat 3, and beat 4 is a rest.

Measure 4 is 5 1456 3 1346 135 126 345 456 12356: C4 lasts from beat 1 through the first half of beat 2, the eighth rest fills the second half, D4 lasts beats 3 and 4, and the independent G3 sounds throughout the measure.

Left-hand line begins 456 345.

Measure 1 is 456 13456 35: C3 and G3 sound together from beat 1 through beat 4.

Measure 2 is 456 13456 346: C3 and E3 sound together from beat 1 through beat 4.

Measure 3 is 126 14 456 1456 3 125 16 14 1234: pedal down precedes C3; C3 fills beat 1 and the first half of beat 2, G3 eighth fills the second half of beat 2, pedal up follows G3, and E3 half fills beats 3 and 4.

Measure 4 is 456 13456 35: C3 and G3 sound together for all four beats. Read or play the right-hand and left-hand measures at the same time; the two lines describe simultaneous music, not eight measures in sequence.

Music Braille Code, 2015, sections 2, 3, 9, 10.2, 11.1, 22.3.3 and 29.10.

## Checked Braille music exercises

On the Braille music screen, choose Learn Braille music with F3 and Enter, select an exercise, and type into Braille music cells or numbered dots. Press Enter between hands and type a slash between measures when using numbered dots. Choose Check exercise. SpeakTab compares the music it reads with its expected notes, rests, rhythms and markings, and identifies the first musical difference it finds. Show example answer displays the cells the app used. In short examples that start with 45 126 2, those three cells select the larger note values. The prefix and the opening octave sign take no time.

### Two measure piano melody

Write two 4/4 measures in octave 4. All eight notes are quarters. Play C D E F, then G E D C. In this exercise, put dot 5 before the opening note of each measure.

Answer in numbered dots

5 1456 156 1246 12456 / 5 1256 1246 156 1456

### Both piano hands

Use two lines. Begin the right hand with 46 345 and write C4 D4 E4 F4, then G4 E4 D4 C4, as quarters. Begin the left-hand line with 456 345. Hold a C3–G3 fifth throughout measure 1 and a C3–E3 third throughout measure 2. Octave 3 is 456, whole-note C is 13456, a fifth is 35 and a third is 346.

Answer in numbered dots

46 345 5 1456 156 1246 12456 / 5 1256 1246 156 1456

456 345 456 13456 35 / 456 13456 346

### Two hands with changing rhythms

Write two 4/4 measures for both hands. The bass holds C3 with G3 in the first bar and C3 with E3 in the second. Above the first chord, write C4 dotted quarter, an eighth rest and D4 half. Above the second, write E4 and F4 eighths, G4 quarter, a quarter rest and C4 quarter. The rhythm dot is 3, the eighth rest 1346 and the quarter rest 1236.

Answer in numbered dots

46 345 5 1456 3 1346 135 / 5 124 1245 1256 1236 1456

456 345 456 13456 35 / 456 13456 346

### Octave changes

Begin with 45 126 2, the larger-value sign. It tells SpeakTab to read the notes in this short exercise as quarter notes. Write B4 and D5 as quarter notes. The rising third takes you into octave 5 without another octave sign. Quarter-note B uses 2456.

Answer in numbered dots

45 126 2 5 2456 156

### Accidentals

Begin with 45 126 2, the larger-value sign. It tells SpeakTab to read the notes in this short exercise as quarter notes. Write F-sharp 4, then F-natural 4, both quarter notes. Use 146 for sharp, 16 for natural and 12456 for the F quarter note. Put the accidental before the octave sign when both are needed.

Answer in numbered dots

45 126 2 146 5 12456 16 12456

### Sixteenth notes

Use 6 126 2 to select the smaller values. Write C4 and D4 as sixteenths. Their note cells are 13456 and 1356.

Answer in numbered dots

6 126 2 5 13456 1356

### Ties across measures

Write middle C as a whole note tied across the bar to another whole C. Use 4 14 after the first note for the tie and a slash for the bar boundary when typing numbered dots.

Answer in numbered dots

5 13456 4 14 / 13456

### Chord intervals

Begin with 45 126 2, the larger-value sign. It tells SpeakTab to read the notes in this short exercise as quarter notes. Write a quarter-note chord of E4 above middle C for the right hand. Begin with the highest note, E4 (1246), and add the descending third (346).

Answer in numbered dots

45 126 2 5 1246 346

### Work across the whole piano keyboard

In 4/4 write A0 and C8 as quarter notes, then a half rest. Use the larger-value sign, two dot-4 cells for the sub-octave and two dot-6 cells for the super-octave. Quarter-note A uses 246, quarter-note C uses 1456 and the half rest uses 136.

Answer in numbered dots

45 126 2 4 4 246 6 6 1456 136

### Tie selected chord tones

Write two identical E4–C4 quarter-note chords followed by a half rest. Tie only the C4. Put 4 14 after the C4 interval in the first chord so that E4 sounds again on beat 2.

Answer in numbered dots

5 1246 346 4 14 1246 346 136

### Write two rhythms in one hand

Write two measures of 4/4. In the right hand, write C4 D4 E4 F4 as quarters over a whole-note G3. In the next measure write G4 E4 D4 C4 over A3 and B3 half notes. Separate the simultaneous voices with 126 345. The left hand holds C2 with G2 throughout the first measure and C2 with E2 throughout the second.

Answer in numbered dots

46 345 5 1456 156 1246 12456 126 345 456 12356 / 5 1256 1246 156 1456 126 345 456 234 2345

456 345 45 13456 35 / 45 13456 346

### Shape a phrase with dynamics

Write C4, D4, E4 and F4 as quarters. Start piano with 345 1234, then use 345 124 for forte before E4. Put the octave-4 sign after each dynamic. The last two notes should be louder.

Answer in numbered dots

345 1234 5 1456 156 345 124 5 1246 12456

### Use the sustain pedal with both hands

Write C4 D4 E4 F4 as quarters in the right hand. For the left hand write C3 dotted quarter, G3 eighth and E3 half. Put pedal down (126 14) before C3 and pedal up (16 14) after G3. Listen for the sustain before the release.

Answer in numbered dots

46 345 5 1456 156 1246 12456

456 345 3 126 14 456 1456 3 125 16 14 1234

### Compose a four measure piano piece

Use the four-measure piece from reading lesson 22. In the first two measures play the melody over sustained left-hand chords, first piano and then forte. In measure 3, tie the E4–C4 chord across the first two beats, follow it with G4 and rest. Under it play C3 dotted quarter, G3 eighth and E3 half with the pedal as shown in the lesson. In measure 4 the upper rhythm is C4 dotted quarter, an eighth rest and D4 half over G3. The left hand holds C3–G3.

Answer in numbered dots

46 345 3 345 1234 5 1456 156 1246 12456 / 345 124 5 1256 1246 156 1456 / 5 1246 346 46 14 1246 346 1256 1236 / 5 1456 3 1346 135 126 345 456 12356

456 345 456 13456 35 / 456 13456 346 / 126 14 456 1456 3 125 16 14 1234 / 456 13456 35

### Play a triplet with a left-hand chord

Start the right hand with triplet eighths C4, D4 and E4. Put 23 before the first note. Fill the rest of the 4/4 bar with quarter notes F4, G4 and C4. Hold C3 and G3 in the left hand for the full measure.

Answer in numbered dots

46 345 3 23 5 145 15 124 12456 1256 1456

456 345 456 13456 35

### Add a voice halfway through a measure

Write four right-hand quarters, C4 D4 E4 F4. Place G3 beneath just E4 and F4, as a half note. Use 45 126 2 to select the larger values. Divide the measure after D4 with 46 13 and use 5 2 between the two branches in the second half. The left hand holds C3 and G3.

Answer in numbered dots

46 345 45 126 2 5 1456 156 46 13 5 1246 12456 5 2 456 1235

456 345 456 13456 35

### Connect a phrase across a bar line

Write right-hand quarters C4 D4 E4 F4, then G4 E4 D4 C4. A bracket slur begins before the first C4 with 56 12 and ends after the following measure’s G4 with 45 23. Follow the five-note phrase across the bar.

Answer in numbered dots

56 12 5 1456 156 1246 12456 / 5 1256 45 23 1246 156 1456

### Articulate four quarter notes

Start piano. Write right-hand C4 staccato, D4 accented, E4 tenuto and F4 staccatissimo as quarters. Put the signs before their notes in this order: 236, 46 236, 456 236 and 6 236. Hold a C3–G3 chord with the left hand.

Answer in numbered dots

46 345 3 345 1234 3 236 5 1456 46 236 156 456 236 1246 6 236 12456

456 345 456 13456 35

### Finger each note of a chord

Write a right-hand E4–C4 quarter-note chord. After E4 put finger 5 (13). After the descending third (346) put finger 1 (dot 1) for C4. Finish with a half rest and a quarter rest.

Answer in numbered dots

5 1246 13 346 1 136 1236

### Shape a phrase with hairpins

Write quarter notes C4 D4 E4 F4 for the right hand. Put the crescendo opening 345 14 before C4 and its closing 345 25 after D4. Use 345 145 before E4 and 345 256 after F4 for the diminuendo. Mark octave 4 at each opening, and put a dot 3 after the right-hand sign before the first hairpin. Hold C3 with G3 for the full bar in the left hand.

Answer in numbered dots

46 345 3 345 14 5 1456 156 345 25 345 145 5 1246 12456 345 256

456 345 456 13456 35

# Appendix E. Composition lessons and phrase reference

For your first score, begin with Writing and checking your first phrase. To look up how to enter a note, chord, rest or expression, go to [Composer phrase reference](#composer-phrase-reference). The worked examples use a separate practice project so you can try them without changing a piece you are writing.

## Writing and checking your first phrase

Outside a text field in Library, Reading or Composer, press Control+H then Control+N. Select Piano with F3 and Enter. In Composer, press Control+D to open Describe music. Put the following line in Music description.

measure 1 beat 1 C4 quarter note then E4 quarter note

Press Control+Enter. Review composition changes should show C4 at measure 1, beat 1, and E4 on beat 2. Press Control+Enter in Review to accept both notes. If either position is wrong, press Control+H then Control+J, edit your description and preview it again.

Press Control+H then Control+T in Composer to read the accepted notes as text. To hear them, press Control+P and then Control+H then Control+A on Playback and looping. Control+X stops playback. Control+S in Composer saves the editable project.

Other passages below also begin at measure 1. Try each in a fresh project, or change its measure numbers to use empty space in a longer project. The instrument, staff and voice you choose affect what SpeakTab can enter.

## Hearing a rest inside a bar

Choose an empty 4/4 Piano measure. Open Describe music with Control+D. Quick entry places each note after the preceding one. In this example r means rest and e means eighth.

quick m1 b1 C4q E4e re G4h

Preview with Control+Enter. C4 starts on beat 1, E4 on beat 2, the eighth rest halfway through beat 2, and G4 on beat 3. G4 fills the last two beats. If the note after the rest arrives early, check that re appears as a separate item.

## Holding the left hand while the right hand moves

In a 4/4 Piano project, press Control+D. Enter all seven lines as one description. Both hands begin at measure 1, beat 1. To start the second hand with the first, give it that same starting position.

measure 1 beat 1 left hand C3 whole note

measure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats

beat 2.5 E4 eighth note

beat 3 D4 16th note

beat 3.25 E4 16th note

beat 3.5 F4 quarter note

beat 4.5 C4 eighth note

Press Control+Enter to review. Staff 2 holds C3 through the bar. On staff 1 the three-note chord lasts 1.5 quarter-note beats. The five following notes begin at 2.5, 3, 3.25, 3.5 and 4.5. The eighth note at 4.5 ends at the bar line.

If both rhythms need to appear on the upper staff, enter staff 1 voice 2 for the held note and staff 1 voice 1 for the moving line. A different voice lets two rhythms overlap on the same staff. The piano has four available voices per staff.

## Playing a strum pattern and changing chords

Start a six-string Guitar project in standard tuning with no capo. You need two empty 4/4 measures. With Control+D, enter the following lines together. The first bar uses one G chord with five attacks. The second bar changes from a harmonic to a C chord.

measure 1 beat 1 G chord downstrum for 1.5 beats

beat 2.5 upstrum repeat chord for 1 beat

beat 3.5 upstrum repeat chord for 0.5 beats

beat 4 downstrum repeat chord for 0.5 beats

beat 4.5 upstrum repeat chord for 0.5 beats

measure 2 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1.5 beats

beat 2.5 C chord for 2.5 beats

In Review, find G attacks at beats 1, 2.5, 3.5, 4 and 4.5. The directions in order are down, up, up, down and up. In measure 2, the open first-string harmonic sounds E5 for 1.5 beats. The C chord starts at 2.5 and fills the remaining 2.5 beats.

For a simpler rhythm, try the following single line in a fresh measure. The second attack uses the same fingering but reverses the stroke.

measure 1 beat 1 downstroke 6-3, 5-2, 4-0, 3-0, 2-3, 1-3 for two and a half beats then upstroke repeat chord for one and a half beats

## Choosing a harmonic, hammer-on, pull-off or slide

On a standard guitar the open first string sounds E4. A natural harmonic touched at fret 12 sounds E5. For an artificial harmonic, fret the same string at 3 (G4) and touch it at 15 to sound G5. In Describe music (Control+D), try the following phrase.

measure 1 beat 1 string 1 fret 3 artificial harmonic touch fret 15 for 1.5 beats

Read the base fret, touching fret and sounding pitch in the preview. To enter the artificial harmonic in fields instead, choose Add guitar harmonic in Compose music with F3 and Enter. Use F3 to reach each field. Type artificial for Harmonic type, 1 for the string, 3 for the base fret, 15 for the touching fret and 1.5 beats for the duration. Move to Preview harmonic and press Enter. Check that the proposed pitch is G5 before accepting with Control+Enter.

For a hammer-on, give two notes on the same string consecutive positions and place the connection on the second note. Try “string 1 fret 3 for 0.5 beats then hammer on to fret 5 for 0.5 beats”. Reverse the two frets and use “pull off to fret 3” for a pull-off. To slide between the same pitches, use “slide up to fret 5” or “slide down to fret 3” in the matching direction.

To enter the second note in fields, start with the first fretted note already accepted. In Composer press Control+E. Enter the second string–fret pair on the same string at the position where the first note ends. Open More note options with F3 and Enter. Move to Connection from preceding fretted note optional with F3 and type hammer-on, pull-off or slide. Choose Preview this entry. If the connection is refused, check that the notes are adjacent in the same part, staff and voice and that the fret changes in the intended direction. Accept the preview with Control+Enter.

## Writing lyrics, dynamics and vibrato

Choose a Voice part and an empty 4/4 measure. Open Describe music with Control+D. Enter the four lines together. Put each sung word in straight double quotation marks so SpeakTab knows which text belongs to the note.

measure 1 beat 1 C4 quarter dynamic piano direction "breathe before the phrase" lyric "Sing"

beat 2 D4 quarter mp lyric "a"

beat 3 E4 quarter mf lyric "new"

beat 4 G4 quarter sfz lyric "song"

Review the words in order: Sing, a, new, song. Sing is soft, a is moderately soft (mp), new is moderately loud (mf), and song has a sudden strong accent (sfz). You can read each word at its note even though the playback voice is wordless. The written breathing direction is attached to the first note.

To compare vibrato, try “A4 half slight vibrato” and “A4 half wide vibrato” in the same empty measure on separate attempts. Undo the first accepted note with Control+Z in Composer before trying the second. Wide vibrato varies the pitch more. For field entry, press Control+E, open More note options with F3 and Enter, then move to Vibrato optional slight or wide with F3. Type slight or wide, or leave the field blank for an unmarked note.

## Bass, ukulele, bowed strings and harp

Create a project for the named instrument, or add a part through Parts and instruments in Composer and choose it as the current part. Enter each example in Describe music (Control+D). Press Control+Enter to compare the proposed music with the description below the phrase.

### Four-string bass

measure 1 beat 1 string 4 fret 0 half mf then string 3 fret 2 half

In standard tuning the open fourth string sounds E1. String 3 at fret 2 sounds B1. Each note lasts two beats.

### Ukulele

measure 1 beat 1 4-0, 3-0, 2-0, 1-3 for 2 beats then upstrum repeat chord for 2 beats

The pitches form a C chord. Open string 4 sounds G4 with high-G tuning or G3 with low-G tuning. The second attack is an upstrum.

### Violin

measure 1 beat 1 A4 half mp direction "arco"; beat 3 B4 quarter staccato; beat 4 C5 quarter tenuto

The direction arco on A4 means to use the bow. B4 is marked staccato (short and detached) and C5 tenuto (held for its full value).

On Compose music, choose Read or edit applied events (Control+H then Control+V), choose the note, then Instrument markings (Control+H then Control+G). For violin, viola or cello, set Bow direction to mark the stroke as up-bow or down-bow. Set a string and finger for each pitch. String 1 is the highest, and finger 0 means open. Use Written direction for this event for words such as arco. Choose Preview instrument markings, then Accept these changes (Control+Enter). Save unfinished markings and return keeps a draft. On Compose music, choose Resume unfinished instrument markings to continue it or Discard unfinished marking choices to remove it.

### Viola

measure 1 beat 1 C3 half p direction "dolce"; beat 3 G3 half mf

The two half notes fill a 4/4 bar. C3 carries p and the written word dolce (sweetly). G3 carries mf.

### Cello

measure 1 beat 1 C2 half pp; beat 3 G2 half mp direction "espressivo"

Each pitch occupies two beats. The dynamic changes from pp to mp, and espressivo (expressively) belongs to G2.

### Harp

measure 1 beat 1 staff 2 C3 whole note; measure 1 beat 1 staff 1 C4 plus E4 plus G4 whole note mf direction "let ring"

The lower C and the upper chord begin together and last four beats. For a seven-pedal diagram, select an applied event and press Control+H then Control+G. The diagram records the pedal positions. You enter the intended sounding pitches separately.

In Instrument markings, enter a lever change in Written direction for this event. For pedals, choose Write a seven-pedal harp diagram at this event and set D, C, B for the left foot and E, F, G, A for the right. Choose Preview instrument markings, then Accept these changes (Control+Enter) in Review. To remove the diagram, clear it in the form, preview and accept.

## Writing kit sounds and pitched timpani

Choose Percussion for a drum kit. In Describe music (Control+D), enter “Bass Drum 1 plus Closed Hi-Hat quarter then Acoustic Snare quarter”. In Review, check that the bass drum and hi-hat play together and the snare follows one beat later. You can use the sound names under [Percussion sounds](#percussion-sounds) at the end of this appendix.

Choose Timpani for pitched drums. Enter “C3 half note mf then G3 half note f”. You should find two pitches, each lasting two beats, with the second louder. If you hear a kit, check the selected part before changing your pitches.

## Marking a phrase across two notes

Start with two accepted notes in the intended part. In Composer press Control+H then Control+P for Expression over a passage. In Expression kind, type crescendo to grow louder or diminuendo to grow softer. Enter the measures and beats at the start and end, the staff and voice, and the starting and ending dynamics. Move to Preview new expression with F3 and press Enter. Read both boundaries, then press Control+Enter in Review to accept.

To add a slur in the same form, type slur in Expression kind. Enter the starting positions of two existing notes in the same part, staff and voice. To sustain notes with the piano pedal, choose a Piano part and type pedal instead. Preview the expression and accept it in Review. To revise an existing range, first choose Propose removing expression for that range and accept its removal. Then enter the new range. Control+Z in Composer outside a field undoes the last accepted change.

## Editing and sharing a copy of a score

Open your score with Open file (Control+O) in Library or in Reading’s Music details and files. When your score opens in Reading, move to Music details and files and expand it. Move to Edit as composition and activate it with Enter. On Review editable music copy, read what can be carried over before selecting Create editable copy.

In the new project press Control+H then Control+V and select a note. For a tie to a following note of the same pitch, open Edit note ties. Review the proposal and accept it. Control+S in Composer saves the editable project.

Control+H then Control+M opens Measure tools. Enter the first and last source measures. To copy them, enter the first measure of an existing empty destination. With F3 and Enter, choose the preview for Insert empty measures, Delete measures and their music, or Copy measures to another place. Check the proposed change across every part before accepting it with Control+Enter. Read the notes on each side of the edit to check ties and expressions that cross a boundary.

To share the accepted notation, press Control+H then Control+E in Composer and choose where to save the MusicXML. Reopen that file in Reading, select the same part and inspect the edited measure. Keep the editable project if you want to return to drafts.

## Composer phrase reference

Use these forms in Describe music, opened with Control+D in Composer outside a text field. Control+Enter previews a local phrase. On Review composition changes, check the proposed part, staff, voice, beat and duration before pressing Control+Enter to accept. Control+H then Control+J keeps the description so you can correct it.

### Choosing a starting point, staff and voice

The cursor gives the part, measure, beat, staff, voice and default duration for your next entry. “measure 2” or “bar 2” moves to the first beat of measure 2. “beat 2.5” moves within the current measure. Position words come before add, enter or write. “in measure 2” and “at measure 2” also work. Use digits for large numbers or decimals. Zero through nine can be spelled out after a full position label.

A note moves the cursor by its length, even across a bar line. Its length becomes the default for the following note: “C4 half then D4” gives two half notes. Accepting the preview retains the final cursor. To make two rhythms begin together, put an explicit measure and beat on each line. Use right hand or RH for piano staff 1, left hand or LH for staff 2, and voice 1 to voice 4 for independent rhythms on one staff.

To change to a part that already exists, enter its displayed name after part, such as “part Piano”, then start the next instruction on a new line. The part change resets the staff to 1. Displayed names are case-insensitive. If using a part ID, match it exactly.

### Pitches, notes, chords and rests

Use a letter A through G and an octave. C4 is middle C. Accidentals can be compact, as in F#4, Bb3, C##4, Cx4 or Dbb4, or spelled out as in “C sharp four” and “F natural four”. An explicit pitch determines the sound. Changing the written key signature alone does not transpose it.

For consecutive notes use “C4 quarter then D4 quarter”. A new line or a semicolon can also separate instructions. Words such as add, play, put, write, enter and please are accepted around a valid note entry. “Play C4 quarter” proposes a new note in this field. Use playback controls to hear an accepted one.

For simultaneous notes use “C4 plus E4 plus G4 half”, “C4 + E4 + G4 half”, “C4 together E4 together G4 half” or “chord C4 E4 G4 half”. Every tone shares the duration. Type the exact pitches for a particular inversion, for example E4 plus G4 plus C5 quarter. A written chord-symbol label by itself adds no sounding notes.

Write “rest quarter” for one quarter of silence. A rest has a duration and no pitch. To use quick form, write quick and follow each pitch with w, h, q, e or s for whole, half, quarter, eighth or sixteenth. In “quick m1 b1 C4q E4e re G4h” the re is an eighth rest. “C4+E4+G4q” gives a quarter-note chord. A dot after a length adds half its ordinary value. Fretted quick entry also accepts “quick 1-3q 2-1e re”.

### Beat coordinates and note lengths

Android Composer measures time in quarter-note units, starting at beat 1. In 4/4, “beat 2.5” is a starting point halfway after beat 2. “For 2.5 beats” is a length. In 6/8 the six eighth-note starts are 1, 1.5, 2, 2.5, 3 and 3.5. A held note can cross a bar line. If the event runs past the end of the score, add measures before trying the phrase again.

Whole, half, quarter, eighth, sixteenth (16th), 32nd, 64th and 128th last 4, 2, 1, 0.5, 0.25, 0.125, 0.0625 and 0.03125 quarter-note beats respectively. Each dot adds half as much time as the previous addition. A dotted half lasts 3 beats, a double dotted quarter lasts 1.75, and a triple dotted quarter lasts 1.875. In Describe music, use triplet, quintuplet or septuplet after a duration when it fits the timing grid. The separate Duration field in Enter music also accepts nonuplet, for nine notes in the time of eight.

For 1.5 beats, try “C4 dotted quarter”, “C4 for one and a half beats” or “C4 1.5 beats”. “C4 for half a beat” gives an eighth. British names also work: semibreve, minim, crotchet, quaver, semiquaver, demisemiquaver and hemidemisemiquaver. For example, “C4 quaver then D4 quaver” gives two eighth notes.

MusicXML can split a long event into tied written values across a beat or bar. That produces one sounding attack. A repeat chord instruction starts a new attack.

### Piano chord names and qualities

Name the root with its octave, the quality and a duration. “C4 major chord quarter” gives a C-major triad. “F3 major seventh chord half” gives a half-note seventh chord. The pitch after a slash supplies the bass, as in “C4 maj9/E3 chord quarter”. For supported extended or slash chord names without octave numbers, the default root is in octave 4. Give a basic chord its root octave.

The 26 supported qualities are major, minor, diminished, augmented, sus2, sus4, 7, major seventh, minor seventh, diminished seventh, half diminished, 6, minor sixth, add9, minor add9, add11, 9, major ninth, minor ninth, 11, 13, 7b5, 7#5, 7b9, 7#9 and 7#11.

Accepted short names include maj, min, m, dim, aug, maj7, major7, min7, m7, minor7, dim7, m7b5, dominant seventh, dominant7, sixth, m6, suspended second, suspended fourth, maj9, m9 and m(add9). For example, try “C4 maj7 chord quarter”. To choose your own spacing, list the pitches.

### String and fret entry

Use string 1 fret 0, 1 fret 0 or 1-0 for the open first string. The first number identifies the string in the part’s tuning list. The second is a fret from 0 to 36. Tuning, capo and fret determine the pitch. Enter only the strings that sound. The letter X is unavailable as a muted fret.

To check or change the guitar, bass or ukulele tuning, on Compose music choose Parts and instruments, then the part. In Tuning with string 1 first separated by spaces, enter the open pitches in string-number order, beginning with string 1. For standard guitar enter E4 B3 G3 D3 A2 E2. For four-string bass enter G2 D2 A1 E1. For high-G ukulele enter A4 E4 C4 G4, or end with G3 for low-G. Set Capo 0 to 12 as needed. Choose Preview part settings and Accept these changes (Control+Enter). Existing pitches and fingerings must still agree.

For a chord, separate string-fret pairs with commas or plus signs, or use the word chord, as in “chord 1-0 2-1 half”. In one description, repeat chord or same chord reattacks the immediately preceding chord in that part. Again can repeat the preceding pitches. A fresh description starts a new context.

For a downstroke, use downstrum, down strum, downstroke or strum down. For an upstroke, use upstrum, up strum, upstroke or strum up. The spellings downsturm and upsturm are also understood. Playback spreads the attacks across the strings in the selected direction.

### Guitar chord shapes

The following 45 shapes apply to a six-string Guitar part in standard tuning. Append a duration to the name, as in “Am(add9) chord quarter” or “Cmaj9/E chord quarter”. Each pair below gives string then fret, with string 1 highest and fret 0 open. Unlisted strings are silent. For bass, ukulele, another tuning or a different voicing, give the exact pairs.

* G chord — 6-3, 5-2, 4-0, 3-0, 2-3, 1-3.
* C chord — 5-3, 4-2, 3-0, 2-1, 1-0.
* D chord — 4-0, 3-2, 2-3, 1-2.
* A chord — 5-0, 4-2, 3-2, 2-2, 1-0.
* E chord — 6-0, 5-2, 4-2, 3-1, 2-0, 1-0.
* Am chord — 5-0, 4-2, 3-2, 2-1, 1-0.
* Dm chord — 4-0, 3-2, 2-3, 1-1.
* Em chord — 6-0, 5-2, 4-2, 3-0, 2-0, 1-0.
* F chord — 6-1, 5-3, 4-3, 3-2, 2-1, 1-1.
* Bm chord — 5-2, 4-4, 3-4, 2-3, 1-2.
* G7 chord — 6-3, 5-2, 4-0, 3-0, 2-0, 1-1.
* C7 chord — 5-3, 4-2, 3-3, 2-1, 1-0.
* D7 chord — 4-0, 3-2, 2-1, 1-2.
* A7 chord — 5-0, 4-2, 3-0, 2-2, 1-0.
* E7 chord — 6-0, 5-2, 4-0, 3-1, 2-0, 1-0.
* B7 chord — 5-2, 4-1, 3-2, 2-0, 1-2.
* Cmaj7 chord — 5-3, 4-2, 3-0, 2-0, 1-0.
* Am7 chord — 5-0, 4-2, 3-0, 2-1, 1-0.
* Em7 chord — 6-0, 5-2, 4-2, 3-0, 2-3, 1-0.
* Dsus2 chord — 4-0, 3-2, 2-3, 1-0.
* Dsus4 chord — 4-0, 3-2, 2-3, 1-3.
* Asus2 chord — 5-0, 4-2, 3-2, 2-0, 1-0.
* Asus4 chord — 5-0, 4-2, 3-2, 2-3, 1-0.
* Cadd9 chord — 5-3, 4-2, 3-0, 2-3, 1-3.
* Gadd9 chord — 6-3, 5-2, 4-0, 3-2, 2-0, 1-3.
* Dadd9 chord — 5-5, 4-4, 3-2, 2-3, 1-0.
* Aadd9 chord — 5-0, 4-2, 3-4, 2-2, 1-0.
* Eadd9 chord — 6-0, 5-2, 4-4, 3-1, 2-0, 1-0.
* Am(add9) chord — 5-0, 4-2, 3-4, 2-1, 1-0.
* Dm(add9) chord — 5-5, 4-3, 3-2, 2-5, 1-5.
* Em(add9) chord — 6-0, 5-2, 4-4, 3-0, 2-0, 1-0.
* Cmaj9 chord — 5-3, 4-2, 3-4, 2-3, 1-3.
* Cmaj9/E chord — 6-0, 5-3, 4-5, 3-4, 2-3, 1-0.
* Em9 chord — 6-0, 5-2, 4-0, 3-0, 2-0, 1-2.
* D9 chord — 5-5, 4-4, 3-5, 2-5, 1-5.
* Gmaj7 chord — 6-3, 5-2, 4-0, 3-0, 2-0, 1-2.
* Dmaj7 chord — 4-0, 3-2, 2-2, 1-2.
* Dm7 chord — 4-0, 3-2, 2-1, 1-1.
* Amaj7 chord — 5-0, 4-2, 3-1, 2-2, 1-0.
* Emaj7 chord — 6-0, 5-2, 4-1, 3-1, 2-0, 1-0.
* C/E chord — 6-0, 5-3, 4-2, 3-0, 2-1, 1-0.
* G/B chord — 5-2, 4-0, 3-0, 2-0, 1-3.
* D/F# chord — 6-2, 4-0, 3-2, 2-3, 1-2.
* Fmaj7 chord — 4-3, 3-2, 2-1, 1-0.
* E7#9 chord — 6-0, 5-7, 4-6, 3-7, 2-8.

### Harmonics and connections on one string

Name the harmonic type, string, base fret, touching fret and duration. “String 1 fret 0 natural harmonic touch fret 12 for 1.5 beats” sounds E5 in standard tuning. For an artificial harmonic, “string 1 fret 3 artificial harmonic touch fret 15 for 1.5 beats” sounds G5. Touching fret, touch at fret and node fret are accepted alternatives.

Measure the distance to the touching point from the base fret. A distance of 12 gives an octave; 7 or 19 gives an octave plus a fifth; 5 or 24 gives two octaves. On an open first string these sound E5, B5 and E6 respectively. When you change tuning, capo or a harmonic’s pitch, check that the base and touch still produce the intended note.

For a hammer-on, pull-off or slide, use two consecutive ordinary notes in the same part, staff and voice on the same string. The second must be higher for a hammer-on or slide up, and lower for a pull-off or slide down. The interval can span up to two octaves. The spellings hammer on, hammer-on and hammeron are accepted. For a pull-off you can also use pull off, hammer off or hammer-off. See [Choosing a harmonic, hammer-on, pull-off or slide](#choosing-a-harmonic-hammer-on-pull-off-or-slide) earlier in this appendix for complete entries.

### Lyrics, directions, dynamics and articulation

Use lyric or lyrics before straight double quotation marks for the text to sing on one event. Use words, direction, instruction or marking for a written direction on that note. For example, enter C4 quarter lyric "Hello" direction "gently". Close each pair of quotation marks. Quoting keeps words such as then within the lyric. The entry form keeps one lyric per event. A quoted word such as rubato or pizzicato is retained as written text.

Add a dynamic after a note, as in “C4 quarter mf” or “C4 quarter dynamic mf”. You may also precede a symbol with dynamics or marked. Write dynamic piano for p because Piano can identify an instrument part. A dynamic continues on that staff until another marking changes it.

Available symbols are p, pp, ppp, pppp, ppppp, pppppp, f, ff, fff, ffff, fffff, ffffff, mp, mf, sf, sfp, sfpp, fp, rf, rfz, sfz, sffz, fz, n, pf and sfzp. More p letters indicate softer levels and more f letters louder ones. mp is moderately soft and mf moderately loud. n means niente.

Accepted words include pianississimo, pianissimo, mezzo piano, mezzo forte, forte, fortissimo, fortississimo, soft, softly, loud, loudly, sforzando, sforzato, rinforzando, rinforzato, fortepiano, sforzando piano, sforzato piano and niente. The attack marks sf, sfz and fz strengthen a note. rf and rfz reinforce it. sfp, sfzp or sfpp then soften. fp falls from loud to soft and pf rises from soft to loud. Similar playback effects keep their distinct written symbols.

Choose one articulation per event. Use staccato, staccatissimo, tenuto, accent, accented, strong accent, strong-accent or marcato. “C4 quarter staccato mf” gives a detached attack at mezzo forte. For fields, press Control+E in Composer and expand More note options to reach Dynamic marking optional and Articulation optional. For a dynamic over several notes, press Control+H then Control+P for Expression over a passage.

### Score settings and changes

Tempo. Enter “tempo 100”, “tempo to 100”, “set tempo 100” or “set tempo to 100”. Use 10 to 1000 quarter notes per minute. The written tempo is a score setting. The playback speed percentage is a practice setting.

Title. Enter title, title to, set title or set title to, followed by 1 to 1000 characters. If the title includes then or a semicolon, enclose it in straight double quotation marks, as in title "Then we sing".

Time signature. Use “time 3/4”, “time signature 3/4”, “set time 3/4” or “set time signature to 3/4”. The top number is 1 through 32. The bottom number can be 1, 2, 4, 8 or 16. This sets the opening meter. For a change starting later, open Measure tools with Control+H then Control+M and choose Time signature at a measure.

Length. Use measures, measures to, set measures or set measures to, followed by 1 through 500. “Add 4 measures” extends the piece by four. When shortening a score, first move or remove any music that would fall past the new ending.

Key. Enter “key G major”, “key to G major”, “set key G major” or “set key to G major”. Minor works in place of major. You can spell out sharp or flat, or use #, b, ♯ or ♭. Keys up to seven sharps or flats are supported, from C-flat major through C-sharp major and A-flat minor through A-sharp minor.

Remove one event. Press Control+H then Control+V in Composer and select a note, chord or rest. In Describe music enter delete selected or remove selected. The word event or note can follow selected. Preview names the whole selected event. Use Edit this event to remove just one pitch from a chord.

Transpose. “Transpose measures 1 to 2 by 2 semitones” raises those measures in the current part. “Transpose measure 2 by -1 semitone” lowers just measure 2. The range is inclusive and the amount can be −48 to 48. A fretted part keeps the same string for each written pair. If a resulting fret is out of range, use another fingering before trying the change again.

### When a phrase needs a correction

Each description produces one proposal. A rejected instruction leaves the previous score in place. Return to the description, correct the named item and preview again. Use one explicit starting position for each independent rhythm. For a sequence use then or a new line, and for a chord use plus. Close quotation marks around words.

A description can have up to 100,000 characters and 500 instructions. The score can have 1 to 16 parts, 1 to 500 measures and at most 20,000 events, with up to 32 pitches in a chord. Choose an appropriate part, staff and voice before entering overlapping rhythms.

Some changes use their own controls. Set tuning or capo and add a part under Parts and instruments. Select an applied pitched event for Edit note ties. For a broader request, use F3 and Enter in Composer on Connection and ChatGPT models. Return to Describe music and choose Interpret with the selected ChatGPT connection. Read a clarification under Read ChatGPT composition replies. In Your reply to ChatGPT use F3 and Enter on Send reply to ChatGPT. Enter in the multiline field starts another line. Review a returned proposal before accepting it.

## Percussion sounds

Choose a Percussion part. In Composer press Control+E, move to Choose a percussion sound with F3 and press Enter. Move to the sound and press Enter. In Describe music you can use the same names. For example, kick or bass drum selects Bass Drum 1, snare selects Acoustic Snare, and open hat selects Open Hi-Hat. The 47 choices below follow the order in the app.

Acoustic Bass Drum, Bass Drum 1, Side Stick, Acoustic Snare, Hand Clap, Electric Snare.

Low Floor Tom, Closed Hi-Hat, High Floor Tom, Pedal Hi-Hat, Low Tom, Open Hi-Hat.

Low-Mid Tom, Hi-Mid Tom, Crash Cymbal 1, High Tom, Ride Cymbal 1, Chinese Cymbal.

Ride Bell, Tambourine, Splash Cymbal, Cowbell, Crash Cymbal 2, Vibraslap.

Ride Cymbal 2, Hi Bongo, Low Bongo, Mute Hi Conga, Open Hi Conga, Low Conga.

High Timbale, Low Timbale, High Agogo, Low Agogo, Cabasa, Maracas.

Short Whistle, Long Whistle, Short Guiro, Long Guiro, Claves, Hi Wood Block.

Low Wood Block, Mute Cuica, Open Cuica, Mute Triangle, Open Triangle.
