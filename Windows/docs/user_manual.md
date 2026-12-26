# SpeakTab for Windows User Guide

For SpeakTab 1.0.102

## Table of contents

- [Introduction](#introduction)
- [Installing and starting SpeakTab](#installing-and-starting-speaktab)
- [Important terms](#important-terms)
- [Opening music files](#opening-music-files)
- [Moving through the music](#moving-through-the-music)
- [Reading guitar tabs and chord charts](#reading-guitar-tabs-and-chord-charts)
- [Reading your instrument or voice](#reading-your-instrument-or-voice)
- [Finding music to read](#finding-music-to-read)
- [Playing and practising a passage](#playing-and-practising-a-passage)
- [Other reading options](#other-reading-options)
- [Saving and exporting readings](#saving-and-exporting-readings)
- [Using voice commands and asking questions](#using-voice-commands-and-asking-questions)
- [Working from printed music](#working-from-printed-music)
- [Creating and editing a score](#creating-and-editing-a-score)
- [Getting help and changing keyboard shortcuts](#getting-help-and-changing-keyboard-shortcuts)
- [Troubleshooting and support](#troubleshooting-and-support)
- [Appendix A. Windows menus](#appendix-a-windows-menus)
- [Appendix B. Windows keyboard shortcuts](#appendix-b-windows-keyboard-shortcuts)
- [Appendix C. Guided tutorials and checked practice](#appendix-c-guided-tutorials-and-checked-practice)
- [Appendix D. Braille music lessons and exercises](#appendix-d-braille-music-lessons-and-exercises)
- [Appendix E. Composition lessons and phrase reference](#appendix-e-composition-lessons-and-phrase-reference)

# Introduction

This guide covers the current Windows Reader, Composer, practice, repair and help commands. Features labelled experimental have their limits explained in the relevant sections.

SpeakTab helps you read, hear and practise music. It can describe the notes and rhythms in a score, read guitar tabs and tablature for other instruments, and report the chord changes in a song. You can read those descriptions with a screen reader or refreshable Braille display. If a score has several parts, you can follow the instrument or voice you want to learn and listen to that part as you practise.

Start with a music file you already have, or try an included practice piece. You can search for more music later. SpeakTab reads supported score files, text tabs and chord charts. Press Ctrl+O to open a supported recording and estimate its chords. Press Ctrl+P to play the recording and hear the detected chord changes. The music may be written for one instrument or voice, or for several parts together.

The file determines which details are available. For example, a score may give you the pitches and rhythm of a passage without saying which fingers to use.

You can move by beat or measure, follow lyrics with their notes, or jump to a chord change or a named section. To learn a difficult passage, you can slow it down, repeat a few measures and gradually bring the speed back up. You can also listen to other parts for accompaniment, mark a place to return to and leave yourself a practice note.

You can save SpeakTab’s written description as Text, Markdown, Word, HTML or textual Braille Ready Format (BRF). You can take any of these files to another computer or device. Saved Text readings can also move between SpeakTab copies, with the original score when needed; the saving and transfer chapters explain how. BRF lets you read the words in contracted or uncontracted English Braille on a compatible device. For supported MusicXML scores, SpeakTab separately offers experimental music Braille, which represents the notes and rhythms themselves.

Voice commands let you control the music while your hands are on your instrument. Built-in help, guided tutorials and practice exercises teach the controls. You can also ask ChatGPT, Claude or Gemini a written question about the score or talk through a passage with SpeakTab’s live AI teacher. Written questions and the live AI teacher need their respective connections.

If you write music, SpeakTab’s Composer lets you enter and edit notes, hear what you’ve written, and export it as MusicXML, Guitar Pro or MIDI. The guide also includes lessons in composition and music Braille.

# Installing and starting SpeakTab

## Download and start the Windows app

Download SpeakTab 1.0.102 for Windows (ZIP) from the SpeakTab website:

<https://speaktab.pages.dev/>

The ZIP contains SpeakTab and its supporting files in one download.

In File Explorer, open SpeakTab-Windows.zip from wherever you saved it. Choose Extract All and choose where to keep SpeakTab. After extraction, open SpeakTab.exe.

Keep the extracted SpeakTab folder together; it includes playback sounds and help.

## What you’ll hear when SpeakTab starts

On first use, the Welcome introduction opens with focus in Introduction topics. Read a topic, then close the introduction to reach the Reader, the main window where you read and practise music.

* Alt+C: Activate Close introduction.

## Choose the interface language

* Alt+S, then L: Open Settings > Interface language.

Choose English or Italiano, then activate Save. Close and reopen SpeakTab to apply the choice. The selected language controls the Reader, Composer, status messages, Welcome guide, built-in help and the matching User Guide and Keyboard Shortcuts files. The fixed Voice control phrases and Composer phrase syntax remain English; speak or type their examples exactly as shown. Titles, chord symbols, lyrics and directions supplied by a music file stay as written. General MIDI instrument and percussion sound names remain in English because they are stored sound choices. The same Windows app contains both language choices. This is the English edition of the guide; an Italian Word and RTF edition is available with the same release.

## Helpful keystrokes to get started

In the Reader, these commands get you started:

* Ctrl+D: Open an included practice example.
* Ctrl+Shift+H: Open Guided tutorials.
* F1: Explain the control that has focus.

Opening music files and Moving through the music explain how to start reading and move through a piece.

Uncheck Show this introduction whenever SpeakTab starts to go directly to the Reader on future launches. To reopen the introduction later:

* Alt+S, then W: Open Show welcome guide at startup.
* Tab to Open welcome guide now, then Space: Reopen the introduction.

## Updating an existing copy

The Reader’s window title shows your SpeakTab version. If you use SpeakTab 1.0.68 or later, check for updates from the Reader:

* Alt+H, then E: Open Check for updates from Help.

The SpeakTab updates window checks automatically. Read Update status to find out whether a newer version is available. If SpeakTab offers an update at startup, choosing Yes opens this same window.

When a newer version is available:

* Alt+I: Choose Download and install.

Choose Yes to confirm. SpeakTab downloads and verifies the update, installs it in the current program folder and restarts. To check again or leave the window:

* Alt+E: Check again.
* Alt+L: Close the updates window and return to the Reader.
* Alt+D: Open official downloads in your browser.

If you use SpeakTab 1.0.67 or earlier, download the complete Windows ZIP from the SpeakTab website:

<https://speaktab.pages.dev/>

Extract it into a new folder and start SpeakTab.exe there. Keep the old folder so your music and saved readings remain available. Saving and exporting readings explains how to use those readings in the new copy.

# Important terms

When SpeakTab describes music, it tells you which part you are reading and where you are in that part. These terms will help you make sense of that description.

## A score and its parts

A score contains the written music for a piece. A part is the music for one instrument or singer. A staff is the set of lines on which notes are written. One part can use more than one staff. A piano part, for example, often uses two. The word voice has a musical meaning here. Two voices on the same staff are two lines of music, each with its own rhythm.

## Beats, measures and positions

A beat is the pulse you count as you play. A measure, also called a bar, groups beats together. “Measure four, beat two” means the second beat of the measure numbered four. A position is a place in the part that you can read on its own. Several notes sounding together can share one position. Two notes played one after the other within the same beat can have separate positions.

## Tablature and chord charts

Tablature, or tab, tells you where to play. On a fretted instrument, tab can give the string and fret. A chord chart gives chord names. When the chords are printed above lyrics, their placement helps you tell when to change chord as you sing. Press Ctrl+O to open a chord sheet. In Notes and chords, Left or Right Arrow moves to the previous or next chord change or lyric cue. Ctrl+Page Up or Ctrl+Page Down moves by measure. A practice beat with only a number has no row. New words have their own place even when the chord holds. Ctrl+1 shows the original sheet, including its full lyric lines.

## An original file, a reading and a project

The original file is the music you bring to SpeakTab. A reading is SpeakTab’s written description of the part you chose. A saved Text reading keeps that one part, your place, any passage you set to repeat, and your practice notes. The original score still contains the other parts if you want to study them later. A Composer project holds music you are writing or editing.

# Opening music files

* Ctrl+O: Open file from the Reader or Composer.

Open the score, tab, chord chart or saved reading from wherever you saved it. SpeakTab opens it in the Reader. A SpeakTab project opens in the Composer; PDF and image choices are explained later.

When an original score has several parts, choose the instrument or voice you want to read. A one-part score opens directly. While the original is open, you can change parts:

* Ctrl+T: Open Choose musical part.

The Reader shows your selected place in Notes and chords. If SpeakTab cannot open a file, read its message and check the filename ending below.

## Filename endings at a glance

These are the letters after the last dot in a filename. They can help you recognize a file someone sends you.

**Guitar Pro:** .gp3, .gp4, .gp5, .gpx, .gp

**MusicXML:** .musicxml, .xml, .mxl (compressed MusicXML)

**MuseScore:** .mscz, .mscx

**MIDI:** .mid, .midi

**Printed music and scans:** .pdf, .png, .jpg, .jpeg, .tif, .tiff

Plain text: .txt (text tab, chord chart or saved Text reading); .tab, .asc, .chord, .chords, .crd, .cho, .pro (other tabs and charts)

Saved Markdown readings: .md

**Audio recordings for chord analysis:** .wav, .wave, .mp3, .flac, .ogg, .oga, .opus, .m4a, .aac, .wma, .aif, .aiff, .aifc, .mp4, .m4b

**Editable SpeakTab projects:** .speaktabscore

## Estimating chords from an audio recording

SpeakTab can estimate a chord guide from a recording without a score. Press Ctrl+O to open one complete recording without separating the vocals and instruments. If you already have a separate audio file for one part (a stem), you can open it on its own. The analysis runs locally on your computer and does not change the original audio file.

* Ctrl+O: Open a WAV, MP3, FLAC, OGG/Opus, M4A/AAC, WMA or AIFF file.
* Escape or Cancel in Analyze audio for chords: Cancel the analysis and return to the previous reading.

SpeakTab estimates the key, tempo and chord changes and opens a chord guide in the Reader. Measure 1 begins with the first supported musical passage. The guide leaves out opening and closing material with no detected chord or supplied lyric line. In Notes and chords, press Left or Right Arrow to reach the previous or next chord change or lyric cue. Ctrl+Page Up or Ctrl+Page Down moves by measure. The guide names the first chord and each change. During a held or uncertain chord, only beats with a new cue appear. A lyric on its own is selectable. The measure and beat numbers show where each cue occurs in the recording. Press Alt+Shift+C for Current chord or suggestions to hear the full chord at the selected beat or find out whether it is unclear. Press Ctrl+1 for Music source or score summary. The recording can be up to 30 minutes long.

To include timed lyrics, place an LRC file beside the recording with the same base name and the .lrc extension, then press Ctrl+O to open the recording. A timed sung line in the LRC can begin before the first detected chord and still appear in measure 1. SpeakTab can also reuse a local timed analysis from SpeakTab Audio Chords that matches the recording. If neither source supplies lyrics, the Reader can use that companion’s installed offline recognizer and cached model to estimate words from the recording. Check those words by listening. When you move by beat, each timed word appears once where it starts. If only the line has a time, the whole line appears once where it starts. A word sung twice appears at both of its sung positions. Without usable lyrics, a chord guide still works.

The guide gives estimated harmony. It can miss a passing chord or place a change on a different beat. For written notes, rhythms or fingerings, compare it with an existing instrument score. Press Ctrl+S to save the guide as Text, then Ctrl+O to open the score. Press Ctrl+O and open the saved Text guide to return. It keeps its timed lyrics and chords. Ctrl+P uses the linked original recording. You can leave any separate stems where they are.

Detected chord names follow the interface language and the Note names setting (Alt+S, then R, then M). With English and letter note names, SpeakTab shows F major, D minor and B flat major with F in the bass. With Italian and Do/Re/Mi note names, it shows Fa maggiore, Re minore and Si bemolle maggiore con il basso in Fa. Slash chords name the bass note as well as the main chord.

Chord analysis requires x64 Windows and the Microsoft Visual C++ v14 x64 Redistributable. If SpeakTab asks for this component, download the installer from Microsoft at https://aka.ms/vc14/vc_redist.x64.exe, run it, then reopen SpeakTab and press Ctrl+O to try the recording again.

If Windows cannot open a recording, use a PCM WAV copy. SpeakTab reads PCM WAV directly. To keep the original format for MP3, FLAC, Ogg/Vorbis, Opus, AIFF or WAV, you can install the optional 64-bit libsndfile decoder.

Download the libsndfile 1.2.2 Windows 64-bit ZIP from https://github.com/libsndfile/libsndfile/releases/download/1.2.2/libsndfile-1.2.2-win64.zip. Open the ZIP and copy libsndfile-1.2.2-win64\bin\sndfile.dll into the folder containing the SpeakTab application. If that folder is read-only, copy the DLL to %LOCALAPPDATA%\SpeakTab\Codecs\libsndfile-1.2.2 instead. Create that folder if necessary. Open SpeakTab and press Ctrl+O to retry the file. M4A/AAC, WMA, MP4 and M4B require a compatible Windows decoder or a PCM WAV copy. APE, WV, MKA, MPC, RealAudio and DSD files are unsupported.

# Moving through the music

After you open a score, Ctrl+2 focuses Notes and chords so the arrow keys move through the music. Use it again if the arrows start reading Beat attributes instead.

Both commands describe the position you selected; neither moves you to another beat:

* Tab: Open Beat attributes. This always gives the full details SpeakTab can read here, including pitches and durations, any supplied lyrics or written marks, and notes still sounding when timing is known.
* Ctrl+3: Open Explanation of current beat in your chosen reading style. If you chose Concise or Compact, this version is shorter while Tab stays full.

In the full reading style, the two may sound alike. Use Tab when you want to check every available detail.

## Move by position, beat or measure

Press Ctrl+2 to focus Notes and chords. Left or Right Arrow moves to the previous or next position with something to read. A new note, written rest, marking, chord change or lyric can have its own row. When written notes and a chord share a position, you land on a note. Press Down Arrow through the notes to reach the chord name. Press Up Arrow to return to the notes. Empty beats have no row, so the beat or measure number can jump. A tied note keeps its written duration, and Ctrl+P plays the music with its original timing. A beat is the pulse you count, but two short notes can occupy separate positions within one beat. With focus in Notes and chords:

* Right Arrow: Move to the next written position.
* Left Arrow: Move to the previous written position.
* Up Arrow and Down Arrow: Inspect another note or string sounding at the same position.

To move by the counted pulse, even when a beat contains several written positions:

* Ctrl+Shift+Down: Move to the next beat.
* Ctrl+Shift+Up: Move to the previous beat.

To move a whole measure at a time:

* Ctrl+Page Down: Move to the next measure.
* Ctrl+Page Up: Move to the previous measure.

As you move through Notes and chords, SpeakTab names a supplied written length, such as quarter note, eighth note, dotted half note or quarter rest. A tuplet note or rest says only its written value, such as “eighth note” or “eighth rest.” The beat position shows where it falls, and Braille music retains its tuplet sign. Press Tab for full Beat attributes if you need the ratio. It does not add a beat count to a written value. If the file has no reliable written length, it says “measured length” followed by the numeric length in quarter-note beats.

A concise Reader row may name two different things. Dynamic: forte (f) identifies the written loudness mark; f means play loudly. Possible change to E (inferred from notes) identifies a separate suggested E chord, with no printed chord symbol at that position. Press Tab for full Beat attributes to check the source details.

## Go to a measure and check your place

For a measure you know by number:

* Ctrl+G: Open Go to measure. Enter the number in Measure number and choose Go.

To hear where you landed:

* F11: Report the current measure and beat.

If a measure contains no readable position, SpeakTab may land on the next available measure.

## Follow a chord or section change

When the file includes chord names, these commands move between changes:

* Alt+Right Arrow: Move to the next chord change.
* Alt+Left Arrow: Move to the previous chord change.

Press Ctrl+2 for Notes and chords. Alt+Right Arrow jumps to the next chord change and Alt+Left Arrow jumps to the previous one. If written notes and a chord share the destination, you hear a note when you arrive. Press Down Arrow through any other note or string rows to read the chord name below them. Up Arrow returns through those rows. Left or Right Arrow continues through the music from the same position. With a staff selected, Left and Right follow new notes on that staff. If the position contains only a chord, you hear its name as soon as you land there.

When the file labels sections, use:

* Alt+Shift+Right Arrow: Move to the next section.
* Alt+Shift+Left Arrow: Move to the previous section.

If the file has no useful section labels, Ctrl+G opens Go to measure so you can choose a numbered measure. Appendix B lists other commands for finding markings and reading score details.

# Reading guitar tabs and chord charts

## Choosing your guitar or bass part

With an original guitar or bass score open, choose the part you want if SpeakTab offers a part list. A one-part score opens directly.

A guitar part can give you strings and frets, pitches and rhythm in staff notation, or both. Guitar Pro can carry either kind of writing, including classical guitar music. MusicXML and MuseScore files can also include string and fret markings. A chord chart may give you only a chord name and the word where it changes. If that is the music you have, go to Following chords and lyrics in this chapter.

## Reading your first string and fret

For an optional worked example, press Ctrl+O in the Reader and open the included beginner-melody.musicxml practice score from SpeakTab's Samples folder. Its first two notes show pitch, string and fret together.

The first note is E4 on string 1, the thinnest string of a standard six-string guitar. Fret 0 means an open string.

The next note is D4 on string 2 at fret 3. SpeakTab reports a separate finger number only if the score supplies one.

The second note is a quarter note. Beat attributes may also include a written playing mark when the score supplies one.

## Reading a chord

At a chord, several notes sound together. Up Arrow and Down Arrow move among their pitches. When the score supplies them, SpeakTab also reports each guitar note's string and fret.

## Checking a text tab or chord chart

In a text tab, SpeakTab may estimate the timing when the source does not supply durations. The next section covers chord charts and lyrics.

A plain-text chord chart can already use Nashville numbers as its printed chord symbols, for example | 1 | 4 | 5/7 | 6m |. SpeakTab preserves those numbers. It does not invent playable notes, fingering or exact beat timing from a chart that supplies only numbers.

* Ctrl+O: Open a saved plain-text numeric chord chart from wherever you saved it.
* Ctrl+N: Open New tab for pasting to enter or paste a numeric chart.
* Ctrl+Enter: Read the entered tab or chart text.

A bare chart gives inferred practice positions. At beat 1 of each printed chord position, SpeakTab names that supplied chord once, even when the same symbol is printed again later. Inferred beats 2 through 4 give their location without repeating the chord or inventing a hold instruction. Compare bar and lyric placement with the source; use a scored file or Composer if you need specified notes and rhythms.

A plain-text sheet may put several Nashville number chords before lyrics in parentheses on the same source line, without barlines or beat timing. Open that saved .txt file with Ctrl+O, then press Ctrl+1 to read and move through its complete original text. SpeakTab keeps the printed numbers and lyrics together as source lines. Press Up Arrow or Down Arrow in the source text to choose a line, then press Ctrl+Alt+Y to hear its printed number chords in order and its supplied lyrics in one view. The heading says Chart line chords and lyrics. A source line is not a musical measure, and its spacing does not verify beats, note pitches or voicings. If a source line has no recognized number-and-lyric pair, continue reading the original text with Ctrl+1.

If a saved .txt file supplies lyrics alone, open it with Ctrl+O and press Ctrl+1 to read the complete text. SpeakTab keeps it as a text-only reading: no chords, frets, beats or measures are verified from those words. Use the original source to check missing lines. For optional accompaniment ideas, press Ctrl+R to open Ask or correct this reading, choose a connected Answer provider such as ChatGPT, Claude or Gemini, and ask. Any chords it offers are labelled suggestions, separate from supplied lyrics and from the original reading.

## Following chords and lyrics

In a chord sheet, a chord name above a word shows where the change belongs. Use the chord-change commands from Moving through the music to reach another change.

* Alt+Shift+L: Read printed lyrics at the selected beat.

A chord name does not tell you how to pick or strum. A beat-specific mark appears in Beat attributes at its written position. For general picking or strumming directions in the source, Ctrl+Shift+W opens Written picking and strumming. The opening Beat attributes also identifies a recognized general pattern as guidance for the piece, without assigning it to that beat.

## Reading Nashville numbers

Nashville numbers describe a chord by its place relative to a chosen major tonic. In C major, C is 1, Am is 6m and G/B is 5/7. SpeakTab keeps the printed chord name and adds the number in the Reader; this setting does not change the score or playback.

* Alt+S, then R, then N: Open Settings > Reading > Nashville numbers.

Choose Off for printed chord names alone, Use written major key to follow a supplied major key and its changes, or choose an explicit major tonic. The choice belongs to the current reading. For a text chord chart without a key, or a score with a minor or ambiguous key, choose the major tonic you want to count from. A source that already prints numbers keeps those numbers without a second conversion.

* Ctrl+2: Return to Notes and chords to read a chord with its Nashville number.
* Alt+Right Arrow: Move to the next chord change.
* Alt+Left Arrow: Move to the previous chord change.

When Use written major key has no usable major key, Reader status asks you to choose a tonic. If a chord name cannot be interpreted, SpeakTab leaves that name unchanged instead of guessing a number.

## Reading a whole measure of chords and lyrics

For a scored file or a parsed chord chart, Measure chords and lyrics presents the selected measure as read-only text in beat order. It reports each printed chord position once at its source position and the lyrics supplied there. When Nashville numbers are on, the printed chord also has its number. An inferred practice measure does not establish exact bar or lyric timing; a chord carried from an earlier measure is labelled as context, not a new printed chord. The heading states the written key or chosen tonic, and missing printed chords or supplied lyrics are named.

* Ctrl+Alt+Y: Open Measure chords and lyrics for the selected measure.
* Alt+N, then Y: Open the same view through Navigate > Measure chords and lyrics.
* Ctrl+Page Down: Move to the next measure before opening the view again.
* Ctrl+Page Up: Move to the previous measure before opening the view again.

Close the view to return to the same Reader position. If a beat has no chord or lyric, check the original file: SpeakTab reports only information supplied or recovered for that position.

For a text-only Nashville sheet with number chords and lyrics in parentheses, the same Ctrl+Alt+Y command opens Chart line chords and lyrics for the source line at or after the cursor. It lists the printed numbers and lyrics and says that no musical bar or beat timing was supplied. To examine another line, close the view, press Ctrl+1, use Up Arrow or Down Arrow in the original text, and press Ctrl+Alt+Y again. Alt+N, then Y is the equivalent menu route. Ctrl+Page Down and Ctrl+Page Up move among measures only when the opened reading has measure positions.

## Included music for guitar

The included practice pieces include beginner-melody.musicxml, beginner-chords.musicxml, beginner-fingerpicking.musicxml and beginner-guitar-practice.txt. The first begins on the open first string, then uses frets 3, 1 and 3 on string 2, each written as a quarter note.

# Reading your instrument or voice

When you open an ensemble score, you may want the alto line in a choir, the clarinet part in a band or the cello in a quartet. SpeakTab follows the part you choose. The same reading controls work for a melody, a line of words or a drum pattern. What changes is the information attached to each note.

## What you can read in your music

A score can give you the notes, rests and rhythms for each part. In a vocal part, a syllable may be attached to the note it is sung on. In a drum part, the score may identify a hit as a snare drum or cymbal.

## Score information

To check information supplied with the score:

* Ctrl+Shift+I: Open Score information for its key, time signature and available parts.
* Ctrl+1: Read its retained source text or summary.

## Reading notes, rests and markings

Beat attributes can include pitch, duration, lyrics, fingering or a written mark for the selected position. The score determines which details are available.

For a melody, listen for the note name and how long it lasts. On a flute line, Beat attributes can also give a written breath mark. For a transposing instrument such as a B-flat clarinet, MusicXML can say how far the instrument sounds above or below the written pitch. For example, a written C on a B-flat clarinet sounds as B-flat.

On a violin, viola or cello line, a note may carry a written up-bow, down-bow or finger number. On a harp part, a written arpeggio mark tells you to sound the notes of a chord in succession. These details appear in Beat attributes when the score includes the corresponding markings.

For a vocal part, Beat attributes can give you the note and its sung syllable together.

In a drum kit part, a position may name a snare, bass drum or several sounds played together. A sticking mark tells you which hand to use when the score gives one. Score information lists the supplied instruments and markings.

## Reading a two-staff score

Press Ctrl+O in the Reader and open the included 01-Piano.musicxml from SpeakTab's Samples folder. It has one Piano part with two staves. In its first measure, the upper staff begins on C4 while the lower staff holds C3; both belong to the same part.

For another example, press Ctrl+O and open 03-Voice-and-piano.musicxml from the Samples folder. It has a separate Voice part and a Piano part with two staves. Choose Piano in the part list to read its upper and lower lines; choose Voice to read the singer's line. Following a staff in a piano part under Other reading options explains how to focus one piano staff later.

# Finding music to read

Online search is optional. Results vary by source, and a search may not find a usable file even when the music exists elsewhere.

* F2: Open Find song tabs and chord charts from the Reader.
* Alt+F, then F: Open Find music, which also includes written scores.

Enter an artist or composer, a title, or both. Source filter chooses which site or collection to search. In Find music, All music sources is the starting choice.

* Enter from a search field: Run Search now.

For a narrower tab or chord search, Source filter can select GTPtabs, ChordLines or TabFan. Find notation below includes written score collections. A source choice does not guarantee a particular arrangement or part.

Music results distinguishes Checked music, a file SpeakTab has inspected, from Website page, a link that only opens your browser.

* Ctrl+L: Focus Music results.
* Enter: Open the selected result.

For Checked music, press Enter on its row or Alt+D for Download and open. SpeakTab saves the file with the song title first in its filename in the My Music folder beside SpeakTab.exe, writes a matching .source.txt source note when possible, and opens the music in the Reader. For Website page, Enter opens the source in your browser; no music has been imported yet.

If the website offers a supported file, download it there. Return to the Reader, press Ctrl+O, and open the file from wherever you saved it.

An Ultimate Guitar result may open an interactive page or ask you to sign in. Use a Guitar Pro download if that arrangement offers one. A page that only plays or displays music is not itself a file SpeakTab can open.

If the page has selectable tab or chord text, select just the music text and press Ctrl+C. Back in the Reader's Notes and chords:

* Ctrl+V: Import the copied music. The same command can accept a supported page address if that is what you copied.

If SpeakTab cannot recognize the copied material, try a supported downloadable file. A picture, video or protected viewer may provide no text to copy.

To try different search words after reading the results:

* Ctrl+F: Return focus to Artist or composer to search for. Change the artist or title, then activate Search now again.

AI search is optional in either search window:

* In Find music, Tab to AI search the web and press Space.
* In Find song tabs and chord charts, Tab to Search with AI and press Space.

Connect ChatGPT if asked. SpeakTab checks candidate pages, but a search may find no usable file.

For a separate search of written score collections, Ctrl+Shift+F opens Find notation. Enter a composer or title and choose a source; open a downloaded file in the Reader.

# Playing and practising a passage

With a score open, you can leave the selection on the note you are studying. Playback starts at the opening measure or the first beat of an active practice loop.

* Ctrl+P: Start at the beginning of the score or the active loop. Press Ctrl+P again to pause or resume in place.
* Ctrl+Shift+P, or Alt+P, then S: Stop playback and return focus to the current beat in Notes and chords.

The stop message remains available in Status. If playback cannot start, choose OK in the error dialog to return to the same note.

Turn on local voice commands with Ctrl+Alt+L, then say "stop", "stop playback", or "stop music"; playback stops and focus returns to the current beat.

Playback repeats a passage if you set a loop. Voice playback commands are covered under Using voice commands and asking questions. The Playback menu alternatives are listed in Appendix A.

## Which playback settings are saved

Settings > Playback and practice contains choices with different scopes. Speed, practice tempo and Instrument sound for this reading affect the music you have open. A saved Text reading keeps those choices.

Default speed, tempo and guitar options sets starting values for future readings without changing this one. Apply playback defaults to this reading copies them here. Count-in, Follow playback and Play notes as you move are remembered across readings; Playback parts chooses a mix for the current session.

## Use a MIDI foot pedal

A connected MIDI foot pedal can trigger Reader commands without taking your hands off the instrument. It does not change the score or replace the keyboard.

* Ctrl+Alt+F7: Open MIDI foot pedal control.
* Alt+S, then P, then I: Open the same control through Settings > Playback and practice.

MIDI input device has focus when the window opens. Choose your connected pedal. Tab to Find a pedal action if you want to narrow the action list. Tab to Pedal actions and assigned messages and select an action. The first choices are Next beat, Previous beat, Next measure, Previous measure, Play or pause, Stop playback and Where am I. The list also includes supported Navigate and Playback commands and loop, bookmark and speed commands from Practice.

Alt+L in this window activates Learn selected action. Press and release the pedal once. MIDI pedal status names the message it learned. Repeat for other actions. To remove one assignment, select its action, press Alt+C for Clear selected action. Alt+E switches Enable MIDI foot pedal control on or off; choose on, then Alt+S saves. SpeakTab remembers the chosen input and assignments for this Windows account.

The pedal can learn MIDI notes, control changes and program changes. If no device appears, reconnect it and open the setting again. If Save says no action is assigned, learn one before enabling control. Keyboard shortcuts continue to work.

SpeakTab sends its announcements through the screen reader. If you want private speech, choose earphones as the screen reader's output in its own settings. MIDI foot pedal control does not switch your Windows audio device. Test your pedal and speech output before playing.

## Changing playback speed

Playback speed changes how fast you hear this reading. It does not change the notes or written tempo.

* Ctrl+Shift+Page Down: Slow playback by ten percentage points.
* Ctrl+Shift+Page Up: Speed playback up by ten percentage points.
* Ctrl+Alt+Shift+5: Restore normal speed, 100 percent.
* Ctrl+Shift+F8: Report the current speed percentage.
* Ctrl+F11: Report the written tempo and effective beats per minute at your position.

For an exact speed, open Speed, tempo and instrument sound:

* Alt+S, then P, then S: Open this window under Settings > Playback and practice.

Enter the speed percentage and choose Apply. If the score supplies no tempo, set Practice beats per minute in the same window.

## Playing an audio guide

Press Ctrl+P to play the original recording from the beginning of the audio file, including any lead-in before the first chord. An active practice loop starts at its first marked beat. In Notes and chords, Left or Right Arrow moves between readable cues, and Ctrl+Page Up or Ctrl+Page Down moves by measure. A selected or restored reading position can be anywhere in the guide when you press Play.

Press Ctrl+P again to pause or resume in place. Ctrl+Shift+P stops and returns focus to Notes and chords. Escape cancels playback preparation. To repeat a range, press Ctrl+Shift+9 to set the first and last measures, then Ctrl+P. Playback starts at the loop start and repeats through its last beat at the recorded speed.

During playback, SpeakTab announces the first chord you hear and then each chord change, including changes within a measure. While the chord holds across beats or measures, or the harmony is uncertain, the chord announcement stays silent. Status shows a timed lyric line when it begins. If the chord holds, the new line appears on its own. Further beats and chord changes skip a line you have already read. Press Alt+N, then R for Reader status to read the latest playback message. To move the selection as the recording plays, turn on Follow playback with Alt+S, then P, then F. F12 quiets announcements and suspends automatic following until announcements resume.

* F12: Silence or resume playback announcements, including chord names. While announcements are silent, chord cues are skipped instead of being saved to speak later.

## Changing playback volume

The following shortcuts adjust the volume of score playback and original recordings independently of speech. If you already assigned one of these keys to another command, that assignment takes priority. The volume command remains available in the Playback menu.

* Ctrl+Alt+Plus (+): Increase playback volume by ten percentage points. On a US keyboard press Ctrl+Alt with the =/+ key, without Shift.
* Ctrl+Alt+Minus (-): Decrease playback volume by ten percentage points.
* Ctrl+Alt+Space: Mute or unmute playback.
* Ctrl+Alt+Period (.): Report the current playback volume.
* Alt+P, then V: Increase playback volume by ten percentage points from Playback > Volume up 10%.
* Alt+P, then O: Decrease playback volume by ten percentage points from Playback > Volume down 10%.
* Alt+P, then M: Mute or unmute playback from Playback > Mute or unmute playback.
* Alt+P, then R: Report the current playback volume from Playback > Current playback volume.

Volume starts at 100 percent and changes in steps of 10 between 0 and 100. Raising the volume while muted unmutes playback. Each change is shown in Status and announced. The level lasts for the current SpeakTab session and returns to 100 percent after you restart SpeakTab.

## Repeating a measure or a passage

* Ctrl+Shift+L: Open Loop measures with First measure and Last measure both set to the selected measure.
* Ctrl+Shift+9: Open the same Loop measures window to choose a range of measures.

Steady loop playback speed percent is available for either route. Enter a value from 25 to 200. To increase speed after complete repetitions, check Increase playback speed automatically after complete loop repetitions, then set Starting speed, Target speed, Increase in percentage points and Complete loop repetitions before each increase. Choose Enable loop, then press Ctrl+P to play. At the target speed, the passage keeps repeating.

For a loop that begins or ends inside a measure:

* Ctrl+Shift+1: Mark the first position of the loop.
* Ctrl+Shift+2: Mark the last position and enable the loop.

If the loop clips the wrong note, mark both endpoints again.

If the wrong measure is shown, cancel, select the intended measure and press Ctrl+Shift+L again. Cancel preserves the previous loop and speed. For a measure range, check that the last measure follows or equals the first.

* Ctrl+Shift+8: Stop automatic speed increases and keep the current loop and speed.
* Ctrl+Shift+0: Clear the loop so playback can continue beyond it.

## Hearing the pulse before you play

Under Settings > Playback and practice, these options help you follow the pulse:

* Alt+S, then P, then O: Set a four-beat count-in before playback.
* Alt+S, then P, then F: Turn Follow playback on or off so the reading position advances with the music.
* F12: Silence or resume automatic note, beat, measure and chord announcements during playback. The music keeps playing.

For a rhythm without a score:

* Alt+R, then D: Open Practice drums.

Choose Drum rhythm, Drum tempo in BPM and Drum volume percent.

* Tab to Start / apply, then Space: Start the drums or apply the changed rhythm.
* Tab to Stop, then Space: Stop the drum pattern.
* Alt+R, then J: Stop practice drums from the Reader.

## Playing other parts while reading one

Open the original multi-part score if you want accompaniment while reading one part. The part you read and the parts you hear are separate choices.

* Alt+S, then P, then L: Open Playback parts under Settings > Playback and practice.

In Parts to hear, use Up or Down Arrow to highlight a part and Space to check or uncheck it. You may leave the part you are learning unchecked to hear accompaniment without that line. Tab to All parts, Other parts, Solo highlighted part, Mute highlighted part, or Clear all, then press Space to apply that choice. Mute highlighted part unchecks only the highlighted part. Clear all unchecks every part; check at least one before confirming. Tab to OK and press Enter to save the mix without starting playback. Escape cancels the chooser in one step.

* Ctrl+Shift+M: Start the checked parts immediately without changing the part you are reading. If you have not chosen a mix, Playback parts opens first; confirm its Play checked parts button to start.

If you hear nothing, check for rests and make sure a sounding part is checked.

* Alt+S, then P, then P: Turn Play notes as you move on or off.

After you confirm the mix with OK, Ctrl+Shift+M or Playback > Play checked parts starts those parts from the beginning of the score or active loop. Ctrl+P or Playback > Play or pause starts the reading part in a MusicXML, MuseScore, or Guitar Pro score, and all channels in a MIDI score. While a checked mix is playing, Ctrl+P pauses or resumes it. The confirmed mix lasts for this session.

## Choosing a playback sound

If the automatic sound makes a part hard to hear, choose another playback sound for this reading. It changes what you hear, not the written notes or fingerings.

Open the Speed, tempo and instrument sound window described under Changing playback speed.

* Tab to Instrument sound for this reading: Choose an available sound by name in the list.
* Tab to Apply, then Space: Use the chosen sound.

Play a passage to compare it. Choose Automatic (use the score instrument) in the same list to return to the score's sound.

For speed, tempo and guitar playback defaults in future readings:

* Alt+S, then P, then D: Open Default speed, tempo and guitar options; choose Save defaults after making your choices.
* Alt+S, then P, then A: Apply saved playback defaults to the current reading.

The default window does not choose Instrument sound for this reading. Save a Text reading to keep that sound and the other current-reading choices with it. Optional SoundFont and built-in guitar sound choices are listed in Appendix A.

For automatic nylon guitar sound, press Alt+S, then P, then S; set Instrument sound for this reading to Automatic (use the score instrument), then activate Apply. With Reader SoundFont automatic or built-in, a Guitar Pro part identified as nylon or classical guitar uses local CC0 FreePats Spanish classical guitar recordings. The 44.1 kHz mono samples work offline and respond to supplied soft or strong dynamics. Steel acoustic guitar keeps its existing SoundFont or selected original acoustic sound. MIDI imports, harmonics and pitch bends keep SoundFont playback.

An explicit sound choice for this reading or a custom SoundFont takes priority. Choose a custom SoundFont with Alt+S, then P, then R, then C. Restore automatic SoundFont with Alt+S, then P, then R, then U; choose built-in sounds with Alt+S, then P, then R, then S. The built-in acoustic guitar sound menu (Alt+S, then P, then B) controls generic or steel guitar playback.

## Marking a place and writing a reminder

* Ctrl+B: Bookmark the selected position.
* Ctrl+Shift+J: Return to the most recent bookmark.
* Alt+Shift+K: Open Choose a saved bookmark to visit an earlier place.

To remove a bookmark, select it in Saved bookmarks by measure and beat, choose Delete selected bookmark and confirm. A practice note at that position stays in place.

* Ctrl+Shift+Y: Open Write or edit a practice reminder.

Enter what you want to practise and choose Save note. To remove the reminder, clear Personal practice note and save again.

## Returning to your place and notes

* Alt+R, then U: Save your current practice position.
* Alt+R, then R: Read the practice note at or before your position, or the first later note.
* Alt+R, then I: Open the list of saved practice notes.

For numbered bookmarks, use the direct shortcut matching the number:

* Alt+Shift+1: Jump to bookmark 1.
* Alt+Shift+2: Jump to bookmark 2.
* Alt+Shift+3: Jump to bookmark 3.
* Alt+Shift+4: Jump to bookmark 4.
* Alt+Shift+5: Jump to bookmark 5.
* Alt+Shift+6: Jump to bookmark 6.
* Alt+Shift+7: Jump to bookmark 7.
* Alt+Shift+8: Jump to bookmark 8.
* Alt+Shift+9: Jump to bookmark 9.
* Alt+Shift+0: Jump to bookmark 10.

For numbered practice notes, use:

* Ctrl+Alt+1: Jump to practice note 1.
* Ctrl+Alt+2: Jump to practice note 2.
* Ctrl+Alt+3: Jump to practice note 3.
* Ctrl+Alt+4: Jump to practice note 4.
* Ctrl+Alt+5: Jump to practice note 5.
* Ctrl+Alt+6: Jump to practice note 6.
* Ctrl+Alt+7: Jump to practice note 7.
* Ctrl+Alt+8: Jump to practice note 8.
* Ctrl+Alt+9: Jump to practice note 9.
* Ctrl+Alt+0: Jump to practice note 10.

If that numbered place has not been saved in this reading, SpeakTab reports it and keeps your place. The Practice menu also offers these submenus:

* Alt+R, then Q: Open Jump to numbered bookmark.
* Alt+R, then Z: Open Jump to numbered practice note.

SpeakTab keeps reminders for the same file and part on this computer. A saved Text reading carries its selected part, place and practice state when you move it to another computer. Saving and exporting readings explains how to save one.

# Other reading options

## Finding musical markings

* Ctrl+Shift+G: Open Find a marking.

With a structured score open, the Marking and direction list offers next or previous bend, slide, trill, vibrato and dynamic. Choose one and press Enter to Find. Escape cancels.

The search wraps within the selected part. SpeakTab moves to the match, or reports that none was found and keeps your place.

At a bend or slide, read Beat attributes for the amount or destination when the score supplies it.

## Checking fretted part tuning and capo

For a fretted part, Tuning reports the pitch of each open string and a positive capo fret if supplied by the score. With a capo, fret 0 still names an open string.

* Ctrl+4: Open Tuning.

If the score supplies tuning, read the report. Escape closes Tuning without changing it. If tuning is missing and you want to enter one, stay in Tuning:

* Tab: Reach User-provided tuning, high to low.

For a six-string tab, enter a name such as Drop D, or six pitches from string 1 to string 6. Standard tuning is E4 B3 G3 D3 A2 E2.

* Enter: Apply the entered tuning and close Tuning.

For text tab, the entry changes practice playback. For a structured score, it is kept as a labelled note while playback follows the score's pitches. To keep the entry for reopening:

* Ctrl+S: Open Save file. Choose Text and save.

## Keeping a reference alongside a score

A reference is another source for the piece you are reading: a tab, chord or lyric sheet, or supported score file. Written ChatGPT and the live AI teacher can compare it with your open score when you ask about a chord change, lyric or section. The score remains your main reading; SpeakTab does not line up measures or change either file.

* Ctrl+Alt+F: Open Add reference file.

Choose the reference file from wherever you saved it. The same command works for every supported reference type. Check its key, part and verse order before relying on a difference. For a fretted part, also check any supplied tuning and positive capo fret.

* Alt+F, then L: Open Manage reference file from File. It offers Add reference file and Remove reference for this reading.

Save the reading as Text to keep the reference with it. Remove reference detaches the source from this reading; save again to remember the removal. Neither action deletes the reference file.

## Following a staff in a piano part

When reading a piano part with two supplied staves, press Ctrl+2 to focus Notes and chords. Up and Down Arrow move through every item at the current beat. Stop on a note from the staff you want to follow. Right and Left Arrow then find the next or previous new note on that staff, skipping beats without a new note there. This also works in other structured multi-staff scores while staff labels are hidden. For a piano part, Ctrl+F1 and Ctrl+F2 can also choose a staff:

* Down Arrow in Notes and chords: Move to the next item at the current beat.
* Up Arrow in Notes and chords: Move to the previous item at the current beat.
* Ctrl+F1: Focus staff 1, the upper staff.
* Ctrl+F2: Focus staff 2, the lower staff.

Ctrl+F1 or Ctrl+F2 finds music on that staff at the current position, or the next or previous written event when that position has none. Up Arrow and Down Arrow move among items at the current beat. After you select an item or choose a staff directly, use these commands:

* Right Arrow in Notes and chords: Move to the next new note on the selected staff.
* Left Arrow in Notes and chords: Move to the previous new note on the selected staff.
* Ctrl+Alt+Page Down: Move to the next written note or rest on the selected staff.
* Ctrl+Alt+Page Up: Move to the previous written note or rest on the selected staff.

Left and Right Arrow skip beats without a new note on the selected staff, including beats with only a rest or a continuing note. Ctrl+Alt+Page Up and Ctrl+Alt+Page Down move to the previous or next written note or rest on that staff. These commands stop at the staff's boundary. Without a staff choice, Left and Right Arrow use the shared score timeline. Ctrl+Shift+Up and Ctrl+Shift+Down move one beat across all staves, even after you choose a staff. Ctrl+Page Up and Ctrl+Page Down move by measure. In a text field, arrows still move the caret. Staff focus does not hide or mute the other staff.

* Alt+N, then S: Open Navigate > Move by beat across all staves.
* Ctrl+Shift+Up: Move to the previous beat across all staves.
* Alt+N, then S, then P: Move to the previous beat across all staves.
* Ctrl+Shift+Down: Move to the next beat across all staves.
* Alt+N, then S, then N: Move to the next beat across all staves.
* Alt+N, then D, then A: Read the selected staff in this measure.

For another supplied staff label, use Choose staff:

* Alt+N, then D, then C: Open Choose staff.

If staff labels are hidden, Show staff and voice labels makes them visible:

* Alt+S, then R, then S: Open Show staff and voice labels under Settings > Reading.

Staff numbers identify the written lines; a score may give separate hand instructions.

## Choosing note names and pitch labels

Note names chooses whether SpeakTab's generated music descriptions say C, D, E or Do, Re, Mi. It works with either interface language. Chord symbols, lyrics and other text supplied by the file stay as written. The choice does not change playback:

* Alt+S, then R, then M: Open Note names under Settings > Reading. Choose Do, Re, Mi or C, D, E, save, then close and reopen SpeakTab.

Pitch labels is a separate setting. It chooses whether a note is named at its sounding octave, its written guitar-staff octave or as supplied by the file. It does not change playback. The choice is remembered for later scores:

* Alt+S, then R, then I: Open Pitch labels under Settings > Reading.

Sounding pitch uses the octave you hear. The guitar's low open E sounds E2, the same E2 you would name on a piano for that sound. Guitar staff octave gives the traditional written guitar pitch E3 for that same string, one octave higher than the sound. As supplied follows the pitch labels in the file, so it may differ between scores. Choose the one you want and apply it.

## Reading a MIDI performance

MIDI records a performance as notes and times.

With a MIDI file (.mid or .midi), SpeakTab starts with all sounding channels together. A channel can carry one instrument's line. SpeakTab lists sounding channels by number and may show an instrument sound label.

To follow one line in music with several sounding channels, choose the musical part:

* Ctrl+T: Open Choose musical part.
* Enter: Read the selected line.

Choose All MIDI channels to read the combined music again. MIDI can tell you which pitches sound and when. For sung words, written fingerings or a guitarist's choice of string and fret, consult a score or tab that includes those details.

## Reading musical text on a Braille display

A connected Braille display follows screen-reader focus in Notes and chords and Beat attributes. To change measures in the Reader, send the same previous and next measure commands you use on the computer keyboard through the display's keyboard emulation. The display's own panning follows its screen reader; it is not a separate SpeakTab measure command.

## Exploring experimental music Braille

For a supported MusicXML score, the optional Braille music panel shows an experimental music Braille representation of the selected measure. Compare a familiar passage with its source.

* Alt+Shift+B: Open the Braille music panel, or return focus to it while it remains open.
* Ctrl+Left: Show the previous measure in this panel.
* Ctrl+Right: Show the next measure in this panel.

These panel measure commands also work when the display emulates their keystrokes. They are specific to this panel; the Reader keeps its usual measure commands.

* Ctrl+2: Return focus to Notes and chords without closing the panel.
* Escape: Close the panel.

### Optional JAWS support for the experimental panel

Ordinary Reader text on a connected Braille display needs no SpeakTab JAWS setup. The following optional setup is only for the experimental Braille music panel with JAWS 2026 or 2027:

* Alt+S, then B: Open Set up Braille for JAWS.

SpeakTab checks the JAWS settings for your Windows account. If it finds existing custom SpeakTab scripts, it leaves them in place. After a successful setup, restart SpeakTab before using the panel with JAWS.

# Saving and exporting readings

Save file (Ctrl+S in the Reader when a reading is open) makes a Text reading you can resume or a readable copy for another app. Export music files is a separate command for MIDI, MusicXML and experimental music Braille.

## Save a reading

In the Reader, open the standard Save file window:

* Ctrl+S: Open Save file.

In Save file, choose the folder and enter a name in File name. Use Save as type to choose Text, Word, Markdown, HTML, contracted textual Braille or uncontracted textual Braille. Text is the first choice. Activate Save. For Text, SpeakTab creates a .txt reading in the folder you chose; the original score is unchanged.

A Text (.txt) reading keeps the selected part, descriptions, your place, practice loop, playback speed, practice tempo, instrument sound, reminders and any tuning you entered. Open the saved .txt file with Ctrl+O from wherever you saved it, even if the original score is unavailable. Keep the original if you may want another part or the full notation.

A Text reading created from an audio recording also keeps the estimated chord guide and the path to the original audio file. If playback reports that the original file is missing, restore it to its original location or press Ctrl+O to open the recording from its new location and create a fresh guide.

If you close or switch with unsaved changes, SpeakTab asks whether to save, leave without saving or keep the reading open. If a save fails, SpeakTab reports the problem and keeps your reading open. Check the folder or file name, then press Ctrl+S to try again.

## Choose a default folder

The Saved readings setting chooses the starting folder for a new Text reading. You can still save somewhere else each time. The default remains after you restart SpeakTab:

* Alt+S, then S, then F: Open Choose saved readings folder under Settings > Saved readings.

SpeakTab checks that the chosen folder is writable. Changing the default does not move saved files. Earlier Text files stay where you saved them; if the folder check fails, the setting stays as it was.

## Reopen a saved reading

Ctrl+O opens the File > Open file window. Choose a saved Text (.txt) reading from wherever you saved it and open it. The reading returns with its selected part, saved place and practice state. Alt+Shift+O opens the saved Text reading linked to the current score and part when one exists.

The saved Text file can reopen even if the original score has moved. To choose another part or read the full notation, open the original score with Ctrl+O. If a saved file cannot be found, check the folder you chose when saving; changing Settings > Saved readings > Choose saved readings folder (Alt+S, then S, then F) does not move earlier files.

## Back up SpeakTab readings

Back up the Text files wherever you saved them, along with any original scores you need for other parts. A Text reading carries its selected part and practice state.

## Readable copies

In the same Save file window, choose Word, Markdown, HTML or textual Braille in Save as type and save the copy. Word opens in a word processor; HTML opens in a browser; Markdown is editable text; textual Braille translates the reading's words, not its musical notes. These copies do not update the resumable Text reading.

For textual Braille, Save as type offers contracted and uncontracted choices. Keep the original score if someone also needs its notation or other parts.

### Add several practice notes with Markdown

Markdown is optional when you want to write several practice reminders in a text editor. One position in an exported .md file can look like this; SpeakTab supplies the measure, beat and position lines:

Example measure and beat lines: ## M1; ### B1: ...

<!-- speaktab-position: 0 -->

<!-- speaktab-note:start -->

Practise this entrance slowly, then play it at tempo.

<!-- speaktab-note:end -->

Keep the actual measure, beat and position lines that SpeakTab exported. Replace only the reminder sentence between that position's note markers, then save the .md file.

Open the same unchanged score and part in SpeakTab, then import the edited Markdown:

* Alt+R, then 0: Open Import practice notes from Markdown under Practice.

Choose the .md file, review the matching positions, and activate Import practice notes. SpeakTab adds the new comments without replacing existing notes, bookmarks or music. If the score version or part does not match, it stops without importing; reopen the original used for the Markdown copy.

## Export music files

Export music files is for MusicXML from Guitar Pro, MIDI for playback, or experimental music Braille from MusicXML. It does not make a saved Text reading:

* Alt+F, then 7: Open Export music files.

Choose the file type in Export format, then save it. For MIDI, choose the parts and speed you want; a MIDI file does not carry printed lyrics or fingerings. For MusicXML or music Braille, compare important passages with the original after export.

## Moving a reading to another device

To move a Windows reading, save it as Text and copy its .txt file to another device. On another Windows computer, open that file as a normal reading. To receive music from Android on Windows, copy its original score or exported MusicXML and open it as a normal reading. Android is more experimental; its guide explains how to open a copied Windows Text reading there.

# Using voice commands and asking questions

SpeakTab offers three separate options: local voice commands move through a reading, written ChatGPT, Claude or Gemini questions return text, and the live AI teacher talks with you about a passage. Use the one that fits the task.

## Control a reading by voice

Voice control listens through a microphone using Windows English speech recognition. Open a reading, then turn listening on or off:

* Ctrl+Alt+L: Turn Voice control on or off.

Once it is listening, try these spoken commands:

* “where am I”: Report the selected measure and place.
* “next note”: Move to the next navigable written position, which can be a rest.
* “next played note”: Skip ahead to the next supplied pitched attack.
* “previous measure”: Move to the preceding measure.
* “go to measure twelve”: Move to measure 12.
* “read details”: Describe the selected position.

Next note and next played note move through the music in time. To inspect pitches sounding together at the current position without moving in time:

* “read all notes here”: Read all supplied simultaneous pitches, from low to high, including reliably timed held notes.
* “next note in chord”: Start at the lowest pitch, then step higher on each repetition.
* “previous note in chord”: Start at the highest pitch, then step lower on each repetition.

The full accepted phrase list, including staff and playback commands, opens with:

* Ctrl+Shift+X: Open Voice control phrases.

If a phrase is missed, check the default microphone, Windows microphone permission and installed English speech recognition. Say “stop listening” when you are done.

## Ask a written question

A written question can clarify a marking, chord or passage in the open reading. SpeakTab keeps the answer as text for a screen reader or Braille display. Asking does not change the score. The live AI teacher and local Voice control are separate.

* Ctrl+Shift+C: Open written questions.
* Ctrl+Alt+J: Focus Answer service. Choose ChatGPT account, Claude API key or Gemini API key.

For ChatGPT, press F4, complete account sign-in in your browser, then return to SpeakTab. Ctrl+Alt+C reads its connection status. This saved connection also serves the default in-app score repair choice.

* For Claude, enter a Claude Console API key in the masked field and press Enter to load models. For Gemini, enter a Google AI Studio API key; the suggested model is ready, or press Enter to load other models. Ctrl+Alt+M focuses the model list. Claude and Gemini keys stay only until this chat closes. The repair window has its own key field. Website subscriptions do not connect these API modes; API use can incur separate charges.

To ask about the open reading, include the part and measure when they matter:

* F5: Focus the written question field.
* Enter in that field: Send the question.
* F6: Focus the full written answer.
* F7: Replay the written answer.

The question field clears after sending. A new question uses its own text and the current reading, without sending earlier exchanges. Pressing F5 after an answer, or typing a new question, clears the previous answer from the answer field. Ask for a brief answer or a full explanation with notes and durations. Compare musical claims with the score.

* Ctrl+Alt+S: Switch automatic spoken written answers on or off.

The answer remains readable when automatic speech is off. Escape or Close chat clears the question, answer and session-only Claude or Gemini key. Ctrl+2 returns to the score while the chat stays open. To dictate, Tab to Start microphone questions (sends on pause), press Space, speak and pause. Check the recognized words and reply. Choose Stop the selected answer service in that window to end dictation.

## Take a live teacher lesson

The live AI teacher speaks with you about the current passage. It is separate from written questions and local voice commands. It uses an OpenAI API key and can incur charges.

Set up the key, voice and microphone before a lesson:

* Ctrl+Alt+O: Open AI teacher voice and key setup.

Enter the key, choose whether to remember it, select the microphone and teacher voice, set the speaking speed, then choose Save. To hear a sample:

* Ctrl+Alt+T: Test the AI teacher voice.

With the reading open, begin and end the lesson with:

* F8: Start the continuous AI teacher.
* F9: Stop the AI teacher and its microphone.

The teacher responds aloud about the active reading. If it does not begin, check its status:

* Ctrl+Alt+I: Read AI teacher status.

During a lesson, change its speaking speed with:

* Ctrl+Alt+Up: Raise the teacher speaking speed.
* Ctrl+Alt+Down: Lower the teacher speaking speed.

# Working from printed music

Printed music may contain staff notation, tab, letter-name or Nashville-number chords, lyrics, or a mixture. For paper music, make a scan or photo. Open a saved PDF or image with Ctrl+O from wherever you saved it, and keep the original for comparison. A source with only lyrics supplies words, not the source song's chords, key, melody or timing.

A PDF opened with Ctrl+O offers three reading choices. An image opened that way goes to the in-app repair window. In this release, the F2 search window's Read downloaded sheet music control is marked unavailable: local recognition of printed staff notes is disabled. Open an existing MusicXML or Guitar Pro file with Ctrl+O. For printed staves in a PDF or image, use optional in-app AI repair (Alt+F, then 9, then R) described below and compare every recovered note, part and measure with the original before using or saving it.

SpeakTab does not identify printed staff notes locally in this release. Optional AI repair can return a separate score for inspection, but its parts, stems, pitches and rhythms are not verified by the app. Keep the original file and compare the beginning, later passages and end before relying on a recovered score.

## Choose a PDF reading method

In PDF reading choices:

* Alt+T: Read available PDF text (limited) for words, chords or some tab.
* Alt+A: Open in-app AI repair; choose ChatGPT, Claude or Gemini in Repair assistant.
* Alt+W: Prepare ChatGPT website or Work prompts.

Opening an AI choice prepares a request; it does not send the file.

## Read available PDF text

Read available PDF text first checks for selectable six-string tab, then reads available words and chords from PDF text or OCR. It cannot turn printed staff notes into a score. Check every page, chord position and fret number against the original; numbers in a chart can be mistaken for frets. If pages or words are missing, do not treat the reading as complete. This choice needs no ChatGPT sign-in.

If Choose PDF reading appears, the PDF contains a named Nashville-number chart and a separate selectable string/fret interpretation. Tab to Yes and press Enter to read the number chart with supplied lyrics; its four-beat count is inferred, not verified sung timing. Tab to No and press Enter to read the selectable string/fret positions; the dialog gives their position and page counts, and they may be incomplete or mistaken. Tab to Cancel and press Enter to keep the previous reading. Compare the selected reading with all relevant pages of the PDF.

## Repair printed notation in SpeakTab

In-app repair keeps the work in SpeakTab. It tracks progress and lets you open the result without a separate download. The ChatGPT connection used for written questions works here too. Its request asks AI to identify the source material page by page and preserve printed staff notes, TAB, letter-name and Nashville-number charts, lyrics-only lines and mixtures. For a genuine text-only chart, text may be the appropriate result; written notes and rhythm need a checked score. AI suggestions must be identified separately from supplied chords and lyrics.

Alt+F, then 9, then R opens Repair with AI for the current file. The repair window names the file and requests the whole piece. Change What the AI should repair for a particular page or passage. To repair a different file, choose File > PDF and score repair > Repair another file with AI (Alt+F, then 9, then N).

Tab to Assistant and choose ChatGPT saved connection, Claude API key or Gemini API key. For ChatGPT, Alt+E reconnects the account if needed. For Claude, enter a Claude Console key in Provider API key, then choose Load models. For Gemini, enter a Google AI Studio API key; the suggested model is ready, or choose Load models for another text model. Check Repair model for the selected file. The repair-window key is session-only and separate from written questions. No file is sent until you choose Send file to AI for repair (F5).

When the source, request, assistant and model are right:

* F5 in the repair window: Send the file for repair.
* F6 in the repair window: Read progress, the finished report and any missing passages.
* Alt+O in the repair window: Open the recovered score or text reading. A partial result is labelled provisional.

Compare the beginning, later passages and end with the original. Check printed number qualities and slash bass, chord placement over lyrics, chord-only bars, unchorded lines, and written notes or rests where present. A readable result can still contain errors; do not infer a major tonic, sung rhythm, fingering or missing words from an uncertain source.

If repair returns text only, Alt+O activates Open returned text in reader. Press Ctrl+1 there to read the returned words as a read-only source. No verified chord, note, beat or measure positions come from lyrics alone. Compare the words with the original; the original file is unchanged.

## Use ChatGPT in a browser

The website has sometimes been quicker. It uses a separate sign-in, and SpeakTab does not attach or send your file there automatically. From the Reader or repair window:

* Ctrl+Shift+R: Open prepared ChatGPT website prompts.

Choose Convert original file, or Correct previous ChatGPT result for a replacement. The prepared request distinguishes staff notation, TAB, chord charts, lyrics-only material and mixtures, and asks for source facts and uncertainties. Tab to Copy request and open website, then press Enter. In the browser, paste the request, attach the original and send it. Download the returned file, then open it in SpeakTab from wherever you saved it.

Compare the result with the original. For missing passages or corrections, use Review and repair uncertain music in Appendix C.

# Creating and editing a score

Use Composer to write a score. Ctrl+Shift+N starts a new score. F11 reports which Composer page is open and the useful routes from it. Ctrl+E opens Enter notes for direct selection. Describe music to add or change is the text box for typed musical instructions. Ctrl+D focuses Describe music to add or change in Composer. It does not add a note or change its length. Typing in the box also adds nothing until Ctrl+Enter previews the words and Ctrl+Shift+Enter applies them after review. Directly selected notes go onto Score with Enter and announce the next measure and beat. Ctrl+Alt+G goes to Score and focuses Applied score reading so you can check them without a preview. Interpret with ChatGPT (Alt+I) runs only if you choose it. Ctrl+Alt+Enter opens the applied score in the full Reader; Ctrl+S saves the editable project and unfinished work.

## Starting a score

* Ctrl+Shift+N: Open New score from the Reader or Composer with Parts ready for selection.

New score opens with focus in Parts. Use Up Arrow or Down Arrow to choose an instrument or ensemble. Tab to Time signature: beats per measure, Time signature: beat unit, and Key signature. The defaults are 4/4 and no sharps or flats. Tab to Create score and press Space. To name the score first, press Shift+Tab from Parts to reach Title. The Composer opens on Enter music.

The top and bottom numbers make the time signature: 4/4 means four quarter-note beats in each measure. Key signature specifies the written sharps or flats; no sharps or flats means C major or A minor. The New score choices start in measure 1. To change those starting signatures later, press Ctrl+Shift+T from any Composer page. In Time signature and key signature, choose Time signature: beats per measure, Time signature: beat unit, and Key signature, then activate Preview change. Check the proposal and press Ctrl+Shift+Enter to apply it. A signature set for a later measure remains in effect there; use Measure tools > Set measure directions or signature to change it.

* Alt+W in the Reader score: Return to your open Composer project at the same place, without opening the part chooser.

To make an editable copy of a MusicXML score you are reading, press Ctrl+Alt+E or choose File > Edit as composition (Alt+F, then E). That separate action is explained later in this chapter.

Enter music offers typed descriptions and a route to Enter notes. Score holds the music already applied to your composition. Applied score reading lets you read that music while composing. Review changes is for typed descriptions, optional note review and other proposed edits.

In Composer, F11 tells you the current page and where to go next. Ctrl+Tab moves to the next page and Ctrl+Shift+Tab moves to the previous page. Tab and Shift+Tab move among controls on that page; press Space on a button.

## Entering and checking notes

* Ctrl+E: Open Enter notes in Composer. The relevant pitch, string or percussion selector has focus for the chosen part.

For Piano, Pitch letter has focus; Tab once reaches Pitch octave. Ctrl+Alt+U focuses Duration. Choose the letter, octave and written value, then press Enter once from the focused note control. A screen reader alert reports the note added and the next measure and beat; F11 repeats your place and what Enter will do without moving focus. For a chord, choose each pitch and press Ctrl+Alt+A to collect it without moving; Enter adds the complete chord once. To type instead, press Ctrl+E inside Enter notes, type C4 quarter in Piano note or chord, then Enter. Type C3 whole and G3 whole as separate entries for successive lower-staff notes. C4+G3 whole joins simultaneous upper- and lower-staff notes. Piano normally chooses the staff from pitch; leave Staff at Automatic from pitch for typed C3. Show additional note options contains Pitch accidental and a Staff override for exceptions.

After four upper-hand quarters in measure 1, the alert's measure 2 is only the next upper-hand place; measure 2 has no notes yet. To add a lower whole in measure 1, set Pitch octave to 3 and Duration to whole (Ctrl+Alt+U). F11 says 'lower hand, measure 1, beat 1.' Press Enter. The same switch after finishing upper measure 2 puts a lower note in measure 2. Ctrl+M is only for choosing a different measure.

* Ctrl+M in Enter notes focuses Measure; Ctrl+Alt+B focuses Beat. Enter from either position control returns to the note selector. Use them for a deliberate jump; with Advance on, each Enter otherwise moves by the chosen written Duration. Piano remembers the next place on each staff when you switch hands. Guitar, Bass and Ukulele can choose pitch or string and fret; other pitched parts use pitch letter and octave; Voice also shows a lyric field; unpitched Percussion uses a named sound. Ctrl+Alt+A collects simultaneous pitches, strings or sounds without advancing; Enter adds the complete note or chord.
* Enter from a note selector or typed Piano note or chord, or Space on Add note to score (Enter): Add the complete note, chord or rest once. With Advance checked, a quarter in 4/4 moves to the next beat and a whole at beat 1 moves to the next measure. The alert gives the next measure and beat; F11 repeats them. Ctrl+S saves applied music and unfinished entry.

If a choice list is open, Enter chooses its highlighted value; press Enter again to add the note. Otherwise one Enter adds it. Ctrl+Alt+Z in Enter notes removes the last entered note or complete chord from any control. Ctrl+Z also does this from a selector; in a text box Ctrl+Z retains ordinary text undo. For an optional check before adding, Tab to Review before adding to score and press Space. Then Enter holds selected notes in this window; Tab to Preview change and press Space when the group is ready. On Review changes, read Exact proposed score changes or hear the proposal. Discard returns without applying it. In direct mode, a tied, tuplet or other linked group may wait until its required notes are complete, then add together without a separate preview.

* Ctrl+Shift+Enter: Apply a reviewed proposal when you chose optional review or another edit requires it. Directly entered notes need no Apply step.

## Read the music you have added

Applied score reading lists every note, chord and rest already added to Score. It does not include Waiting notes until they are applied. On Enter music, press Ctrl+D for Describe music to add or change, then Tab once to its Applied score reading list without leaving that page. Ctrl+Alt+G in main Composer goes to Score and focuses its editable Applied score reading list. In Enter notes, Ctrl+Alt+G focuses its reading list without closing the entry window. Ctrl+E returns to the note selector.

In Applied score reading, Right Arrow and Left Arrow move to the next or previous written position. Up Arrow and Down Arrow move among notes or staves that sound together. Ctrl+Page Down and Ctrl+Page Up move by measure, including empty measures; an empty measure is announced. Ctrl+P plays the applied score. Moving through the list does not change where your next note will be entered. In Enter notes, Enter on this list repeats the selected item and never adds a note. On Score, Enter edits the selected item and Delete proposes removing it, so use those keys there only when you mean to edit.

To check the music you have applied:

* Ctrl+Alt+G in Composer: Go to Score and focus its editable Applied score reading list. In Enter notes, focus its in-place reading list. Neither route requires a preview; use the arrow and measure keys above.
* Ctrl+Alt+Enter in Enter notes or Composer: Open normal Reader navigation for the applied score when you want the full Reader. Ctrl+2 focuses Notes and chords there; Ctrl+Page Down and Ctrl+Page Up move by measure. Ctrl+P plays.
* Ctrl+Alt+R in Composer after closing Enter notes: Read added notes as text.
* Ctrl+P in Composer after closing Enter notes: Play the score.
* Escape in Composer: Stop playback.

## Entering music in words or Braille

On Enter music, press Ctrl+D to focus Describe music to add or change. At the selected Entry measure and Entry beat, C4 qn means C4 quarter note. Press Ctrl+Enter to preview, then Ctrl+Shift+Enter to apply. Ctrl+K also finds the description through Composer commands.

Type a phrase such as “measure 1 beat 1 C4 quarter note then E4 quarter note”. C4 is middle C.

* Ctrl+Enter: Activate Preview described music for the typed description.

Review changes should show C on beat 1 and E on beat 2.

* Ctrl+Shift+Enter: Apply the proposal when it reads as intended.

To dictate into Describe music to add or change, Tab to Start or stop local dictation and press Space. Speak the instructions, then Tab to that control and press Space again to stop. Check the text. For help interpreting a description, use these Composer controls:

* F4: Connect or load ChatGPT models.
* Ctrl+Alt+M: Choose model.

On Enter music, press Alt+I for Interpret with ChatGPT, or Tab to that button and press Space, to send the description for interpretation.

* F6: Read the written ChatGPT reply.
* F5: Move to a pending question in Answer ChatGPT.
* Enter: Send your response from the reply field.

For experimental music Braille entry, choose Braille music on Enter music:

* Ctrl+K: Find Braille music through Composer commands.

Choose Compose with Braille. To keep the original cells, use Show entered Braille cells and Save entered music as BRF before Preview Braille passage. Applying the proposal clears the cell draft. See Appendix E, Entering and checking experimental Braille music, for keyboard and display entry.

## Entering Nashville number chords

Composer can resolve a Nashville number into an ordinary chord when you set Nashville major tonic for number chords in Score settings. The number is relative to that explicit major tonic. Preview shows the resolved chord symbol and sounding notes before you apply it.

* Ctrl+K: Open Composer commands, type Score settings, press Down Arrow, then Enter.
* Tab: Move to Nashville major tonic for number chords and choose a major tonic.
* Tab: Move to Preview change after choosing the tonic.
* Enter: Preview the Score settings change.
* Ctrl+Shift+Enter: Apply the reviewed tonic setting.
* Ctrl+Tab: Return to Enter music, repeating until that page is selected.

If no tonic is chosen, number entry asks you to set one rather than guessing a key.

In Describe music to add or change, type a phrase such as Nashville 1 chord quarter, Nashville 6m chord quarter or Nashville 5/7 chord quarter. For a piano chord, include its register, for example Nashville 1 chord octave 4 quarter.

* Ctrl+Enter: Preview the proposed numbered chord as pitches and a resolved letter chord symbol.
* Ctrl+Shift+Enter: Apply the proposal after checking the chord, part and register.

In Enter notes or Edit musical event, Chord symbol — optional: C, Am, or Nashville 1 or 6m also accepts a Nashville number. Set the tonic before entering it. In Enter notes, Enter adds the selected note and symbol directly; Ctrl+Alt+Z removes the last entered note or chord if the result is wrong. In Composer, Ctrl+Z outside a text field also undoes an applied change. Edit musical event still uses Preview change and Apply, so discard a wrong proposal and correct the tonic or number.

## Saving and reopening a project

* Ctrl+S: Save the Composer project, including unfinished entries.

The first save asks for a project name. A .speaktabscore project keeps applied music and unfinished entries. To keep a second version or another file type, press Ctrl+Shift+S for File > Save as (also Alt+F, then X). In Save as type, choose Editable SpeakTab project (.speaktabscore), MusicXML score (.musicxml), Guitar Pro score (.gp), or MIDI playback (.mid). Only the project type remains editable and keeps unfinished entry; the other types export applied music without changing your project path.

In the Reader or Composer, press Ctrl+O to open the project from wherever you saved it. Select its .speaktabscore file; it opens in Composer.

* Ctrl+E: Return to unfinished note entry.

## Changing a note or passage

On Score, press Ctrl+G to choose the measure if needed, then press Ctrl+Alt+G to focus Applied score reading. Use Left or Right Arrow to choose a written position, then Up or Down Arrow if several notes or staves share it. Press Enter or Ctrl+Alt+E to open Edit selected event. Change its fields, then Tab to Preview change and press Space to review. Ctrl+K can also find the named editor in Composer commands.

* Ctrl+Shift+Enter: Apply the reviewed change.

With Applied score reading focused, press Delete to propose removing the selected event. Review the whole event, then press Ctrl+Shift+Enter to apply. With focus outside a text field:

* Ctrl+Z: Undo an applied change.
* Ctrl+Y: Redo an applied change.

Both commands are also available through Composer commands (Ctrl+K).

* Ctrl+L: Open Lyrics at selected note to change a sung word.
* Ctrl+K: Find either editor in Composer commands.

To copy or transpose several bars, press Ctrl+K, type Measure tools, press Down Arrow, then Enter. In Operation, choose Copy measures or Transpose passage. Set First measure and Last measure. For a copy, enter the destination measure; for transposition, enter the number of semitones. Apply music operation to limits the change to one part if needed. Tab to Preview change and press Space.

* Ctrl+Shift+Enter: Apply the operation when the preview reads as intended.

Expression over passage on Score adds a marking across several notes. Tab to it and press Space to set the passage and preview the change.

* Ctrl+K: Open Composer commands for Add crescendo or Add diminuendo.

From Composer, press Ctrl+Alt+Enter to open the applied music in a separate Reader window. There, Ctrl+2 focuses Notes and chords and Ctrl+P plays the score.

* Alt+F4: Close that Reader window and return to Composer.

For detailed work with parts, lyrics, chords and playing marks, see this chapter and section:

[Appendix E](#appendix-e-composition-lessons-and-phrase-reference)

[Arranging parts and marking a score](#arranging-parts-and-marking-a-score)

## Making an editable copy of MusicXML

To make an editable copy of a MusicXML score:

Open the existing score in the Reader.

* Ctrl+Alt+E: Edit the current score in Composer; File > Edit as composition is Alt+F, then E.

SpeakTab can copy a score stored part by part, with 1 to 16 parts and 1 to 500 measures numbered alike across those parts. Unpitched percussion, grace notes or numbered endings can prevent conversion. Read What the editable copy contains, then Tab to Open editable copy and press Space to continue.

* Ctrl+S in Composer: Save the editable project.

The original remains available to open again in the Reader.

## Exporting the finished music

Apply and save changes before exporting:

* Ctrl+Shift+Enter: Apply reviewed changes you want to include.
* Ctrl+S: Save the editable project.

Press Ctrl+Shift+S for File > Save as (also Alt+F, then X). In Save as type, choose MusicXML score (.musicxml) for notation, Guitar Pro score (.gp) for a Guitar Pro copy with a MusicXML master, or MIDI playback (.mid). These exports contain applied music and leave the editable project path unchanged.

* Alt+F, then 7: Open File > Export music files for Guitar Pro and MusicXML scores or MIDI.

Read the status for destinations and differences between exported files.

Press Ctrl+O in the Reader to open the exported music from wherever you saved it, then check your work.

## Writing and editing a plain-text guitar tab

You can write a short guitar passage using ordinary keyboard characters, or change a fret in a text tab you already have. You work in the Reader and can read back each change. This section uses tab written as six lines of text. A Guitar Pro or MusicXML file opens as a score with a read-only source summary.

### How a text tab represents the strings

In a six-line guitar tab, each line stands for one string. The top line is string 1, the thinnest string. The bottom line is string 6, the thickest. In standard tuning the string names from top to bottom are high E, B, G, D, A and low E. A tab often uses a lowercase e for the high E and a capital E for the low E.

In text tab, each string line carries fret numbers; zero denotes an open string. Read from left to right to follow the notes in playing order. Numbers that begin in the same column on different lines sound together. Hyphens keep the columns aligned. SpeakTab estimates timing from spacing when the tab gives no written note lengths.

### Writing one note and reading it back

To write text tab in the Reader:

* Ctrl+N: Open an empty text editor.

For an existing plain-text tab file:

Press Ctrl+O in the Reader and open it from wherever you saved it, then go to Changing one fret below.

For a one-note example, type six lines:

* Enter: Start each next line.

On the first line, type a lowercase e, a vertical bar, zero, three hyphens and another vertical bar.

* Shift+backslash on a US keyboard: Type the vertical bar.

On each remaining line, type the string letter, a vertical bar, four hyphens and a closing vertical bar. The six lines are shown together here.

e|0---|
B|----|
G|----|
D|----|
A|----|
E|----|

* Ctrl+Enter: Read the text tab and move to the reading.

The example has one note in measure 1 on string 1, high E, at fret 0. If you copy all six lines into the empty editor:

* Ctrl+V: Paste them; SpeakTab opens the reading immediately.

### Changing one fret

To return to the beginning of the source tab text:

* Ctrl+1: Open Navigate > Music source or score summary.
* Up Arrow: Move to the previous string line.
* Down Arrow: Move to the next string line.
* Left Arrow: Move to the previous character.
* Right Arrow: Move to the next character.

On an existing tab, find the string and fret to change. Put the cursor before the number:

* Shift+Right Arrow: Select one digit; repeat for each digit in the fret number.

Type the new fret number. Keep simultaneous notes aligned across the six string lines.

In the one-note example, zero is the third character of the first line. From the start:

* Right Arrow twice: Put the cursor before zero.
* Shift+Right Arrow once: Select that digit.

Release Shift and type 2.

* Ctrl+Enter: Read the correction; SpeakTab reports string 1, high E, at fret 2.

To paste another complete six-line group into existing tab source text:

* Ctrl+End: Move to the end of the text.
* Enter: Start a new line if needed.
* Ctrl+V: Paste the new group.
* Ctrl+Enter: Read the combined passage.

### Keeping your tab for another session

To keep the tab for another session:

* Ctrl+S: Open Save file.

In Save as type, choose Text and save in any folder.

The saved text includes the editable string lines. To reopen it:

* Ctrl+O: Open file, then choose the saved Text (.txt) reading from wherever you saved it.
* Ctrl+1: Return to its source text after the reading opens.

To make a file containing just the six string lines:

* Ctrl+1: Return to the source text.
* Ctrl+A: Select all the tab text.
* Ctrl+C: Copy the selected text.

Paste it into a plain-text editor such as Notepad and save it as a .txt file.

Press Ctrl+O in the Reader to open that file from wherever you saved it.

# Getting help and changing keyboard shortcuts

A menu command is chosen from SpeakTab's menus; a keyboard shortcut runs an action directly. Appendix A lists menu choices, and Appendix B lists direct keys for SpeakTab on Windows. Some actions appear in both.

## Explain a control or find an action

* F1: Explain the control with focus.
* Ctrl+Alt+P: Open Find a command. Search by action name or shortcut to see its current assignment or use the action.

## Read the guide or try a tutorial

* Ctrl+Shift+U: Open the in-app User guide from the Reader.

Choose a chapter in Guide headings to read its text. For the native Word edition:

* Alt+W in the guide: Open the full Word manual.
* Ctrl+Shift+H: Open Guided tutorials from the Reader or Composer.

Reading and composing topics are together in one list. These written lessons give steps, expected results and help if something goes wrong; SpeakTab does not check each step. You can read one step at a time or show the whole lesson.

For checked practice, Tab to Checked practice exercises and press Space. Choose a Practice lesson with Up or Down. Alt+E opens Read whole practice lesson, with every step and expected result but no checking. Escape returns to the same lesson and step. Alt+O opens the current task; Alt+K checks it when you want feedback. Appendix C contains the written lessons and practice exercises.

For Braille music, choose Braille music reading lessons or Braille music checked exercises in Guided tutorials and press Space. Help > Braille music course (Alt+H, then 8) gives the same reading and practice routes. Reading lessons teach music signs; a practice lesson can be read with Alt+R before any checked entry. Appendix D has the complete course.

## Open keyboard commands

* Alt+H, then K: Open Help > Keyboard commands.

Keyboard topics lists task areas. Selecting a topic displays its commands in Keyboard topic text.

## Change an optional shortcut

SpeakTab keeps its basic shortcuts. To assign or change an optional shortcut:

* Alt+S, then K, then M: Open Settings > Keyboard > Customize keyboard shortcuts.

Find the action, enter your combination in New shortcut, then Tab to Assign and press Space. Read the result; Tab to Save and close and press Space to keep it.

The editor checks SpeakTab's own conflicts and protected keys; it cannot detect a Windows or screen-reader shortcut. If a key is taken, choose another or clear the other optional assignment. Cancel discards changes.

# Troubleshooting and support

Start with the title of the active window or the name of the focused control. The same key can act differently in different windows:

* F5 in the Reader: Move to a written question.
* F5 in the repair window: Send the prepared repair request.
* F5 in Composer: Focus Describe music to add or change when no ChatGPT question is pending; if a question is pending, focus Your reply to ChatGPT. To send a description for interpretation, Tab to Interpret with ChatGPT and press Space.

The remedies below begin in the window named for each problem.

## SpeakTab does not start

If SpeakTab.exe does not open, check that its supporting files and folders are still beside it in the extracted folder. If Windows reports that Microsoft .NET Framework 4.8 is missing, install it from Microsoft, then try SpeakTab.exe again.

## The arrow keys read words instead of moving through the score

If you are still in a dialog, finish the action:

* Escape: Return to the Reader without completing the dialog.
* Ctrl+2: Focus Navigate > Beats and chords: return to score.
* Right Arrow in Notes and chords: Move to the next written position instead of reading a text character.

For a whole bar:

* Ctrl+Page Down: Move to Navigate > Next measure.
* Ctrl+Right Arrow in Notes and chords: Move to the next measure.

## The first measure is silent or the guitar fingering is missing

First check the instrument:

* Ctrl+T: Open Navigate > Choose musical part.

If the part starts with written rests, type the measure where it enters in Go to measure:

* Ctrl+G: Open Go to measure.
* Ctrl+M: Open Go to measure.
* Enter: Go to the typed measure.

If you do not know the measure and the part has pitches, turn on Voice control with Ctrl+Alt+L if it is off, and check its status. Then say:

* “next played note”: Find its next supplied note by Reader voice command.

If the part is correct but strings or frets are missing, check the imported source:

* Ctrl+1: Open Navigate > Music source or score summary.
* Alt+Shift+I: Open Practice > Review import summary and uncertainties.

Standard staff notation can give a pitch without a fingerboard position. Look for a version with tablature or written string and fret positions.

## The hand or voice I want is missing from a piano reading

Open the original and choose the piano part:

* Ctrl+T: Open Navigate > Choose musical part.
* Alt+S, then R, then S: Enable Settings > Reading > Show staff and voice labels.

Under Navigate > Piano staff, choose the staff:

* Alt+N, then D, then 1: Focus staff 1.
* Alt+N, then D, then 2: Focus staff 2.
* Alt+N, then D, then C: Open Choose staff.

If both hands share an unlabelled staff, inspect the source to see what can be separated.

## Changing the reading style sounds as though it did nothing

A single unmarked note may sound the same in two reading styles. Check the setting you want:

* Alt+Shift+N: Toggle Settings > Reading > Pitch-only reading.
* Alt+Shift+Q: Toggle Settings > Reading > Concise explanations.

To hear the effect, move to a chord or marked note:

* Ctrl+2: Return to Navigate > Beats and chords.
* Ctrl+3: Open Navigate > Explanation of current beat.

For full Beat attributes at the same position:

* Ctrl+2: Return to the music list.
* Tab: Move to Beat attributes.

## The tempo is wrong or the loop never speeds up

Compare the written or practice tempo with the effective beats per minute. Practice tempo supplies a pulse when the score gives none:

* Ctrl+F11: Open Navigate > Read position and musical details > Practice tempo.

For a slower or faster performance of written tempo:

* Ctrl+Shift+Page Down: Choose Playback > Speed down 10%.
* Ctrl+Shift+Page Up: Choose Playback > Speed up 10%.
* Ctrl+Shift+F8: Report the current playback speed percentage without changing it.

For an increasing loop:

* Ctrl+Shift+L: Open Practice > Loop current measure with that measure selected.
* Ctrl+Shift+9: Open Practice > Loop a measure range.

In either Loop measures window, check Increase playback speed automatically after complete loop repetitions, set Starting speed, Target speed, Increase in percentage points and Complete loop repetitions before each increase, then choose Enable loop. Check that the loop is enabled and enough full repetitions have elapsed.

* Alt+R, then A: Read Practice > Automatic speed-increase status.

Selecting a new part or reading, or manually changing speed, can end the automatic increases.

## Two voices speak at once or a spoken command is ignored

Identify which voice is speaking. These controls act on different audio:

* F12: Silence or resume playback announcements.
* Ctrl+Alt+S: Toggle Settings > ChatGPT, Claude and Gemini > Speak written answers on/off.
* F9: Stop AI teacher and microphone, ending the live lesson.

In the written question window, Tab to Stop ChatGPT and press Space to stop microphone questions. In a tutorial, Tab to Stop audio and press Space to stop its playback.

If a local spoken command was missed:

* Alt+V, then J: Open Voice control > Voice control window to check listening.
* Ctrl+Alt+L: Switch Voice control on or off.
* Ctrl+Shift+X: Open Help > Voice control phrases to inspect accepted wording.

## A shortcut does something unexpected

To identify where the keys went:

* F1: Explain the control with focus.

To check the assignment in the Reader:

* Ctrl+Alt+P: Open Help > Find a command.

If the assignment conflicts with your screen reader, use the named menu command or assign an optional key:

* Alt+S, then K, then M: Open Settings > Keyboard > Customize keyboard shortcuts.

## A PDF reading ends too early

In the repair window:

* F6: Read the report of received pages and measures.

Compare the report with the source. To resume, choose File > PDF and score repair > Continue saved PDF repair (Alt+F, then 9, then 1). Select the saved music if asked, then activate Continue unfinished repair in the repair window. SpeakTab keeps received passages and sends only unprocessed ones. If every passage has arrived, choose Rebuild saved reading to join retained replies locally; use Repair flagged passages (Alt+G) for reported gaps.

* Alt+G: Request a targeted correction for a flagged passage after all pages arrive.

Open the returned reading and compare the passage with the original.

## No update is offered

For version 1.0.68 or later, save your work:

* Alt+H, then E: Choose Help > Check for updates for a newer stable Windows release.

For version 1.0.67 or earlier, download the complete ZIP from:

<https://speaktab.pages.dev/>

Extract it into a new folder and run SpeakTab.exe there. Keep the old folder. Saving and exporting readings explains how to use its saved Text readings in the new copy.

## Reporting a problem

To report a problem:

* Ctrl+Shift+B: Open Help > Report a bug / email the developer.

Give the window or control, the action you took, the expected result and what happened. For a music reading, include the format, part, measure and relevant import or repair message. Review the report before sending. Current downloads and guides are at:

<https://speaktab.pages.dev/>

## Credits

Recall Score, created by Chris (Chessel85), inspired SpeakTab’s pitch-only reading, direct MIDI playback and web tab import. Its project page is:

<https://github.com/Chessel85/RecallScore>

Studio Player, created by Andrea Dessolis, provides the lv-chordia chord-recognition model pipeline used for local audio chord analysis. Thank you to Andrea Dessolis for the implementation and reference.

# Appendix A. Windows menus

These are SpeakTab's menus in the Windows Reader. Each entry gives the keys for reaching an action through the menu bar. An action that needs a score or particular part becomes available when you open one. For direct keys, see:

[Appendix B](#appendix-b-windows-keyboard-shortcuts)

The Reader and Composer share the menu bar, but Composer's File menu has its own Save project and Save as commands. Alt+F opens File directly.

* Ctrl+O: Open the All files dialog in either window.
* Alt+F, then O: Open the same All files dialog through File > Open.

For a named Composer control, go to Composer controls at the end of this appendix.

## File (Alt+F)

* Alt+F, then O: Open file...
* Ctrl+O: Open file window.
* Alt+Shift+O: Open the saved Text reading for the current reading, if one exists.
* Alt+F, then S: Save file...
* Ctrl+S: Save file...

In the Reader, Save file appears in File only when a reading is open and opens a standard Save window. It saves a separate reading file; the original score is unchanged. In Composer, File > Save project (Alt+F, then S; Ctrl+S) saves the editable .speaktabscore project. File > Save as (Alt+F, then X) opens Save as type for a project, MusicXML, Guitar Pro or MIDI copy. Nonproject copies use applied music and do not replace the editable project path.

* Alt+F, then 7: Export music files... (7)

The choices depend on the active window. In the Composer the exports use the applied score.

* Alt+F, then J: New score... (J)
* Ctrl+Shift+N: New score... (J)
* Ctrl+Alt+E: Edit the current score in Composer.
* Alt+F, then E: Edit as composition...
* Alt+F, then D: Open practice demo.
* Ctrl+D: Open practice demo.
* Alt+F, then F: Find music...

Search tabs, chord charts and notation scores together.

### Find tabs or notation; import web music (8) (Alt+F, then 8)

* Alt+F, then 8, then F: Find song tabs and chord charts...
* F2: Find song tabs and chord charts...
* Alt+F, then 8, then Q: Find notation (Q)...
* Ctrl+Shift+F: Find notation (Q)...
* Alt+F, then 8, then I: Import tab from web address...

### PDF and score repair (9) (Alt+F, then 9)

* Alt+F, then 9, then R: Repair with AI...
* Alt+F, then 9, then N: Repair another file with AI...
* Alt+F, then 9, then 1: Continue saved PDF repair... (1)
* Alt+F, then 9, then Z: Prepare repair on ChatGPT website... (Z)
* Ctrl+Shift+R: Prepare repair on ChatGPT website... (Z)
* Alt+F, then 9, then 4: Correct music in a copy (4)...
* Alt+F, then 9, then K: Review repair notes (K)...

### Use tabs and chord charts from the clipboard (0) (Alt+F, then 0)

* Alt+F, then 0, then N: New tab for pasting
* Ctrl+N: New tab for pasting
* Alt+F, then 0, then P: Paste copied webpage tab
* Ctrl+Shift+V: Paste copied webpage tab
* Alt+F, then 0, then B: Read tab text
* Ctrl+Enter: Read tab text
* Alt+F, then 0, then C: Match copied chords to score
* Ctrl+Shift+A: Match copied chords to score

### Reference files and Exit on the File menu

* Alt+F, then L: Manage reference file...
* Alt+F, then I: Exit
* Alt+F4: Exit

## Navigate (Alt+N)

* Alt+N, then M: Music source or score summary
* Ctrl+1: Music source or score summary
* Alt+N, then B: Beats and chords: return to score
* Ctrl+2: Beats and chords: return to score
* Alt+N, then E: Explanation of current beat
* Ctrl+3: Explanation of current beat
* Alt+N, then T: Tuning
* Ctrl+4: Tuning
* Alt+N, then R: Reader status: latest message
* Shift+F11: Repeat the latest Reader message. F11 reports the current position.
* Alt+N, then W: Return to open Composer.
* Alt+W: Return to open Composer. The Open Composer tab offers the same route while a composition is open.

### Find musical markings (Alt+N, then F)

#### Bends (Alt+N, then F, then B)

* Alt+N, then F, then B, then N: Next
* Alt+N, then F, then B, then P: Previous

#### Slides (Alt+N, then F, then S)

* Alt+N, then F, then S, then N: Next
* Alt+N, then F, then S, then P: Previous

#### Trills (Alt+N, then F, then T)

* Alt+N, then F, then T, then N: Next
* Alt+N, then F, then T, then P: Previous

#### Vibrato (Alt+N, then F, then V)

* Alt+N, then F, then V, then N: Next
* Alt+N, then F, then V, then P: Previous

#### Dynamics (Alt+N, then F, then D)

* Alt+N, then F, then D, then N: Next
* Ctrl+Shift+D: Next
* Alt+N, then F, then D, then P: Previous
* Ctrl+Alt+D: Previous

### Position and measure commands on the Navigate menu

In the music list, these commands open Go to measure:

* Ctrl+G: Open Go to measure.
* Ctrl+M: Open Go to measure.

Focus starts in Measure number. Type the number.

* Enter: Go to the entered measure.
* Tab: Move to Go if you prefer its button.
* Space: Activate the focused Go button.

If a measure within the allowed range contains no readable position, the Reader selects the next available measure. A number beyond the last gives the allowed range.

* Alt+N, then J: Jump to bar or measure
* Ctrl+G: Jump to bar or measure
* Ctrl+M: Jump to bar or measure
* Alt+N, then P: Previous measure
* Ctrl+Page Up: Previous measure
* Alt+N, then N: Next measure
* Ctrl+Page Down: Next measure
* Alt+N, then V: Previous position
* Alt+Shift+Page Up: Previous position
* Left Arrow: Previous position in the score
* Alt+N, then X: Next position
* Alt+Shift+Page Down: Next position
* Right Arrow: Next position in the score
* Alt+N, then I: First note group
* Ctrl+Home: First note group in the score
* Alt+N, then L: Last note group
* Ctrl+End: Last note group in the score
* Alt+N, then O: Previous chord change
* Alt+Left: Previous chord change
* Alt+N, then Y: Measure chords and lyrics...
* Ctrl+Alt+Y: Measure chords and lyrics...
* Alt+N, then H: Next chord change
* Alt+Right: Next chord change
* Alt+N, then 5: Braille music panel (5)
* Alt+Shift+B: Braille music panel (5)

### Piano staff (D) (Alt+N, then D)

* Alt+N, then D, then 1: Focus staff 1
* Ctrl+F1: Focus staff 1 directly.
* Alt+N, then D, then 2: Focus staff 2
* Ctrl+F2: Focus staff 2 directly.
* Up Arrow in Notes and chords: Move to the previous item at this beat.
* Down Arrow in Notes and chords: Move to the next item at this beat.
* Alt+N, then D, then C: Choose staff...
* Alt+N, then D, then E: Next written note or rest on selected staff
* Ctrl+Alt+Page Down: Next written note or rest on the selected staff.
* Alt+N, then D, then R: Previous written note or rest on selected staff
* Ctrl+Alt+Page Up: Previous written note or rest on the selected staff.
* Alt+N, then D, then A: Read selected staff in this measure

### Move by beat across all staves (Alt+N, then S)

* Alt+N, then S, then P: Move to the previous beat across all staves.
* Ctrl+Shift+Up: Move to the previous beat across all staves.
* Alt+N, then S, then N: Move to the next beat across all staves.
* Ctrl+Shift+Down: Move to the next beat across all staves.

### Read position and musical details (Alt+N, then G)

* Alt+N, then G, then W: Where am I
* F11: Where am I
* Alt+Shift+P: Where am I
* Alt+N, then G, then A: Explain next measure
* Alt+N, then G, then I: Explain previous measure
* Alt+N, then G, then N: Explain next chord
* Alt+N, then G, then V: Explain previous chord
* Alt+N, then G, then T: Strings used in this measure
* Alt+Shift+M: Strings used in this measure
* Alt+N, then G, then D: Printed lyrics at this beat
* Alt+Shift+L: Printed lyrics at this beat
* Alt+N, then G, then C: Current measure summary
* Alt+Shift+R: Current measure summary
* Alt+N, then G, then U: Current chord or suggestions
* Alt+Shift+C: Current chord or suggestions
* Read position and musical details > Practice tempo: Hear the tempo at the selected position.
* Ctrl+F11 in the music list: Hear the same tempo report.

The report gives the written tempo, or the fallback when the score gives none, and the effective playback tempo.

* Alt+N, then G, then M: Practice tempo
* Ctrl+F11: Practice tempo

### Move through sections (Alt+N, then U)

* Alt+N, then U, then P: Previous section
* Alt+Shift+Left: Previous section
* Alt+N, then U, then N: Next section
* Alt+Shift+Right: Next section
* Alt+N, then U, then G: Go to intro
* Alt+N, then U, then O: Go to verse
* Alt+N, then U, then T: Go to chorus
* Alt+N, then U, then B: Go to bridge
* Alt+N, then U, then U: Go to outro

### Find markings, picking, score information and parts

* Alt+N, then A: Open Find a marking.
* Ctrl+Shift+G by default, or Alt+N, then A: Open Find a marking. Its optional direct key can be changed in keyboard settings; the Navigate menu shows your current key.
* Alt+N, then Z: Written picking and strumming
* Ctrl+Shift+W: Open Written picking and strumming directly.
* Alt+N, then K: Score information
* Ctrl+Shift+I: Score information
* Alt+N, then 1: Choose musical part... (1)
* Ctrl+T: Choose musical part... (1)

## Playback (Alt+P)

* Alt+P, then P: Play or pause
* Ctrl+P: Play or pause

In the Composer this plays the applied score, as does the Play score button.

* Alt+P, then S: Stop
* Ctrl+Shift+P: Stop
* Alt+P, then D: Speed down 10%
* Ctrl+Shift+Page Down: Speed down 10%
* Alt+P, then U: Speed up 10%
* Ctrl+Shift+Page Up: Speed up 10%
* Alt+P, then N: Normal speed (100%)
* Ctrl+Alt+Shift+5: Normal speed (100%)
* Alt+P, then C: Current playback speed
* Ctrl+Shift+F8: Current playback speed
* Alt+P, then V: Volume up 10%
* Ctrl+Alt+Plus (+): Volume up 10%
* Alt+P, then O: Volume down 10%
* Ctrl+Alt+Minus (-): Volume down 10%
* Alt+P, then M: Mute or unmute playback
* Ctrl+Alt+Space: Mute or unmute playback
* Alt+P, then R: Current playback volume
* Ctrl+Alt+Period (.): Current playback volume
* Alt+P, then A: Play checked parts
* Ctrl+Shift+M: Play checked parts (M)
* Alt+P, then Q: Silence or resume playback announcements (Q)
* F12: Silence or resume playback announcements (Q)

## Practice (Alt+R)

* Alt+R, then L: Loop a measure range...
* Ctrl+Shift+9: Loop a measure range...
* Alt+R, then O: Loop current measure
* Ctrl+Shift+L: Loop current measure
* Alt+R, then E: Set loop start at selected beat
* Ctrl+Shift+1: Set loop start at selected beat
* Alt+R, then T: Set loop end and enable repeat
* Ctrl+Shift+2: Set loop end and enable repeat
* Alt+R, then C: Clear loop
* Ctrl+Shift+0: Clear loop
* Alt+R, then P: Stop automatic playback speed increases
* Ctrl+Shift+8: Stop automatic playback speed increases
* Alt+R, then A: Automatic speed-increase status
* Alt+R, then B: Bookmark this position
* Ctrl+B: Bookmark this position
* Alt+R, then G: Go to most recent bookmark
* Ctrl+Shift+J: Go to most recent bookmark
* Alt+R, then H: Choose a saved bookmark...
* Alt+Shift+K: Choose a saved bookmark...
* Alt+R, then W: Write or edit a practice reminder...
* Ctrl+Shift+Y: Write or edit a practice reminder...
* Alt+R, then R: Read saved practice note
* Alt+R, then I: Review saved practice notes...
* Alt+R, then U: Save current practice position
* Alt+R, then Y: Review import summary and uncertainties
* Alt+Shift+I: Review import summary and uncertainties
* Alt+R, then D: Practice drums — no song needed...
* Alt+R, then J: Stop practice drums (J)

### Jump to numbered bookmark (Q) (Alt+R, then Q)

* Alt+R, then Q, then G: Go to bookmark 1
* Alt+Shift+1: Go to bookmark 1
* Alt+R, then Q, then O: Go to bookmark 2
* Alt+Shift+2: Go to bookmark 2
* Alt+R, then Q, then T: Go to bookmark 3
* Alt+Shift+3: Go to bookmark 3
* Alt+R, then Q, then B: Go to bookmark 4
* Alt+Shift+4: Go to bookmark 4
* Alt+R, then Q, then K: Go to bookmark 5
* Alt+Shift+5: Go to bookmark 5
* Alt+R, then Q, then M: Go to bookmark 6
* Alt+Shift+6: Go to bookmark 6
* Alt+R, then Q, then A: Go to bookmark 7
* Alt+Shift+7: Go to bookmark 7
* Alt+R, then Q, then R: Go to bookmark 8
* Alt+Shift+8: Go to bookmark 8
* Alt+R, then Q, then 9: Go to bookmark 9
* Alt+Shift+9: Go to bookmark 9
* Alt+R, then Q, then 1: Go to bookmark 10
* Alt+Shift+0: Go to bookmark 10

### Jump to numbered practice note (Z) (Alt+R, then Z)

* Alt+R, then Z, then G: Go to practice note 1
* Ctrl+Alt+1: Go to practice note 1
* Alt+R, then Z, then O: Go to practice note 2
* Ctrl+Alt+2: Go to practice note 2
* Alt+R, then Z, then T: Go to practice note 3
* Ctrl+Alt+3: Go to practice note 3
* Alt+R, then Z, then P: Go to practice note 4
* Ctrl+Alt+4: Go to practice note 4
* Alt+R, then Z, then R: Go to practice note 5
* Ctrl+Alt+5: Go to practice note 5
* Alt+R, then Z, then A: Go to practice note 6
* Ctrl+Alt+6: Go to practice note 6
* Alt+R, then Z, then C: Go to practice note 7
* Ctrl+Alt+7: Go to practice note 7
* Alt+R, then Z, then I: Go to practice note 8
* Ctrl+Alt+8: Go to practice note 8
* Alt+R, then Z, then E: Go to practice note 9
* Ctrl+Alt+9: Go to practice note 9
* Alt+R, then Z, then N: Go to practice note 10
* Ctrl+Alt+0: Go to practice note 10

### Importing practice notes on the Practice menu

* Alt+R, then 0: Import practice notes from Markdown... (0)

## ChatGPT, Claude and Gemini (Alt+C)

* Alt+C, then O: Open or hide written AI questions
* Ctrl+Shift+C: Open or hide written AI questions
* Alt+C, then J: Choose answer service
* Ctrl+Alt+J: Choose answer service
* Alt+C, then F: Focus written question
* F5: Focus written question

In the Composer this goes to the reply field if a question is waiting. Otherwise it focuses Describe music to add or change.

* Alt+C, then E: Read full written answer
* F6: Read full written answer

In the Composer this focuses ChatGPT composition replies and questions.

* Alt+C, then N: Answer service status
* Ctrl+Alt+C: Answer service status
* Alt+C, then L: Temporarily silence written answer speech
* Alt+C, then U: Resume written answer speech
* Alt+C, then Y: Replay written answer
* F7: Replay written answer

## AI teacher (Alt+A)

* Alt+A, then S: Start continuous AI teacher
* F8: Start continuous AI teacher
* Alt+A, then T: Stop AI teacher and microphone
* F9: Stop AI teacher and microphone
* Alt+A, then B: Read AI teacher status (B)
* Ctrl+Alt+I: Read AI teacher status (B)
* Alt+A, then F: Test AI teacher voice (F)
* Ctrl+Alt+T: Test AI teacher voice (F)

## Voice control (Alt+V)

* Alt+V, then G: Voice control on/off (G)
* Ctrl+Alt+L: Voice control on/off (G)
* Alt+V, then J: Voice control window (J)

The Voice control window reports whether local listening is on. Closing it does not stop listening; switch Voice control off when done.

## Settings (Alt+S)

### Reading (Alt+S, then R)

* Alt+S, then R, then P: Pitch-only reading...
* Alt+Shift+N: Pitch-only reading...
* Alt+S, then R, then S: Show staff and voice labels...
* Alt+S, then R, then I: Pitch labels...
* Alt+S, then R, then M: Note names... Choose Do, Re, Mi or C, D, E, save, and restart SpeakTab.
* Alt+S, then R, then N: Nashville numbers...
* Alt+S, then R, then C: Concise explanations...
* Alt+Shift+Q: Concise explanations...
* Alt+S, then R, then O: Compact string-fret pairs...
* Alt+Shift+F: Compact string-fret pairs...
* Alt+S, then R, then K: Skip empty measures during navigation...
* Alt+S, then R, then B: Skip Beat attributes now...
* F3: Skip Beat attributes now...

### Playback and practice (Alt+S, then P)

* Alt+S, then P, then S: Speed, tempo and instrument sound...
* Alt+S, then P, then D: Default speed, tempo and guitar options...
* Alt+S, then P, then A: Apply playback defaults to this reading
* Alt+S, then P, then F: Follow playback...
* Alt+S, then P, then P: Play notes as you move...
* Alt+S, then P, then O: Four-beat count-in before playback...
* Alt+S, then P, then I: MIDI foot pedal control...
* Ctrl+Alt+F7: MIDI foot pedal control...

#### Reader SoundFont (Alt+S, then P, then R)

* Alt+S, then P, then R, then U: Use automatic SoundFont...
* Alt+S, then P, then R, then C: Choose SoundFont file...
* Alt+S, then P, then R, then S: Use built-in sounds...

#### Built-in acoustic guitar sound (Alt+S, then P, then B)

* Alt+S, then P, then B, then S: SoundFont acoustic guitar...
* Alt+S, then P, then B, then O: Original acoustic guitar...

#### Playback parts on the Playback and practice submenu

* Alt+S, then P, then L: Playback parts...

### ChatGPT, Claude and Gemini (Alt+S, then C)

* Alt+S, then C, then P: Speak written answers on/off...
* Ctrl+Alt+S: Speak written answers on/off...
* Alt+S, then C, then O: Restart written question dictation after replies...
* Ctrl+Alt+H: Restart written question dictation after replies...
* Alt+S, then C, then H: Choose written answer model...
* Ctrl+Alt+M: Choose written answer model...
* Alt+S, then C, then N: Connect ChatGPT for questions and repair...
* F4: Connect ChatGPT for questions and repair...
* Alt+S, then C, then R: Refresh selected answer models...

### AI teacher (Alt+S, then A)

* Alt+S, then A, then A: AI teacher voice and key setup...
* Ctrl+Alt+O: AI teacher voice and key setup...
* Alt+S, then A, then T: Teacher profile and spoken onboarding...

To continue a teacher lesson, turn on Automatically remember lesson conversation for each piece locally. Save the reading as Text and reopen the same arrangement next time.

* Alt+S, then A, then D: Add reference file...
* Ctrl+Alt+F: Add reference file...

### Voice control (Alt+S, then V)

* Alt+S, then V, then L: Local voice command settings...

If nearby conversation triggers commands, turn on Require SpeakTab wake word before reader commands. Then say “SpeakTab” before each command.

### Keyboard (Alt+S, then K)

* Alt+S, then K, then M: Customize keyboard shortcuts...

### Saved readings (Alt+S, then S)

* Alt+S, then S, then P: Saved reading path
* Ctrl+5: Saved reading path
* Alt+S, then S, then F: Choose saved readings folder...

### Other Settings commands

* Alt+S, then L: Interface language... Choose English or Italiano, save, and restart SpeakTab.
* Alt+S, then B: Set up Braille for JAWS...
* Alt+S, then W: Show welcome guide at startup...

## Help (Alt+H)

* Alt+H, then G: Guided tutorials...
* Ctrl+Shift+H: Guided tutorials...
* Alt+H, then 8: Braille music course (8)...
* Alt+H, then U: User guide
* Ctrl+Shift+U: User guide

* Alt+H, then K: Keyboard commands

### Finding commands, updates and support on the Help menu

* Alt+H, then F: Find a command...
* Ctrl+Alt+P: Find a command...
* Alt+H, then E: Check for updates
* Alt+H, then B: Report a bug / email the developer
* Ctrl+Shift+B: Report a bug / email the developer
* Alt+H, then X: Voice control phrases (X)
* Ctrl+Shift+X: Voice control phrases (X)

## Composer controls

* Ctrl+Tab: Move to the next Composer page.
* Ctrl+Shift+Tab: Move to the previous Composer page.

With the page you want selected, use these controls:

* Tab: Move to the next named control.
* Shift+Tab: Move to the previous named control.
* Space: Activate a button.
* Arrow keys: Move in a list or numeric field. Type directly in a text box.
* Alt+Down Arrow: Open a focused drop-down list.

The toolbar is available from each page.

### Composer toolbar, File menu and status

* Ctrl+Shift+N: Start a New score composition from the toolbar or File menu.
* Ctrl+O: Open the same All files dialog used by File > Open.
* Ctrl+S: Save the editable project with your music and unfinished entries through File > Save project (Alt+F, then S).
* Ctrl+Shift+S: Open File > Save as (also Alt+F, then X). Choose the file type in Save as type: SpeakTab project, MusicXML, Guitar Pro or MIDI.
* Ctrl+Alt+Enter: Open the applied score in Reader. Ctrl+K can also find the named Read score in SpeakTab command in Composer commands.
* Ctrl+2: Return to the Reader while keeping Composer open.
* F10: Focus the SpeakTab menu.

The toolbar keeps the frequent actions. Save as and exports are in File; Guitar Pro export also creates a MusicXML master. Nonproject types contain applied music and keep the editable project path.

When focus is outside a text field:

* Ctrl+Z: Undo an applied change.
* Ctrl+Y: Redo an applied change.
* Ctrl+L: Open Lyrics at selected note.

To open How to compose, press Ctrl+K, type how to compose, choose the matching command and press Enter. Ctrl+Shift+H opens Guided tutorials.

* Ctrl+K: Open Composer commands, a searchable command list.
* Tab: Move to Composer status to read the latest result.

### Score

Time and key signature (Ctrl+Shift+T) is a visible button on Score. Ctrl+Shift+T opens it directly from any Composer page. The first Tab on Score reaches Applied score reading; Ctrl+Alt+G focuses it directly. Its arrow and measure keys read applied music, while Enter edits the selected event and Delete proposes removing it. Score tools starts closed so the applied music and editing controls stay near the front. From Applied score reading, Shift+Tab reaches Score tools; press Space to open it, then Tab reaches Score settings first. For a named tool, press Ctrl+K, type its name in Search commands, press Down Arrow, then Enter; this opens it directly. F11 reports the current Composer page and these routes.

Score settings changes the score’s overall settings. Add part, Part settings and Remove part manage instruments. Measure tools changes the bars in a passage. Expression over passage lets you propose a marking across notes. For notation particular to an instrument, choose Add guitar harmonic, Guitar or ukulele pattern, or String or harp markings.

On Score, use Add notes or rest or the Enter music > Choose notes and rhythm control:

* Tab: Move to Add notes or rest.
* Space: Open the focused note-entry control.
* Ctrl+E: Open Enter notes from either Composer page. Piano starts at Pitch letter; Tab once reaches Pitch octave and Ctrl+Alt+U reaches Duration. Enter adds the selected note. Ctrl+E inside Enter notes focuses the optional Piano note or chord box for typing. Other parts show their relevant pitch, string or sound controls.
* F11 in Enter notes: Announce the current measure, beat, staff, selected note, written value, what Enter will do and whether Advance is on. Focus stays on the selected note control; press Enter once there to add the note.

To change an existing event, select it in Applied score reading:

Edit selected event opens Edit musical event. Delete selected event and Lyrics at selected note also act on that event.

* Ctrl+L: Open Lyrics at selected note directly.

Copy lyrics to aligned voices uses the same words at matching positions in another vocal part.

Playback part chooses what to hear. First playback measure and Last playback measure set its range.

* Ctrl+P: Begin Play score playback.
* Escape: Stop playback.
* Stop: End playback through the named control.

Read score in SpeakTab opens the applied music in a normal Reader window. The same control is on the Composer toolbar and is searchable through Composer commands (Ctrl+K).

### Enter music

Entry part is visible on Enter music. Starting position and options is closed by default. From Describe music, press Shift+Tab to reach Starting position and options, Space to open it, then Tab to Entry measure. Continue with Tab for Entry beat, Entry staff, Rhythm line — normally 1, and Default note duration. Press Ctrl+D to return to Describe music. A position in the phrase overrides these starting fields.

Type a phrase into Describe music to add or change. Rhythm line selects an independent rhythm when notes overlap on one staff. Default note duration supplies a length when you leave it out.

* Ctrl+E: Open Choose notes and rhythm for note entry.

Add guitar harmonic opens a form for the selected fretted part. Braille music opens experimental music Braille entry. Start or stop local dictation lets you dictate into the description.

* Ctrl+Enter: Preview the typed description locally; its proposal opens for review. This does not apply to direct note selection with Ctrl+E.

Interpret with ChatGPT is optional. From Enter music, Tab to Interpret with ChatGPT and press Space to send a description for interpretation. This reveals the ChatGPT conversation page; it is hidden during ordinary note entry. The model controls are on that page.

* F4, only when using Composer ChatGPT: Connect or load models.
* Ctrl+Alt+M, only when using Composer ChatGPT: Focus Choose model for score interpretation.
* F6, only after a Composer ChatGPT request: Read its latest question or reply. With none, SpeakTab reports that no reply exists.
* F5 when a Composer ChatGPT question is pending: Move to Answer ChatGPT. With none pending, F5 returns to the description.

### Review changes

Read Exact proposed score changes. Hear proposed score plays the preview.

* Ctrl+Shift+Enter: Apply reviewed changes to the composition.

Discard proposal returns you to the applied music.

### ChatGPT conversation

* F6: Read ChatGPT composition replies and questions, including the latest reply.
* F5 when a question is pending: Move to Your reply to ChatGPT.
* Enter in the reply box: Send your reply to ChatGPT.

Send reply to ChatGPT performs the same action. Start a new composition request begins a separate request.

### Written music text

* Ctrl+Alt+R: Open Notes already added in normal text view.

Read the applied notes with your usual screen-reader or Braille display commands.

# Appendix B. Windows keyboard shortcuts

These assigned Windows commands are grouped by task. Where a key has more than one action, its line names the window or control that must have focus. Find a command (Ctrl+Alt+P) shows changed optional assignments. [Appendix A](#appendix-a-windows-menus) lists current menu routes.

## Open and import music

* Ctrl+O: Open a file, audio recording or saved reading
* Ctrl+Shift+O: Open file (older alias for Ctrl+O)
* Ctrl+Shift+F: Find notation
* F2: Find song tabs and chord charts
* Ctrl+D: Open practice demo
* Ctrl+N: New text tab
* Ctrl+Shift+V: Paste copied webpage tab
* Ctrl+Shift+A: Match copied chords to score
* Ctrl+R: Ask about or correct reading text
* Ctrl+Enter in text tab: Read entered tab text
* Ctrl+V in Reader: Import copied web address or tab text
* Alt+A in Paste page text: Paste clipboard text
* Alt+Shift+I: Review import summary
* Escape during web import: Cancel pending import

## Save and export

* Ctrl+S in Reader: Save file
* Alt+F, then 7: Export music files
* Alt+Shift+O: Reopen linked saved Text reading

## Read and navigate a score

### Read current score

* Ctrl+T: Choose musical part
* Ctrl+1: Read music source or score summary
* Ctrl+2: Focus Notes and chords
* Ctrl+3: Explain current beat
* Ctrl+4: Focus tuning
* F11 in Reader: Report current position
* Shift+F11: Repeat latest Reader message
* Alt+W: Return to open Composer
* Ctrl+C with score focused: Copy current explanation
* Ctrl+Shift+E in Reader: Copy current explanation
* Ctrl+Shift+I: Open score information
* Escape in Beat attributes: Return to Notes and chords

### Move by beat and measure

* Left Arrow in score: Previous written position
* Right Arrow in score: Next written position
* Up Arrow in score: Previous simultaneous note or item
* Down Arrow in score: Next simultaneous note or item
* Ctrl+Shift+Up: Previous beat
* Ctrl+Shift+Down: Next beat
* Ctrl+Page Up: Previous measure
* Ctrl+Page Down: Next measure
* Ctrl+Left in Notes and chords: Previous measure
* Ctrl+Right in Notes and chords: Next measure
* Alt+Shift+Page Up: Previous score position
* Alt+Shift+Page Down: Next score position
* Ctrl+Home: First note group
* Ctrl+End: Last note group
* Ctrl+G: Go to measure
* Ctrl+M: Go to measure
* Ctrl+F1: Focus staff 1
* Ctrl+F2: Focus staff 2
* Ctrl+Alt+Page Up: Previous written note or rest on selected staff
* Ctrl+Alt+Page Down: Next written note or rest on selected staff

### Inspect notes and markings

* Alt+Left: Previous chord change
* Alt+Right: Next chord change
* Ctrl+Alt+Y: Read measure chords and lyrics
* Alt+Shift+P: Report current position
* Alt+Shift+M: Read strings used in this measure
* Alt+Shift+S: Read strings played at this beat
* Alt+Shift+Up: Previous string at this beat
* Alt+Shift+Down: Next string at this beat
* Alt+Shift+Home: First string at this beat
* Alt+Shift+End: Last string at this beat
* Alt+Shift+L: Read lyrics at this beat
* Alt+Shift+R: Read current measure summary
* Alt+Shift+C: Read current chord or suggestions
* Ctrl+F11: Report practice tempo
* Ctrl+Shift+W: Read written picking and strumming
* Alt+Shift+E: Explain this beat
* Ctrl+Shift+G by default: Find a musical marking
* Ctrl+Shift+D: Next dynamic
* Ctrl+Alt+D: Previous dynamic
* Tab from Notes and chords: Open Beat attributes

### Beat attributes in pitch-only mode

* Ctrl+1 in Beat attributes: Read attribute line 1
* Ctrl+2 in Beat attributes: Read attribute line 2
* Ctrl+3 in Beat attributes: Read attribute line 3
* Ctrl+4 in Beat attributes: Read attribute line 4
* Ctrl+5 in Beat attributes: Read attribute line 5
* Ctrl+6 in Beat attributes: Read attribute line 6
* Ctrl+7 in Beat attributes: Read attribute line 7
* Ctrl+8 in Beat attributes: Read attribute line 8
* Ctrl+9 in Beat attributes: Read attribute line 9

### Move between sections

* Alt+Shift+Left: Previous section
* Alt+Shift+Right: Next section

### Reading options

* Alt+Shift+N: Toggle pitch-only reading
* F3: Skip Beat attributes now
* Alt+Shift+Q: Toggle concise explanations
* Alt+Shift+F: Toggle compact string-fret pairs

## Playback and sound

* Ctrl+P in Reader: Play or pause
* Ctrl+Shift+P: Stop playback
* Ctrl+Shift+M: Play checked parts
* Ctrl+Shift+Page Down: Decrease playback speed 10%
* Ctrl+Shift+Page Up: Increase playback speed 10%
* Ctrl+Alt+Shift+5: Restore normal speed (100%)
* Ctrl+Shift+F8: Report current playback speed
* Ctrl+Alt+Plus (+): Increase playback volume 10% (US keyboard: Ctrl+Alt with the =/+ key, without Shift)
* Ctrl+Alt+Minus (-): Decrease playback volume 10%
* Ctrl+Alt+Space: Mute or unmute playback
* Ctrl+Alt+Period (.): Report current playback volume
* F12: Toggle playback announcements, including chord names
* Escape during Reader playback: Stop playback

### MIDI foot pedal

* Ctrl+Alt+F7: Open MIDI foot pedal control
* Alt+L in MIDI foot pedal control: Learn selected action
* Alt+C in MIDI foot pedal control: Clear selected assignment
* Alt+E in MIDI foot pedal control: Toggle pedal control
* Alt+S in MIDI foot pedal control: Save assignments

## Practice and bookmarks

### Loop playback

* Ctrl+Shift+9: Open loop and speed settings for a measure range
* Ctrl+Shift+L: Open loop and speed settings for current measure
* Ctrl+Shift+1: Set loop start at selected beat
* Ctrl+Shift+2: Set loop end and enable repeat
* Ctrl+Shift+0: Clear loop
* Ctrl+Shift+8: Stop automatic speed increases

### Bookmarks

* Ctrl+B: Bookmark current position
* Ctrl+Shift+J: Go to most recent bookmark
* Alt+Shift+K: Choose a saved bookmark
* Alt+Shift+1: Go to bookmark 1
* Alt+Shift+2: Go to bookmark 2
* Alt+Shift+3: Go to bookmark 3
* Alt+Shift+4: Go to bookmark 4
* Alt+Shift+5: Go to bookmark 5
* Alt+Shift+6: Go to bookmark 6
* Alt+Shift+7: Go to bookmark 7
* Alt+Shift+8: Go to bookmark 8
* Alt+Shift+9: Go to bookmark 9
* Alt+Shift+0: Go to bookmark 10

### Practice notes

* Ctrl+Shift+Y: Write or edit practice reminder
* Ctrl+Alt+1: Go to practice note 1
* Ctrl+Alt+2: Go to practice note 2
* Ctrl+Alt+3: Go to practice note 3
* Ctrl+Alt+4: Go to practice note 4
* Ctrl+Alt+5: Go to practice note 5
* Ctrl+Alt+6: Go to practice note 6
* Ctrl+Alt+7: Go to practice note 7
* Ctrl+Alt+8: Go to practice note 8
* Ctrl+Alt+9: Go to practice note 9
* Ctrl+Alt+0: Go to practice note 10

### Checked practice exercises

* Alt+O in Checked practice exercises: Open selected step task
* Alt+K in Checked practice exercises: Check step and continue
* Alt+E in Checked practice exercises: Read entire practice lesson

## Composer

### Create and save

* Ctrl+Shift+N: New score
* Ctrl+S in Composer: Save editable project
* Ctrl+Shift+S in Composer: Save as
* Ctrl+Shift+T: Set time and key signature

### Enter notes and descriptions

* Ctrl+E in Composer: Open Enter notes
* Ctrl+E in Enter notes: Focus note or chord entry
* Ctrl+Alt+U in Enter notes: Focus written Duration
* Enter in Enter notes: Add selected note or chord
* Ctrl+Alt+A in Enter notes: Add selected pitch to chord
* Ctrl+M in Enter notes: Focus Measure
* Ctrl+Alt+B in Enter notes: Focus Beat
* Ctrl+Alt+D in Enter notes: Focus Dynamic
* Ctrl+Alt+W in Enter notes: Focus Written direction or note
* Ctrl+Alt+Z in Enter notes: Remove last entered note or chord
* Ctrl+Z at note selector: Remove last entered note or chord
* F11 in Enter notes: Report selected note and next position
* Ctrl+D in Composer: Focus Describe music to add or change
* Ctrl+Enter in Composer: Preview described music
* Ctrl+Shift+Enter in Composer: Apply reviewed change
* Alt+I in Composer: Interpret description with ChatGPT

### Review and edit applied music

* Ctrl+Alt+G in Composer: Focus Applied score reading on Score
* Ctrl+Alt+G in Enter notes: Focus applied notes without closing entry
* Left Arrow in Applied score reading: Previous written position
* Right Arrow in Applied score reading: Next written position
* Up Arrow in Applied score reading: Previous simultaneous note or staff
* Down Arrow in Applied score reading: Next simultaneous note or staff
* Ctrl+Page Up in Applied score reading: Previous measure
* Ctrl+Page Down in Applied score reading: Next measure
* Ctrl+Alt+Enter: Open applied music in Reader
* Ctrl+Alt+R: Read applied music as text
* Ctrl+P in Composer: Play applied score
* Ctrl+2 in Composer: Return to Reader
* Enter on Score: Edit selected event
* Ctrl+Alt+E on Score: Edit selected event
* Delete on Score: Delete selected event
* Ctrl+L on Score: Edit lyrics at selected note
* Ctrl+G on Score: Go to measure
* Ctrl+M on Score: Go to measure
* Ctrl+Z in Composer outside text: Undo score change
* Ctrl+Y in Composer outside text: Redo score change
* Ctrl+Alt+E in Reader: Edit as composition

### Composer pages and tools

* Ctrl+Tab: Next Composer page
* Ctrl+Shift+Tab: Previous Composer page
* F11 in Composer: Report current page
* Ctrl+K: Open Composer commands
* F10 in Composer: Return to main menu

## PDF and score repair

* Ctrl+Shift+R: Prepare repair on ChatGPT website
* Alt+T in repair: Choose repaired score format
* F5 in repair: Send file for repair
* F6 in repair: Read repair status and details
* F7 in repair: Focus repair conversation
* F8 in repair: Focus message to ChatGPT repair
* Alt+G in repair: Repair flagged passages
* Alt+U in repair: Use latest revised reading
* Alt+O in repair: Open saved reading
* Alt+Z in repair: Save recovered score in selected format
* Ctrl+Enter in repair: Send discussion message
* Ctrl+Shift+Enter in repair: Repair score using conversation
* Ctrl+2 in repair: Return to main score

## AI questions and teacher

### Written questions in Reader

* Ctrl+Shift+C: Show or hide written AI questions
* Ctrl+Alt+J: Choose answer service
* F4 in Reader: Connect ChatGPT
* Ctrl+Alt+M: Choose written answer model
* Ctrl+Alt+C: Report answer service status
* F5 in Reader: Focus written question
* F6 in Reader: Read full written answer
* F7 in Reader: Replay written answer
* Enter in written question: Send question
* Escape in written questions: Close questions and return to score
* Ctrl+Alt+S: Toggle spoken written answers
* Ctrl+Alt+H: Restart question dictation after replies

### ChatGPT conversation in Composer

* F4 in Composer: Connect ChatGPT or load models
* F5 in Composer: Focus ChatGPT reply
* F6 in Composer conversation: Read latest question or reply
* Ctrl+Alt+M in Composer: Focus ChatGPT model list
* Enter in ChatGPT reply: Send reply
* Shift+Enter in ChatGPT reply: Insert line

### AI teacher

* F8 in Reader: Start continuous AI teacher
* F9 in Reader: Stop AI teacher and microphone
* Ctrl+Alt+I: Read AI teacher status
* Ctrl+Alt+T: Test AI teacher voice
* Ctrl+Shift+K: Open AI teacher key and voice setup
* Ctrl+Alt+O: Open AI teacher setup
* Ctrl+Alt+V: Open AI teacher setup at Voice
* Ctrl+Alt+K: Open AI teacher setup at Save; save when inside
* Ctrl+Alt+F: Add lesson reference file
* Ctrl+Alt+Up: Increase teacher speech speed
* Ctrl+Alt+Down: Decrease teacher speech speed

## Voice control

* Ctrl+Alt+L: Toggle voice control
* Ctrl+Shift+X: Open voice control phrases

## Braille music

* Alt+Shift+B: Open or focus Braille music panel
* Ctrl+Up Arrow in Braille panel: Previous written position
* Ctrl+Down Arrow in Braille panel: Next written position
* Ctrl+Left Arrow in Braille panel: Previous measure
* Ctrl+Right Arrow in Braille panel: Next measure
* Ctrl+Page Up in Braille panel: Previous measure
* Ctrl+Page Down in Braille panel: Next measure
* Escape in Braille panel: Close panel and return to score
* Ctrl+L in Braille course: Focus lesson list
* Ctrl+Page Up in Braille course: Previous lesson
* Ctrl+Page Down in Braille course: Next lesson
* Alt+R in Braille exercises: Read selected practice lesson
* Alt+S in Braille exercises: Start checked practice

## Settings and Help

* Ctrl+5: Focus saved reading path
* F1: Explain focused control
* Alt+H, then K: Open Keyboard commands
* Alt+S, then K, then M: View or change optional shortcuts
* Ctrl+Alt+P: Find a command
* Ctrl+Shift+H: Open Guided tutorials
* Ctrl+Shift+U: Open user guide
* Ctrl+Shift+B: Report a bug or email developer
* Alt+F4: Exit SpeakTab

## Older File and My readings aliases

These File routes still work for existing users, although they are not in the current File menu.

* Alt+F, then A: Open file in the usual folder.
* Alt+F, then 9, then A: Open file in the usual folder.
* Alt+F, then M: Open the file picker starting in Repaired Music.
* Alt+F, then 9, then M: Open the file picker starting in Repaired Music.
* Alt+F, then G: Open the My readings library.

In My readings:

* Alt+E: Resume the selected reading.
* Enter: Resume the selected reading.
* Alt+O: Open the selected reading at its beginning.
* Alt+1: Open the linked original.
* Alt+L: Open the library folder.
* Alt+S: Show the selected Text reading in File Explorer.
* Alt+Y: Copy the path to the selected Text reading.
* Alt+W: Show the linked original score in File Explorer.
* Alt+T: Copy the original score's recorded path.

* Alt+K in the Reader: Older direct alias for Help > Keyboard commands. The current menu route is Alt+H, then K.

## PDF reading choices

* Alt+T: Read available PDF text (limited).
* Alt+A: Open in-app AI repair.
* Alt+W: Prepare ChatGPT website or Work prompts.
* Alt+C: Open the ChatGPT menu.
* Alt+L: Close PDF reading choices.

## Spoken commands in the Reader

The local listener accepts the following phrases. Say one complete phrase at a time. When a line gives alternatives in quotation marks, any one of them performs the same action.

* Ctrl+Shift+X in the Reader: Open the current phrase list.
* Ctrl+Alt+L: Start or stop listening.

If the wake word is enabled, begin each command with “SpeakTab”.

* Tab in Voice control: Move to Voice control status, exact phrases, and current reading to read a command’s reply with speech or Braille.

While the live teacher has the microphone, end the teacher session before using ordinary Reader commands.

### Files

* “open file”: Open the All files dialog in the Reader.
* Ctrl+O: Open the same dialog by keyboard.
* Escape: Return to the Reader without opening a file.
* “save reading”: Save the current reading as Text and report the result.
* Ctrl+S: Open Save file, with Text as the first format.

### Reading and navigation

For a numbered measure, substitute an existing measure from one through nine hundred ninety-nine:

* “go to measure twelve”: Jump directly to the named measure.
* “go to bar twelve”: Jump directly to the named measure.
* “measure twelve”: Jump directly to the named measure.
* “bar twelve”: Jump directly to the named measure.

For numbered piano staves, use a supplied staff number from one through sixteen:

* “go to staff two”: Select the named staff.
* “staff two”: Select the named staff.
* “next note on staff two”: Move to the next note on that staff.
* “previous note on staff two”: Move to the previous note on that staff.
* “read staff two”: Read the music on that staff.

A section jump requires its label in the score. The reply reports a missing measure. Numbered staff commands use the actions described below on the staff you name.

* “next staff”: Selects the requested supplied piano staff. If it has no entry here, the Reader looks ahead, then back. Check the staff and position in the reply.
* “previous staff”: Selects the requested supplied piano staff. If it has no entry here, the Reader looks ahead, then back. Check the staff and position in the reply.
* “first staff”: Selects the requested supplied piano staff. If it has no entry here, the Reader looks ahead, then back. Check the staff and position in the reply.
* “last staff”: Selects the requested supplied piano staff. If it has no entry here, the Reader looks ahead, then back. Check the staff and position in the reply.
* “which staff”: Reports the selected piano staff.
* “next note on staff”: Moves to a new note attack on the selected staff, skipping rests and tied continuations. Read the staff and note in the reply.
* “next staff note”: Moves to a new note attack on the selected staff, skipping rests and tied continuations. Read the staff and note in the reply.
* “previous note on staff”: Moves to a new note attack on the selected staff, skipping rests and tied continuations. Read the staff and note in the reply.
* “previous staff note”: Moves to a new note attack on the selected staff, skipping rests and tied continuations. Read the staff and note in the reply.
* “read staff”: Reads this staff’s supplied music in the current measure.
* “read this staff”: Reads this staff’s supplied music in the current measure.
* “next played note”: Moves to the next supplied pitched attack in this part, skipping rests and tied continuations. At the end, the reply says that there is no later note.
* “where am I”: Gives the current location and the part when supplied.
* “where are we”: Gives the current location and the part when supplied.
* “tell me where I am”: Gives the current location and the part when supplied.
* “read details”: Describes the music at the current reading position.
* “explain this”: Describes the music at the current reading position.
* “describe this beat”: Describes the music at the current reading position.
* “tell me about this beat”: Describes the music at the current reading position.
* “explain current beat”: Describes the music at the current reading position.
* “explain next beat”: Moves to the next beat and describes the new position. At a boundary the reply explains why the selection stayed put.
* “describe next beat”: Moves to the next beat and describes the new position. At a boundary the reply explains why the selection stayed put.
* “explain previous beat”: Moves to the previous beat and describes the new position. At a boundary the reply explains why the selection stayed put.
* “describe previous beat”: Moves to the previous beat and describes the new position. At a boundary the reply explains why the selection stayed put.
* “explain next measure”: Moves to the next measure and describes the new position. At a boundary the reply explains why the selection stayed put.
* “describe next measure”: Moves to the next measure and describes the new position. At a boundary the reply explains why the selection stayed put.
* “explain previous measure”: Moves to the previous measure and describes the new position. At a boundary the reply explains why the selection stayed put.
* “describe previous measure”: Moves to the previous measure and describes the new position. At a boundary the reply explains why the selection stayed put.
* “explain next chord”: Moves to the next chord change and describes the new position. At a boundary the reply explains why the selection stayed put.
* “explain previous chord”: Moves to the previous chord change and describes the new position. At a boundary the reply explains why the selection stayed put.
* “read strings”: Reads the supplied strings and frets at this position.
* “which strings are played this beat”: Reads the supplied strings and frets at this position.
* “which strings are played now”: Reads the supplied strings and frets at this position.
* “what strings are played this beat”: Reads the supplied strings and frets at this position.
* “read measure strings”: Lists the supplied strings and their frets throughout the current measure.
* “what strings are played in this measure”: Lists the supplied strings and their frets throughout the current measure.
* “read source”: Reads the source text or the imported score summary.
* “read lyrics”: Reads printed lyrics or text beneath the notes at this position, when supplied.
* “read the lyrics”: Reads printed lyrics or text beneath the notes at this position, when supplied.
* “what are the lyrics”: Reads printed lyrics or text beneath the notes at this position, when supplied.
* “read tempo”: Reports the tempo here, taking the practice setting into account.
* “read tuning”: Reports the tuning information available for this reading.
* “next beat”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “move to next beat”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “go to next beat”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “previous beat”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “move to previous beat”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “go to previous beat”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “next measure”: Moves by measure. The reply gives the new position.
* “move to next measure”: Moves by measure. The reply gives the new position.
* “go to next measure”: Moves by measure. The reply gives the new position.
* “previous measure”: Moves by measure. The reply gives the new position.
* “move to previous measure”: Moves by measure. The reply gives the new position.
* “go to previous measure”: Moves by measure. The reply gives the new position.
* “next bar”: Moves by measure. The reply gives the new position.
* “previous bar”: Moves by measure. The reply gives the new position.
* “next note”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “previous note”: Moves one reading position. That position can contain a rest. Use the Next played note command to find a pitched attack.
* “next string”: Reads one guitar string at the same position, including its fret and pitch when supplied. First selects string 1 and last selects string 6.
* “previous string”: Reads one guitar string at the same position, including its fret and pitch when supplied. First selects string 1 and last selects string 6.
* “first string”: Reads one guitar string at the same position, including its fret and pitch when supplied. First selects string 1 and last selects string 6.
* “last string”: Reads one guitar string at the same position, including its fret and pitch when supplied. First selects string 1 and last selects string 6.
* “next chord”: Moves to a written or inferred chord change, when available.
* “go to next chord”: Moves to a written or inferred chord change, when available.
* “previous chord”: Moves to a written or inferred chord change, when available.
* “go to previous chord”: Moves to a written or inferred chord change, when available.
* “next section”: Moves to the start of the next or previous named section.
* “go to next section”: Moves to the start of the next or previous named section.
* “previous section”: Moves to the start of the next or previous named section.
* “go to previous section”: Moves to the start of the next or previous named section.
* “start over”: Returns to the beginning of the reading. With empty-measure skipping enabled, it can select the first measure containing music. Check the reported measure.
* “first measure”: Returns to the beginning of the reading. With empty-measure skipping enabled, it can select the first measure containing music. Check the reported measure.
* “last measure”: Selects the first position of the last supplied measure.
* “go to the chorus”: Selects the first section with chorus in its label.
* “go to chorus”: Selects the first section with chorus in its label.
* “go to the verse”: Selects the first section with verse in its label.
* “go to verse”: Selects the first section with verse in its label.
* “go to the bridge”: Selects the first section with bridge in its label.
* “go to bridge”: Selects the first section with bridge in its label.
* “go to the intro”: Selects the first section with intro in its label.
* “go to the outro”: Selects the first section with outro in its label.
* “read notes”: Reads the current contents of the detail field.
* “read measure”: Describes the current measure.
* “what chord”: Reads the written chord when available. A possible harmony derived from the notes is identified as a suggestion.
* “what chord is this”: Reads the written chord when available. A possible harmony derived from the notes is identified as a suggestion.
* “tell me the chord”: Reads the written chord when available. A possible harmony derived from the notes is identified as a suggestion.
* “read chord suggestions”: Reads the written chord when available. A possible harmony derived from the notes is identified as a suggestion.
* “repeat”: Rereads the short description of the selected position.
* “repeat that”: Rereads the short description of the selected position.

### Playback

* “play”: Starts from the beginning of the piece or the active loop, or resumes at the pause point. If music is already playing, it continues.
* “start playing”: Starts from the beginning of the piece or the active loop, or resumes at the pause point. If music is already playing, it continues.
* “play from here”: Starts from the beginning of the piece or the active loop, or resumes at the pause point. If music is already playing, it continues.
* “play music”: Starts from the beginning of the piece or the active loop, or resumes at the pause point. If music is already playing, it continues.
* “pause”: Pauses active playback at its current point. Use the Resume command to continue.
* “pause playback”: Pauses active playback at its current point. Use the Resume command to continue.
* “resume”: Starts from the beginning of the piece or the active loop, or resumes at the pause point. If music is already playing, it continues.
* “continue playing”: Starts from the beginning of the piece or the active loop, or resumes at the pause point. If music is already playing, it continues.
* “slower”: Changes playback speed by ten percentage points within the available range. The reply reports the new percentage.
* “play slower”: Changes playback speed by ten percentage points within the available range. The reply reports the new percentage.
* “faster”: Changes playback speed by ten percentage points within the available range. The reply reports the new percentage.
* “play faster”: Changes playback speed by ten percentage points within the available range. The reply reports the new percentage.
* “normal speed”: Sets the playback speed to 100 percent.
* “current playback speed”: Reads the current speed percentage.
* “stop”: Stops score playback and practice drums, then returns focus to the current Reader beat.
* “stop playback”: Stops score playback and practice drums, then returns focus to the current Reader beat.
* “stop music”: Stops score playback and practice drums, then returns focus to the current Reader beat.

### Practice and bookmarks

For an inclusive loop range, replace each endpoint with an existing measure from one through nine hundred ninety-nine. You can say measure or measures, and through or to:

* “loop measures four through eight”: Set that inclusive loop range. The first measure is selected and current playback stops.
* “play”: Start playback of the range.

The reply confirms both endpoints.

* “read practice note”: Reads a saved reminder and its location. The reply gives its number in the reminder list.
* “next practice note”: Browses saved reminders in score order. The reply gives the reminder number and location while the score selection stays put.
* “previous practice note”: Browses saved reminders in score order. The reply gives the reminder number and location while the score selection stays put.
* “loop settings”: Opens the dialog for the loop range and optional speed increases.
* “set loop options”: Opens the dialog for the loop range and optional speed increases.
* “gradual speed settings”: Opens the dialog for the loop range and optional speed increases.
* “loop this measure”: Stops playback, selects the beginning of this measure and sets it to repeat. Use the Play command to hear the loop.
* “stop looping”: Stops playback and clears both loop endpoints. The reply confirms that the loop is cleared.
* “clear loop”: Stops playback and clears both loop endpoints. The reply confirms that the loop is cleared.
* “count in on”: Stops current playback and changes the four-beat practice count-in. The reply confirms the setting.
* “count in off”: Stops current playback and changes the four-beat practice count-in. The reply confirms the setting.
* “bookmark here”: Stores a bookmark at this position in the saved music file’s practice records. The reply gives its location.
* “go to bookmark”: Jump directly to the most recent bookmark for this version of the file.
* Alt+Shift+K: Choose from saved bookmarks.

### Speech and the live teacher

* “silence speech”: Mutes ordinary ChatGPT read-aloud. Music, AI teacher and microphone keep their settings. The reply confirms the mute.
* “resume speech”: Restores ordinary ChatGPT speech if read-aloud is enabled. The reply confirms the setting.
* “start teacher”: Requests a live AI teacher connection. Read the connection status before speaking to the teacher.
* “talk to teacher”: Requests a live AI teacher connection. Read the connection status before speaking to the teacher.
* “stop teacher”: Ends the live AI teacher connection. Read the returned connection status.
* “end teacher lesson”: Ends the live AI teacher connection. Read the returned connection status.
* “disconnect teacher”: Ends the live AI teacher connection. Read the returned connection status.
* “talk to guide”: Open Ask ChatGPT for a typed question.
* F5: Open the same typed question field by keyboard.

Type your question in the message field.

* Enter: Send the typed question.
* “stop listening”: Turn off local voice commands.
* Ctrl+Alt+L: Restart the microphone by keyboard.
* Start listening: Restart the microphone through the named control.
* “stop speaking”: Leaves the microphone on. Command replies are text. To interrupt a reply being read aloud, use your screen reader’s stop-speech key.
* “speak replies on”: The reply confirms that local command feedback is text for your screen reader or Braille display.
* “speak replies off”: The reply confirms that local command feedback is text for your screen reader or Braille display.

### Help and the spoken phrase list

* “voice help”: Returns the complete list of voice commands as readable text.
* “tell me the voice commands”: Returns the complete list of voice commands as readable text.
* “list commands”: Returns the complete list of voice commands as readable text.
* “show voice commands”: Returns the complete list of voice commands as readable text.
* “keyboard help”: Open keyboard help.
* Escape: Return to the Reader.
* “user guide”: Open the in-app text guide.
* Escape: Return to the Reader.
* “what can I say”: Starts the short command suggestions. The reply identifies the first group.
* “next”: Reads the next group of command suggestions. For score navigation, use the Next beat or Next measure command.
* “stop help”: Closes the command suggestions. The microphone keeps listening for Reader commands.

# Appendix C. Guided tutorials and checked practice

* Ctrl+Shift+H: Open Guided tutorials from the Reader or Composer.

Guided tutorials presents one instruction at a time. This appendix gives the full topics as headings. The named tutorial controls are explained under Getting help and changing keyboard shortcuts; checked practice exercises follow the written tutorials.

## Guided tutorials

### Start with a song

Start with a music file you have. You will read one position, move to another measure and choose another part if the score has one. In the Reader, Ctrl+D opens an included practice example. For two-staff practice, press Ctrl+O and open Samples/01-Piano.musicxml. Samples/03-Voice-and-piano.musicxml also has a singer.

#### Step 1 of 5: Open music to read

##### What to do

Press Ctrl+O in the Reader or Composer and open your score or saved reading from wherever you saved it. It opens in the Reader; an open composition stays open.

##### What to expect

A MusicXML, Guitar Pro or MuseScore file with several supported parts offers a part list. Choose the instrument or singer you want. A one-part score opens directly. For a MIDI file with several channels, press Ctrl+T after opening to choose one.

##### If something is wrong

Escape in the Open dialog or part list keeps your previous reading. If a PDF opens conversion choices, see Read PDF text and repair printed music before sending it for repair.

#### Step 2 of 5: Focus Notes and chords

##### What to do

Press Ctrl+2 to focus Notes and chords.

Right and Left Arrow move between written positions; Ctrl+Page Down and Ctrl+Page Up move by measure.

##### What to expect

The selected position names its measure and beat. It may hold one note, several notes sounding together or a rest.

##### If something is wrong

If the arrows read characters, press Ctrl+2 to put focus back in Notes and chords.

#### Step 3 of 5: Read the selected position

##### What to do

Press Tab from Notes and chords for full Beat attributes. Press Ctrl+3 for Explanation of current beat. Read either with your screen reader or Braille display.

##### What to expect

Both commands keep your place. Beat attributes gathers available notes, durations, lyrics and markings, plus continuing notes and rests when their timing is known.

##### If something is wrong

Ctrl+2 or Escape returns to the same musical position.

#### Step 4 of 5: Choose another part when supplied

##### What to do

With the original score open, press Ctrl+T and choose the instrument or singer.

##### What to expect

The Reader describes the chosen part. Ctrl+1 gives the source summary, including available parts.

##### If something is wrong

Escape keeps your current part. From a saved reading, locate its linked original score when prompted.

#### Step 5 of 5: Find help for a control

##### What to do

Press F1 for help on the control with focus.

For a longer explanation, press Ctrl+Shift+U for Help, User guide and choose a subject in Guide headings.

##### What to expect

The local help opens without changing your music.

##### If something is wrong

Escape closes help; Ctrl+2 returns to Notes and chords.

### Find commands in menus

A menu can help you find a command whose shortcut you have forgotten. Try Settings first, then compare how the arrows work in the menu and in the score.

#### Step 1 of 4: Open a menu

##### What to do

* In the Reader press Alt+S to open Settings. Press Enter on Reading to open its submenu, then Enter on Pitch-only reading to inspect its setting. Press Escape to leave the menu. Press Alt+H to open Help directly.

##### What to expect

* Right Arrow at the menu-bar level moves across menus; Right Arrow on Reading opens its submenu. Enter opens the selected submenu or dialog. Alt+Shift+N is the direct shortcut for Pitch-only reading.

##### If something is wrong

* Escape leaves the setting unchanged. Press Escape again if a menu remains open, then Ctrl+2 to return to Notes and chords.

#### Step 2 of 4: Choose a command

##### What to do

* Alt+F: Open File for opening and saving.
* Alt+N: Open Navigate for moving through music.
* Alt+P: Open Playback.
* Alt+R: Open Practice for loops and reminders.
* Alt+C: Open ChatGPT, Claude and Gemini.
* Alt+A: Open AI teacher.
* Alt+V: Open Voice control.
* Alt+S: Open Settings.
* Alt+H: Open Help. Choose a command with the arrows and press Enter.

##### What to expect

A command ending in three dots usually asks for more choices in a dialog.

##### If something is wrong

* Tab and Shift+Tab move between dialog controls. Escape or Cancel leaves its unconfirmed choices unchanged.

#### Step 3 of 4: Understand focus and controls

##### What to do

* Press Ctrl+2 to focus Notes and chords. Use Left or Right Arrow to move through time. Use Up or Down Arrow to inspect notes at the same time. Press Tab to read the selected position as text.

##### What to expect

In Beat attributes, the arrows read text. Moving through its words preserves the selected musical position.

##### If something is wrong

Press Ctrl+2 before trying to move to a new note.

* Use Alt+Tab if another work window has focus.

#### Step 4 of 4: Find an action by name

##### What to do

Press Ctrl+Alt+P for the command palette. Type part of a name or shortcut, press Down Arrow to hear the matches, then press Enter on a menu command.

##### What to expect

Its entry gives the current shortcut and menu route. An entry for a key used only inside one control tells you where it works.

##### If something is wrong

* Escape closes the palette. Alt+H, then K opens Keyboard commands.

### Navigate with keyboard, screen reader and Braille

Read where you are in musical time, then inspect everything happening at that moment. The checked exercise “Read a MusicXML score” supplies a three-measure example of rests, repeated chord names and a change of chord.

#### Step 1 of 4: Move in musical time

##### What to do

* Press Ctrl+2. Right and Left Arrow move through written positions.
* Ctrl+Shift+Down and Ctrl+Shift+Up move to the next or previous beat across all staves.
* Ctrl+Page Down and Ctrl+Page Up move by measure.
* Ctrl+Home: Select the first note group.
* Ctrl+End: Select the last note group.

##### What to expect

A position can contain a chord or a rest, including a rest between numbered beats. A held tie alone may add no new position.

##### If something is wrong

If the arrows read text, press Ctrl+2. At the end of the score, move in the opposite direction.

#### Step 2 of 4: Inspect this position and find your place

##### What to do

* At a position, use Up or Down Arrow to inspect simultaneous rows. F11: Report your measure and beat.

Ctrl+F11: Report the tempo here. From the score, press Tab for full Beat attributes.

##### What to expect

* F11 reports the measure and beat.

Ctrl+F11 reports the written or practice tempo and the effective playback tempo. Neither command moves the music.

##### If something is wrong

* If focus has moved away from the score, press Ctrl+2 to return to the same musical position.

#### Step 3 of 4: Jump to a measure or chord change

##### What to do

Press Ctrl+G or Ctrl+M, type a measure number and press Enter.

Alt+Right Arrow: Move to the next change of chord.

* Alt+Left Arrow: Move to the previous change of chord.

##### What to expect

If two measures say C and the next says G, the next change from the first C is G. Ctrl+Page Down still reaches the second C when you want that measure.

##### If something is wrong

* If a number within the score has no readable position, SpeakTab moves to the next available measure. For a number beyond the last measure, enter a number within the range shown, or press Escape to cancel. A score without chord changes has no change to jump to.

#### Step 4 of 4: Read with speech or Braille

##### What to do

* Press Ctrl+3 for the selected beat’s explanation. Read the text with speech or Braille.
* Then press Ctrl+1 to examine the source text or score summary.

##### What to expect

For plain tablature, Ctrl+1 shows the imported characters. For a structured score, it describes the source.

Ctrl+3 describes just the selected musical position.

##### If something is wrong

Ctrl+2 returns to the same musical position. Press Tab there for full beat detail even if concise reading is on.

### Read strings, chords, lyrics and beats

In ordinary guitar reading, SpeakTab reports a note's pitch together with any supplied string and fret. A staff-only note has a pitch without a fingerboard position; a chord chart may give only chord names. Check what the source supplies.

#### Step 1 of 4: Identify the source information

##### What to do

* With the music open, press Ctrl+1 for its source text or score summary.

Press Ctrl+2 to inspect a position.

##### What to expect

Staff notation can provide pitches and written durations. A chord chart might give only chord names and words. The selected instrument determines whether string labels are meaningful.

##### If something is wrong

* If you need an exact melody, open a structured score with that part using Ctrl+O. A chord chart alone cannot supply it.

#### Step 2 of 4: Read a chord

##### What to do

At a simultaneous chord, use Up or Down Arrow to inspect each note sounding at that position. Ctrl+4 shows Tuning and source availability.

##### What to expect

* For a fretted note with supplied string and fret, ordinary reading includes its pitch; fret 0 means an open string. Staff-only parts give pitches without fingerboard positions. In standard guitar tuning, string 1 is the highest string.

##### If something is wrong

If a fretted part has no known tuning, press Ctrl+4 and Tab to User-provided tuning, high to low. For a text tab, enter a recognized tuning name or six open pitches, highest first, and press Enter. For a structured fretted score, the tuning you supply is retained as a note.

* To save it with the reading, press Ctrl+S, choose Text and press Enter.

#### Step 3 of 4: Move between chords and read their lyrics

##### What to do

* Alt+Right Arrow: Jump to the next chord change.
* Alt+Left Arrow: Jump to the previous chord change.

Alt+Shift+L reads supplied lyrics at that position.

##### What to expect

Reader status shows the supplied lyrics for that beat or chord. Changing chord skips consecutive positions with the same chord name.

##### If something is wrong

If the position has no words, try an adjacent sung note.

#### Step 4 of 4: Check timing qualifications

##### What to do

* Press Alt+Shift+I, or Alt+R, then Y, to open Review import summary and uncertainties.
* Read the report, close it with Escape, then inspect the relevant measure with Ctrl+G.

##### What to expect

The report identifies the part, recovered measures and timing limitations. A tab with estimated positions such as 1.25 or 1.75 may lack written durations.

##### If something is wrong

* For printed dynamics:
* Ctrl+Shift+D: Find the next marking.

Ctrl+Alt+D: Find the previous marking. Compare an uncertain passage with its source.

### Find music online

F2 searches tabs and chord charts.

Use Find music (Alt+F, then F) when you also want written scores. Checked music is a file SpeakTab inspected; Website page opens a source in your browser.

#### Step 1 of 4: Search for music

**What to do**

Press F2 for Find music, or Alt+F, then F. Enter an artist or composer, a title, or both. Source filter and Material can narrow the search; their starting choices include all sources and music types. Press Enter from a search field to run Search now.

**What to expect**

Music results lists matching checked files and website pages. Searching alone does not download or open music.

**If something is wrong**

Ctrl+F returns to Artist or composer so you can try fewer words or another source. For optional AI discovery, Tab to AI search the web and press Space; in AI song search, Tab to Search with AI and press Space.

#### Step 2 of 4: Open checked music

**What to do**

Press Ctrl+L for Music results. Select Checked music and press Enter.

Alternatively Alt+D activates Download and open for the selected result.

**What to expect**

SpeakTab saves the supported file in the My Music folder beside SpeakTab.exe and opens it in the Reader. A multipart score offers a part list.

**If something is wrong**

If the arrangement is wrong, return to Find music and revise the query.

#### Step 3 of 4: Open music from a website page

**What to do**

Select Website page and press Enter to open its source in your browser. If that edition offers a supported file, download it. Alt+Tab: Return to SpeakTab.

Ctrl+O: Open the downloaded file in the Reader from wherever you saved it.

**What to expect**

Opening the webpage does not import music. The downloaded file becomes a reading only after SpeakTab opens it.

**If something is wrong**

If the site offers only a picture, video or protected viewer, look for an edition with a permitted file download.

#### Step 4 of 4: Paste selectable tab or chord text

**What to do**

Copy selectable tab or chord text with Ctrl+C.

In the Reader:

Ctrl+2: Focus Notes and chords.

Ctrl+V: Import the copied music.

**What to expect**

SpeakTab opens a reading when the copied text contains supported music.

**If something is wrong**

Copy the visible music characters and try again. If SpeakTab cannot recognize them, try a supported downloadable file.

### Play and practice a passage

Start with a few measures you know. Slow the music until you can play along, then compare any picking or strumming directions with the score.

#### Step 1 of 5: Play a short section

##### What to do

* Select a position with Ctrl+2 and the arrows.
* Ctrl+P: Start at the beginning of the score or the active loop. Press Ctrl+P again to pause or resume in place.
* Ctrl+Shift+P: Stop playback.

F12: Silence or resume SpeakTab's automatic note, beat and measure announcements during playback. The music continues; manual navigation and the AI teacher are unaffected.

##### What to expect

You hear the selected reading. If a practice loop is enabled, playback repeats its range.

##### If something is wrong

* If a section repeats unexpectedly, stop playback, then clear the practice loop with Ctrl+Shift+0.

#### Step 2 of 5: Slow the music

##### What to do

* Press Ctrl+Shift+Page Down to reduce playback speed by ten percentage points, for example from 80 to 70 percent.
* Ctrl+Shift+Page Up raises it.

Ctrl+Shift+F8 reports the current percentage.

##### What to expect

The same notes take longer or shorter to play. Their written values stay the same.

##### If something is wrong

* Press Ctrl+Alt+Shift+5 for normal speed.

Alt+P, then C reports the current speed in Reader status.

#### Step 3 of 5: Prepare to play along

##### What to do

* Press Alt+S, then P, then O for the four-beat count-in. Check the option with Space, Tab to Apply and press Space. For backing parts in an original multipart score, use Alt+S, then P, then L. Choose parts with Up or Down Arrow and Space. Tab to OK and press Enter to save the mix without playing. Tab also reaches All parts, Other parts, Solo highlighted part, Mute highlighted part and Clear all; press Space on one to change the checks. At least one part must be checked for OK. Escape cancels the chooser in one step.

##### What to expect

The count-in gives four preparation beats.

* Ctrl+Shift+M: Start the checked mix directly, opening its chooser first if needed.
* Ctrl+P: Play the reading part, or pause or resume a checked mix while it plays.

##### If something is wrong

* Ctrl+Shift+P: Stop the mix.
* Ctrl+Shift+M: Restart the checked mix.
* Alt+S, then P, then S: Open tempo and sound for this reading.

#### Step 4 of 5: Check written technique

##### What to do

* At the opening position, press Tab from Notes and chords for full Beat attributes and any recognized written source pattern. At a later beat, Tab gives its supplied stroke and markings. Ctrl+Shift+W opens the separate written-pattern list from anywhere in the Reader.

##### What to expect

* A source-wide pattern is labelled as general guidance, not assigned to this beat. A beat-specific stroke appears only where the score supplies it. A chord label alone leaves the stroke direction open.

##### If something is wrong

If no written pattern appears, the source may not supply one in readable text. Images and video-only patterns cannot be recovered from the chord name.

#### Step 5 of 5: Set up an optional MIDI foot pedal

##### What to do

Ctrl+Alt+F7, or Alt+S, then P, then I: Open MIDI foot pedal control. Choose the MIDI input device. Search or select Next beat, Previous beat, Next measure, Previous measure, Play or pause, Stop playback, Where am I, or another supported Reader action. Alt+L activates Learn selected action. Press the pedal once. Alt+E enables control; Alt+S saves.

##### What to expect

The learned pedal triggers the selected Reader action. Notes, control changes and program changes are supported. The screen reader uses its own configured speech output.

##### If something is wrong

If no input device appears, reconnect it and reopen Ctrl+Alt+F7. Alt+C clears a selected assignment; learn it again and save. Test the pedal before playing.

### Loop measures and beats

A practice loop repeatedly plays the passage you choose. Try one measure first, then use measure numbers or two exact beat positions for a longer or shorter passage.

#### Step 1 of 4: Repeat just the selected measure

##### What to do

Select a position in the measure with Ctrl+2 and the arrows.

* Ctrl+Shift+L: Open Loop measures with First measure and Last measure both set to the selected measure.
* Set Steady loop playback speed percent from 25 to 200. Or check Increase playback speed automatically after complete loop repetitions, then set Starting speed, Target speed, Increase in percentage points and Complete loop repetitions before each increase.
* Choose Enable loop, then Ctrl+P to play.

##### What to expect

The entire measure repeats. Ctrl+Shift+P stops the music and retains the range for another attempt.

##### If something is wrong

* If the wrong measure appears, Cancel preserves the previous loop and speed. Select the intended measure and press Ctrl+Shift+L again.

Ctrl+Shift+0 clears the loop.

#### Step 2 of 4: Repeat a range of whole measures

##### What to do

Ctrl+Shift+9: Open the same Loop measures window. Enter First measure and Last measure, then set Steady loop playback speed percent from 25 to 200. For automatic increases, check Increase playback speed automatically after complete loop repetitions and fill Starting speed, Target speed, Increase in percentage points and Complete loop repetitions before each increase.

* Choose Enable loop, then press Ctrl+P.

##### What to expect

Both numbered measures are included. Reader status confirms the range.

##### If something is wrong

* If the range is rejected, check that both measures exist and the last follows or equals the first. Cancel preserves the previous loop and speed. Ctrl+Shift+8 stops further automatic speed increases at the current speed.

#### Step 3 of 4: Choose a shorter passage

##### What to do

* Ctrl+Shift+P: Stop playback.
* Ctrl+2: Focus Notes and chords.
* Use the arrows to reach the first included beat and press Ctrl+Shift+1 for Set loop start at selected beat.
* Move to the last included beat and press Ctrl+Shift+2 for Set loop end and enable repeat.
* Press Ctrl+P.

##### What to expect

Playback repeats the exact selected range, including its final position. Both endpoints can lie within a measure.

##### If something is wrong

* If an endpoint is wrong, stop and set both again. F11 reports the selected position before you mark it.

#### Step 4 of 4: Return to ordinary playback

##### What to do

* Ctrl+Shift+P: Stop playback.
* Ctrl+Shift+0: Clear the loop using the number row. The menu alternative is Alt+R, then C.
* Ctrl+2: Focus Notes and chords.
* Ctrl+P: Play from the beginning of the score.

##### What to expect

Ordinary playback continues past the former loop end.

##### If something is wrong

If a section still repeats, check Reader status for a practice loop and check the original for a written repeat.

### Use Voice control

Voice control recognizes a fixed list of spoken app commands when your hands are on an instrument. Replies remain text for your screen reader or Braille display. The AI teacher and Composer dictation have separate purposes.

#### Step 1 of 3: Read the spoken phrases

##### What to do

Press Ctrl+Shift+X for the exact Voice control phrases. Choose a short phrase such as “next measure”.

##### What to expect

The phrase list opens without starting the microphone. It includes the supported words and examples.

##### If something is wrong

If Require SpeakTab wake word is on, say “SpeakTab” before each command.

#### Step 2 of 3: Listen and try a command

##### What to do

Press Ctrl+Alt+L to start local listening. With a score open, say “next measure”. At a simultaneous chord, say “read all notes here”, then “next note in chord” or “previous note in chord”. You can also say “play” and “stop music”.

##### What to expect

The chord phrases report the supplied pitches together or one at a time without moving in time. “Next note” moves to another written position, which may be a rest; “next played note” skips to the next supplied pitched attack. Voice control reports each result as text.

##### If something is wrong

If a phrase is not heard, check the default microphone, Windows microphone permission, and installed English speech recognizer. If no pitches are supplied here, SpeakTab says so.

#### Step 3 of 3: Stop listening

##### What to do

Say “stop listening” or press Ctrl+Alt+L while listening is on.

##### What to expect

SpeakTab reports that local Voice control is off.

##### If something is wrong

Closing the Voice control window does not stop listening. Open Local voice command settings with Alt+S, then V, then L to check its status.

### Choose concise or compact reading

Compare the same beat in different reading styles. Concise explanations shorten the description. Compact pairs shorten how supplied guitar fingerings are written.

#### Step 1 of 3: Compare full and concise

##### What to do

* Press Ctrl+2 and choose a beat.

Press Ctrl+3 and read the explanation.

* Alt+Shift+Q: Change concise reading.
* Ctrl+3: Read the explanation again in that style.
* Its Settings dialog is under Reading, Concise explanations (Alt+S, then R, then C).

##### What to expect

A long beat description becomes shorter. Its first words can stay the same in both styles.

##### If something is wrong

* Choose a beat with several notes or markings if the difference is hard to hear. Ctrl+2 followed by Tab always reads full Beat attributes.

#### Step 2 of 3: Try compact pairs

##### What to do

On a fretted part, choose a position with supplied fingering. Press Alt+Shift+F to change compact pairs.

* The Settings path is Reading, Compact string-fret pairs (Alt+S, then R, then O).

##### What to expect

The first number is the string and the second is the fret. For instance, 1-0 is the open first string and 2-3 is the second string at fret 3.

##### If something is wrong

* Use a part with actual string and fret data. Press Alt+Shift+F again to restore full wording.

#### Step 3 of 3: Read the setting explanation and return

##### What to do

* Press Alt+S, then R, then O. Tab from the compact-pairs checkbox to its explanation.
* Shift+Tab returns to the checkbox.

##### What to expect

You can read what the preference changes before applying it. Changing the style keeps your musical position.

##### If something is wrong

Escape leaves the setting as it was. Press Ctrl+2 to return to Notes and chords.

### Save, reopen and export a reading

Save file uses one Windows Save dialog for a resumable Text reading or a readable copy. Choose the folder and filename each time. Export music files is a separate command for notation and playback files.

#### Step 1 of 4: Save a reading to resume

##### What to do

* Ctrl+S: Open Save file.
* Alt+F, then S: Open the same Save dialog from File.

In Save as type, choose Text, choose a folder and filename, then save.

##### What to expect

The .txt reading keeps the selected part, current place, entered tuning and practice state. Open it with Ctrl+O from wherever you saved it. Other parts remain in the original score.

##### If something is wrong

If a folder cannot be used, choose another. Cancel leaves the reading open. Keep the original score if you may need its other parts.

#### Step 2 of 4: Reopen and resume

##### What to do

* Ctrl+O: Open file, then choose the saved Text (.txt) reading from wherever you saved it.
* Alt+Shift+O: Open the saved Text reading linked to the current score and part, when one exists.

##### What to expect

The saved Text reading opens with its part, place and practice state. It can open even if the original score has moved.

##### If something is wrong

If the saved .txt file is missing, check the folder selected when it was saved. Open the original score with Ctrl+O if you need another part or the full notation.

#### Step 3 of 4: Save a readable copy or export music

##### What to do

* Ctrl+S: Open the Save dialog again.

In Save as type, choose Word, Markdown, HTML, contracted textual Braille or uncontracted textual Braille. Choose a folder and filename, then save.

* Alt+F, then 7: Open Export music files for MusicXML from Guitar Pro, MIDI or experimental Braille music from MusicXML.

##### What to expect

Word, Markdown, HTML and textual BRF are readable copies. Export music files produces the chosen notation, playback or music Braille file. Neither replaces your original score.

##### If something is wrong

Check Save as type before saving, and use another filename when you want to keep an earlier copy. A readable copy is separate from a resumable Text reading.

#### Step 4 of 4: Find the saved reading and original

##### What to do

* Ctrl+5: Focus Saved reading path for the current saved Text file. The same control is under Settings > Saved readings > Saved reading path (Alt+S, then S, then P).
* Ctrl+O: Open the original score from wherever you saved it when you need another part or its full notation.

##### What to expect

The saved Text reading stays in the folder you chose. Word, Markdown, HTML and BRF copies remain in their own chosen folders.

##### If something is wrong

If Saved reading path is empty, save a Text (.txt) reading with Ctrl+S first. The original score is a separate file and is not changed by Save file.

### Review and repair uncertain music

Compare a doubtful passage with the original before correcting it. A wording edit changes this reading's description; connected repair makes a separate score.

#### Step 1 of 5: Identify the problem

##### What to do

* Ctrl+1: Read the source summary.
* Alt+Shift+I: Open Review import summary and uncertainties.

Note the affected part, measure and beat, then compare them with the original.

##### What to expect

You can tell which details the source supplied and which details need review.

##### If something is wrong

A chord chart may provide accompaniment without a melody. Check the source before treating absent notes as an import error.

#### Step 2 of 5: Correct the description locally

##### What to do

* Ctrl+R: Open Ask or correct this reading.

Choose Offline in Answer provider. Type a question about the selected beat.

* Ctrl+Enter: Send that offline question.

For a wording correction, Tab to Editable short beat announcement or Editable full explanation for this beat, edit the text and choose Save.

##### What to expect

The corrected words belong to this reading. The original score's notes and durations do not change.

##### If something is wrong

If the pitches or rhythm are wrong, use a score correction instead of editing the description.

#### Step 3 of 5: Request a separate score repair

##### What to do

* Alt+F, then 9, then R: Open Repair with AI for the current file.

In the repair window, check the selected source and What the AI should repair. Choose ChatGPT saved connection, Claude API key or Gemini API key in Repair assistant. For ChatGPT, Alt+E connects the account if needed. For Claude, enter a Claude Console key in Session-only provider API key, then Load models. For Gemini, enter a Google AI Studio API key; the suggested model is ready, or choose Load models. Check the file and request.

* F5: Send the checked file and request from the repair window.

##### What to expect

SpeakTab reports progress and keeps the original file. A connected request can use account allowance or provider credits.

##### If something is wrong

Tab to Cancel repair and press Space to stop an active request. Completed passages remain available.

#### Step 4 of 5: Inspect the result and its gaps

##### What to do

* F6: Read repair status, coverage and missing passages.
* Alt+O: Open the available repaired or provisional reading from the repair window.

Compare the opening, a later passage and the ending with the original.

##### What to expect

A provisional reading keeps its reported gaps. Opening a result does not certify that every note was recovered.

##### If something is wrong

Keep the original and the coverage report so you can identify the passage needing another attempt.

#### Step 5 of 5: Discuss or correct a remaining problem

##### What to do

* F8: Focus Message to AI repair in the repair window.

Describe the page, part and measure that differ from the original.

* Ctrl+Enter: Send a discussion message without changing the score.
* Ctrl+Shift+Enter: Request a corrected score using the original and available draft.
* F7: Read the repair conversation.

##### What to expect

A discussion reply is text. A correction request can produce another score for you to compare with the source.

##### If something is wrong

* Ctrl+Shift+B: Prepare a bug report if a SpeakTab control fails. Review the report before sharing it.

### Read PDF text and repair printed music

A PDF can contain printed staves, TAB, letter-name or Nashville-number chords, lyrics, or a mixture. Compare every recovered page with the original. In this release, F2's Read downloaded sheet music control is unavailable and local printed-staff recognition is disabled. Use Ctrl+O for an existing structured score, or the PDF text and optional AI repair choices below for a PDF or image.

#### Step 1 of 3: Choose a PDF method

##### What to do

Open the PDF with Open file. In PDF reading choices:

* Alt+T: Read available PDF text (limited).
* Alt+A: Open in-app AI repair, then choose ChatGPT, Claude or Gemini in Repair assistant.
* Alt+W: Prepare ChatGPT website or Work prompts.

A PNG, JPEG or TIFF image opened with Ctrl+O goes to in-app repair. The separate local staff-reading control in F2 is unavailable in this release. Keep the original image for comparison with any optional AI repair result.

##### What to expect

Alt+T may recover PDF text, chord names or selectable tab; it does not recover printed staff notes. Local printed-staff recognition is unavailable in this release. Opening a repair choice does not send the file.

If Choose PDF reading appears, Tab to Yes and press Enter for the named Nashville-number chart and supplied lyrics; its four-beat practice count is inferred. Tab to No and press Enter for the separately reported string/fret positions, or Tab to Cancel and press Enter to keep the previous reading. Check the position and page counts against the PDF.

##### If something is wrong

If the PDF reading misses pages or mistakes chart numbers for frets, return to the original. If This file needs help opens, choose optional connected repair (Alt+F, then 9, then R) and compare its result page by page; the local printed-sheet option is unavailable in this release.

#### Step 2 of 3: Repair inside SpeakTab

##### What to do

After choosing in-app repair, check Music file to repair and What the AI should repair. Choose ChatGPT saved connection, Claude API key or Gemini API key in Repair assistant. For ChatGPT, Alt+E connects the account if needed. For Claude, enter a Console key in Session-only provider API key, then Load models. For Gemini, enter a Google AI Studio API key; the suggested model is ready, or choose Load models.

* F5: Send the PDF from that window.
* F6: Read progress and the coverage report.
* Alt+O: Open the available repaired or provisional reading when a result is ready.

##### What to expect

The repaired file opens as a separate reading with navigable parts, measures and beats when the source supports them.

##### If something is wrong

Choose Open provisional reading only if you want to inspect a partial result with its missing passages. Lesson 11 covers a correction request.

#### Step 3 of 3: Use website prompts

##### What to do

After choosing website prompts, select Convert original file. Tab to Copy request and open website, then press Enter.

In the browser, sign in, attach the original PDF, paste the prepared request and send it.

Save the returned music file. Back in SpeakTab's request window, Tab to Open returned file and press Space.

##### What to expect

The returned file opens for comparison with the PDF. Preparing the request does not attach or send the PDF.

##### If something is wrong

Choose Correct previous ChatGPT result in the request window for a follow-up, then compare the revised score with the original.

### Ask written questions with ChatGPT, Claude or Gemini

Written questions can clarify a marking, chord or passage in the open reading. SpeakTab keeps the reply as text for speech or Braille; asking does not change the score.

#### Step 1 of 4: Choose an answer service

##### What to do

* Ctrl+Shift+C: Open written questions.

Ctrl+Alt+J: Focus Answer service. Choose ChatGPT account, Claude API key or Gemini API key.

* For ChatGPT, press F4, complete sign-in and return to SpeakTab. Ctrl+Alt+C reads its connection status.

For Claude, enter a Claude Console API key in the masked field and press Enter to load models. For Gemini, enter a Google AI Studio API key; its suggested model is ready, or press Enter to load others.

Ctrl+Alt+M: Focus the model list and choose a model.

##### What to expect

ChatGPT uses the saved account connection for questions and default in-app repair. Claude and Gemini use separate APIs; their keys stay in this chat only. In repair, select the same provider and enter its key again. Website subscriptions do not connect those API modes.

##### If something is wrong

If models do not load, check the selected service and its account or key. You can keep reading without an AI service.

#### Step 2 of 4: Ask about the open reading

##### What to do

* Ctrl+Shift+C: Open written questions.
* F5: Focus the question field.

Type your question and press Enter to send it.

* F6: Focus the full written answer.

##### What to expect

The answer remains readable as text. Include the part and measure when they matter to your question.

##### If something is wrong

Check the selected service and model from step 1. You can return to the score without changing the music.

#### Step 3 of 4: Read or hear the answer

##### What to do

Read the answer with your screen reader or connected Braille display.

* F7: Replay the written answer.
* Ctrl+Alt+S: Switch automatic spoken answers on or off.

##### What to expect

The written answer stays available even when automatic speech is off.

##### If something is wrong

Ask a more specific follow-up and compare musical claims with the open score.

#### Step 4 of 4: Check an answer about SpeakTab

##### What to do

* Ctrl+Alt+P: Find the named command and its current key assignment.
* F1: Read help for the control with focus.
* Ctrl+Shift+U: Open the User guide for longer instructions.

##### What to expect

These local references tell you what the installed app can do. A question alone does not operate a control.

##### If something is wrong

Use the exact action name from the answer in Find a command, then check that control's help before using it.

### Assign your own keyboard shortcuts

Make a shortcut for a command you use often. SpeakTab checks collisions within the app. Your screen reader and Windows may already use the same keys.

#### Step 1 of 4: Open the shortcut editor

##### What to do

* Press Alt+S, then K, then M. Tab to Find an action to customize, enter part of its name and Tab to Actions and assigned keyboard shortcuts. Select the action with the arrows.

##### What to expect

Read its name, menu route and current shortcut before making a change. Basic protected keys are identified in the editor.

##### If something is wrong

Escape closes the editor without saving staged changes.

#### Step 2 of 4: Assign an optional key

##### What to do

* Tab to New shortcut and press the combination. Tab to Assign and press Space. Read Shortcut assignment result.

##### What to expect

An accepted combination is staged. If it is reserved or already assigned inside SpeakTab, the result explains the conflict.

##### If something is wrong

SpeakTab cannot detect every shortcut intercepted by Windows, another app or your screen reader. Choose another key if it is already in use. Save and close commits the assignment.

#### Step 3 of 4: Clear or save

##### What to do

* To remove an optional key, select its action, Tab to Clear selected optional shortcut and press Space. To keep the staged assignments, Tab to Save and close and press Space.

##### What to expect

Menus and the command palette show the saved assignments. The printed reference gives the defaults.

##### If something is wrong

Escape or Cancel discards unconfirmed changes. Test the saved shortcut with the intended window and control focused.

#### Step 4 of 4: Know the New score default

##### What to do

In the Reader press Ctrl+Shift+N for New score. Inspect the instrument templates.

##### What to expect

* A template creates a new Composer project when you choose Create score.

##### If something is wrong

Escape leaves the chooser. If this shortcut does something else, check the active window and your saved assignment.

### Enter notes with selections

Use the note-entry controls to add a passage directly to Score. Begin with a single instrument so you can hear each pitch and check where the next one will go.

#### Step 1 of 7: Open note selection

##### What to do

* In the Reader or Composer, press Ctrl+Shift+N. Choose an instrument in Parts. Tab through Time signature: beats per measure, Time signature: beat unit, and Key signature; leave 4/4 and no sharps or flats if they suit your music. Tab to Create score and press Space.
* In Composer, press Ctrl+E for Enter notes. You can also use Choose notes and rhythm on the Enter music tab or Add notes or rest on the Score tab.

##### What to expect

The window is Enter notes — SpeakTab composer. Piano starts at Pitch letter. Tab once reaches Pitch octave, and Ctrl+Alt+U reaches Duration. F11 announces the next note position without moving focus. It reports the measure, beat, selected pitch, written value, what Enter will do and whether Advance is on. Other instruments show the relevant pitch, string or sound selector. You will choose the first note before adding it in Step 4.

##### If something is wrong

* To continue a project, use these commands:
* Ctrl+O: Open the saved .speaktabscore project.
* Ctrl+E: Resume note entry. Read Notes entered in this window before adding to unfinished work.

Ctrl+Shift+T: Open Time signature and key signature from any Composer page if you need to change the starting signatures later. Preview the change and apply it with Ctrl+Shift+Enter.

#### Step 2 of 7: Choose where the first note belongs

##### What to do

* Choose the instrument when creating the score. In Enter notes, Ctrl+M focuses Measure and Ctrl+Alt+B focuses Beat when you need a different starting place. Enter on either field returns to the note selector. Piano puts C4 or higher on the upper staff and lower pitches on the lower staff. Advance after entering each note or chord is checked by default; leave it checked for successive notes. F11 checks the current place before Enter.

##### What to expect

Measure 2, beat 3 places the onset on the third beat of the second bar. Duration determines where the next onset will fall.

##### If something is wrong

Press F11 to check your place. Ctrl+M changes Measure and Ctrl+Alt+B changes Beat. If each Enter stays at the same beat, check Advance after entering each note or chord under Show additional note options.

#### Step 3 of 7: Choose a pitch and its length

##### What to do

On Piano, choose Pitch letter and Pitch octave for the note. Press Ctrl+Alt+U to focus Duration, choose its written value, then Tab back to Pitch letter. For a sharp or flat, open Show additional note options to reach Pitch accidental. Other pitched instruments show Pitch letter, Pitch accidental and Pitch octave. Ctrl+E inside Enter notes offers an optional Piano note or chord text box, where you can type C4 quarter or F#4 half. Name each typed value or choose Duration separately.

##### What to expect

In 4/4 a half note lasts two beats. A quarter lasts one beat, and a whole note lasts four.

##### If something is wrong

Changing a field prepares the note. Enter from the Piano selector, another instrument's pitch control, or the optional Piano text box adds it. Space on Add note to score (Enter) is another route. The note goes directly to Score unless Review before adding to score is checked.

#### Step 4 of 7: Enter the note and continue

##### What to do

* On Piano, choose Pitch letter, Pitch octave and written Duration, then press Enter. Focus stays at Pitch letter. The result announces what was added and the next measure and beat. Choose the next pitch and its Duration, then press Enter again. Other instruments use Enter from a pitch control or Space on Add note to score (Enter). In the optional Piano note or chord box, Enter adds the complete typed note or chord.

##### What to expect

* Notes entered in this window marks a direct note In score. With Advance on in 4/4, a quarter at beat 1 puts the next note at beat 2; a whole at beat 1 puts it at the next measure, beat 1. Press F11 to repeat the next place.

##### If something is wrong

* If a choice list is open, Enter chooses its highlighted value; press Enter again to add the note. Otherwise one Enter adds it. If Notes entered in this window says Waiting, press F11 to check whether Review before adding to score is on. If it is, use Preview change and Ctrl+Shift+Enter; otherwise complete the tied or grouped entry. Ctrl+Alt+Z removes the last entry.

#### Step 5 of 7: Keep or change the entry position

##### What to do

Advance after entering each note or chord is checked by default. Leave it on to move by the written Duration. To keep the same position, Tab to Show additional note options, press Space, then Tab to Advance and press Space to clear it. Ctrl+M focuses Measure and Ctrl+Alt+B focuses Beat for a deliberate jump. Piano Staff override is under Show additional note options.

##### What to expect

The next position follows the full entered duration, including a note crossing a barline.

##### If something is wrong

To sound several pitches of equal length together, collect them as a chord. Give overlapping lines with different lengths separate rhythm-line numbers.

#### Step 6 of 7: Read and play the added notes

##### What to do

* While Enter notes is still open, press Ctrl+Alt+G to focus Applied score reading. Right and Left Arrow move between written positions; Up and Down Arrow move among simultaneous notes or staves. Ctrl+Page Down or Ctrl+Page Up moves one measure, even through an empty measure. Ctrl+P plays the applied score. Press Ctrl+E to return to the note selector. For the full Reader, press Ctrl+Alt+Enter; Ctrl+2 focuses Notes and chords there. To review a future group before adding it, check Review before adding to score first, then use Preview change and Ctrl+Shift+Enter to apply the reviewed group.

##### What to expect

* Applied score reading shows all notes already on Score and refreshes after an addition. It announces empty measures. Reading does not move the next note's entry position; Enter on the reading list repeats the selected item without adding. Ctrl+Alt+R reads applied music as text. A complete tied or tuplet group adds together when valid; an incomplete linked group remains Waiting.

##### If something is wrong

F11 reports the next entry position while keeping the reading list focused. Ctrl+E returns to the note selector; F11 there checks before adding. Ctrl+Alt+Z in Enter notes removes the last entered note or chord, including a Waiting entry. In optional review mode, Discard proposal leaves the score as it was.

#### Step 7 of 7: Save and return later

##### What to do

* Press Ctrl+S in Enter notes or Composer and save the .speaktabscore project.

Later, use these commands to continue unfinished entry:

* Ctrl+O: Open the .speaktabscore project.
* Ctrl+E: Resume note entry.

##### What to expect

The project retains applied music, any waiting notes, settings and unfinished wording. Ctrl+2 returns to the Reader while Composer remains open.

Alt+W in the Reader returns to that same composition without opening New score.

##### If something is wrong

For a shareable score, finish any intended Waiting notes and choose File > Save as (Alt+F, then X), then MusicXML score in Save as type.

### Choose positions, note lengths and chords

An onset tells you when a note starts. Its duration tells you how long it sounds. A chord gives several pitches the same onset and duration. Use an empty passage to try the choices that interest you.

#### Step 1 of 9: Choose the measure and beat

##### What to do

* Press Ctrl+E to open Enter notes. Ctrl+M focuses Measure; enter 2 and press Enter to return to the note selector. Ctrl+Alt+B focuses Beat; enter 1 and press Enter. Press F11 to confirm measure 2, beat 1 before adding.

##### What to expect

The next note will start at the opening of measure 2. Advance moves onward after entry when checked.

##### If something is wrong

Choose notes and rhythm on Enter music and Add notes or rest on Score both open Enter notes. To change an event that is already on the score, select it on Score and activate Edit selected event, which opens Edit musical event.

#### Step 2 of 9: Choose the length

##### What to do

In Enter notes, press Ctrl+Alt+B, enter beat 2 and press Enter. Choose C in Pitch letter and 4 in Pitch octave. Press Ctrl+Alt+U, choose half in Duration and Tab back to Pitch letter. Press F11 to check beat 2 and half, then press Enter once to add C4. Choose Duration again whenever the next note has a different written value.

##### What to expect

It occupies beats 2 and 3. With Advance on the following note begins on beat 4. In 6/8 the numbered positions are eighth notes.

##### If something is wrong

For ordinary durations leave Use a tuplet unchecked. Choose Duration separately from the starting Beat.

#### Step 3 of 9: Build notes that sound together

##### What to do

* On Piano, press Ctrl+Alt+U and choose quarter in Duration. Tab back to Pitch letter. Choose C in Pitch letter and 4 in Pitch octave, then press Ctrl+Alt+A to collect C4 without moving. Select E and press Ctrl+Alt+A; select G and press Ctrl+Alt+A. Press Enter once for the complete chord. Other pitched parts use Add this pitch to chord for each tone, then Enter once. For an optional typed route, press Ctrl+E inside Enter notes, type C4 E4 G4 quarter, then Enter once.

##### What to expect

* C4, E4 and G4 form one chord. Each Ctrl+Alt+A collects a tone without moving. Enter adds the complete quarter-note chord and advances once; F11 reports the next place.

##### If something is wrong

Ctrl+Alt+Z removes a chord added in error. Enter successive melody notes separately. If using the optional typed route, correct Piano note or chord before pressing Enter.

#### Step 4 of 9: Write a chord name

##### What to do

In Enter notes, Tab to Show additional note options and press Space, then Tab to Chord symbol and type a label such as Am. Supply the played note, chord or rest at that position and press Enter.

##### What to expect

The symbol appears above that event. You choose the pitches and voicing that should sound.

##### If something is wrong

If you intended three Piano pitches to sound, collect them with Ctrl+Alt+A and press Enter once, or use the optional typed Piano note or chord box. Leave Chord symbol empty when no printed label is needed.

#### Step 5 of 9: Use automatic piano staff or override it

##### What to do

In Enter notes choose Piano. New notes C4 or higher use the upper staff; pitches below C4 use the lower staff. For an exception, Tab to Show additional note options and press Space, then Tab to Staff and choose Upper piano staff or Lower piano staff. Return to Automatic from pitch for ordinary entry.

##### What to expect

Staff 1 is upper and staff 2 is lower. A staff override changes notation, not sounding pitch. Imported MusicXML notes keep their written staff when edited.

##### If something is wrong

* With Automatic from pitch, a Piano chord containing both C4 and G3 sounds together and is written across the two staves. Choose Staff override only when you deliberately want all pitches written on one staff. To change the clef, use Part settings on Score.

#### Step 6 of 9: Leave the rhythm line at normal entry

##### What to do

Leave Rhythm line at its default of 1 for a single melody. For a second rhythm on the same staff, Tab to Show additional note options and press Space to check it. Tab to Rhythm line and choose 2. Set Measure and Beat to the start of that second line.

##### What to expect

A whole C can sustain in line 1 while four quarters move in line 2. Upper and lower piano staves each have their own line 1.

##### If something is wrong

If notes overlap unexpectedly, check their part, staff, onset and line before applying.

#### Step 7 of 9: Use tuplets only when needed

##### What to do

Press Ctrl+E, show additional note options, then check Use a tuplet with Space. For eighth-note triplets choose eighth in Duration, 3 in Actual notes and 2 in Normal notes. Enter each of the three notes.

##### What to expect

Three eighth notes fill the time of two ordinary eighth notes. Advance follows the adjusted durations.

##### If something is wrong

Clear Use a tuplet before returning to ordinary notes. Turning it on alone creates no notes.

#### Step 8 of 9: Use decimal lengths and alternative duration words

##### What to do

* Describe music to add or change is the Composer text box for typed musical instructions. Press Escape to close Enter notes while keeping unfinished work. Ctrl+D focuses Describe music to add or change in Composer. It does not add a note or change its length. Type “C4 for 1.5 beats” in an empty 4/4 measure and press Ctrl+Enter to preview. You can try “C4 dotted quarter note” in a separate preview. Apply only after checking the review with Ctrl+Shift+Enter.

##### What to expect

Both spellings give one and a half beats. “beat 2.5” places an onset halfway through beat 2. “for 2.5 beats” gives a length. Appendix E lists the durations, abbreviations, British terms and quick entry.

##### If something is wrong

Discard the first preview before testing a different spelling at the same position. If the timing grid cannot represent a value, use a supported spelling or a simpler duration.

#### Step 9 of 9: Choose a documented named chord

##### What to do

* Press Ctrl+D in Composer to focus Describe music. For Piano, try “C4 major chord quarter”. For a particular inversion use “E4 plus G4 plus C5 quarter”. In a separate standard Guitar part, try “Am(add9) chord quarter”. Press Ctrl+Enter and read the resulting pitches or strings.

##### What to expect

A named chord supplies played notes. A slash bass specifies the bass pitch. Appendix E lists the 45 named guitar shapes and all piano chord qualities.

##### If something is wrong

With a guitar capo, request the physical shape explicitly, as in “G chord shape quarter”. For a different tuning or voicing enter the exact string-fret pairs.

### Write piano music on upper and lower staves

A Piano part has an upper and a lower staff. Both start at measure 1, beat 1, and each remembers its next open place. Finish both hands of a measure before moving on if you want to work one measure at a time. After four upper-hand quarter notes, the upper hand is ready for measure 2, but the lower hand is still ready for measure 1. Switching hands takes you to the lower hand in measure 1 automatically; you do not have to move back. Ctrl+M chooses a different measure only when you want one, and F11 checks your place.

#### Step 1 of 17: Start a Piano score

##### What to do

* Press Ctrl+Shift+N. Choose Piano in Parts. Tab through Time signature: beats per measure, Time signature: beat unit, and Key signature. Leave 4/4 and no sharps or flats for this example. Tab to Create score and press Space.

##### What to expect

The new Piano score has upper and lower staves, four measures in 4/4, and no sharps or flats. These signatures begin in measure 1.

##### If something is wrong

To continue a saved project, press Ctrl+O and open its .speaktabscore file from wherever you saved it. Ctrl+Shift+T opens Time signature and key signature from any Composer page to change the starting signatures later; preview and apply the change.

#### Step 2 of 17: Open the note selector

##### What to do

Press Ctrl+E. Pitch letter has focus. Press F11 to hear your measure, beat, selected pitch, written Duration and what Enter will do. Focus stays at Pitch letter. Wait until Step 4 to add the first note.

##### What to expect

You are at measure 1, beat 1. Tab once from Pitch letter reaches Pitch octave. Ctrl+Alt+U reaches Duration. Advance is on, so each note moves its staff by its written value.

##### If something is wrong

F11 is your place check. Ctrl+M focuses Measure, and Ctrl+Alt+B focuses Beat for a deliberate change. Enter from either field returns to the selector without adding.

#### Step 3 of 17: Choose a quarter note

##### What to do

Leave Pitch octave at 4. Press Ctrl+Alt+U, choose quarter in Duration, then Tab back to Pitch letter.

##### What to expect

The next selected note will be a quarter note. No note is added until you press Enter from Pitch letter.

##### If something is wrong

If Pitch octave is not 4, Tab once from Pitch letter to change it, then press Ctrl+Alt+U and choose quarter. Tab returns to Pitch letter. F11 checks the chosen pitch and value.

#### Step 4 of 17: Enter C4

##### What to do

Choose C in Pitch letter and press Enter once.

##### What to expect

C4 quarter is added to the upper staff. The alert says the next place is measure 1, beat 2. Focus stays at Pitch letter.

##### If something is wrong

If the Pitch letter choices are open, Enter chooses C first; press Enter again to add it. Otherwise one Enter adds it. Ctrl+Alt+Z removes the last note; F11 repeats the next place.

#### Step 5 of 17: Enter D4

##### What to do

Choose D in Pitch letter and press Enter once.

##### What to expect

D4 quarter is added. The alert says the next place is measure 1, beat 3.

##### If something is wrong

Ctrl+Alt+Z removes the last note; F11 repeats the next place.

#### Step 6 of 17: Enter E4

##### What to do

Choose E in Pitch letter and press Enter once.

##### What to expect

E4 quarter is added. The alert says the next place is measure 1, beat 4.

##### If something is wrong

Ctrl+Alt+Z removes the last note; F11 repeats the next place.

#### Step 7 of 17: Enter G4

##### What to do

Choose G in Pitch letter and press Enter once.

##### What to expect

G4 quarter finishes the upper hand in measure 1. The alert names measure 2, beat 1 as the place for its next upper-hand note. You have not entered any music in measure 2 yet. The lower hand of measure 1 is still empty.

##### If something is wrong

Ctrl+Alt+Z removes G4. F11 checks the upper-staff place before you switch hands.

#### Step 8 of 17: Enter C3 under the first measure

##### What to do

Without changing Measure, Tab once to Pitch octave and choose 3. Press Ctrl+Alt+U, choose whole, then Tab back to Pitch letter. Choose C and press Enter once.

##### What to expect

Choosing octave 3 says, 'Lower hand ready: measure 1, beat 1.' Enter adds C3 whole to the same measure as the four upper-hand notes. Both hands are now ready for measure 2. No measure change was needed.

##### If something is wrong

F11 announces the lower-staff measure and beat without moving focus from Pitch letter. Ctrl+Alt+Z removes a wrong C3.

#### Step 9 of 17: Enter D4 in measure 2

##### What to do

Tab once to Pitch octave and choose 4. Press Ctrl+Alt+U, choose quarter, then Tab back to Pitch letter. Choose D and press Enter once.

##### What to expect

Choosing octave 4 says, 'Upper hand ready: measure 2, beat 1.' This is your first note in measure 2. Enter adds D4 quarter there, then announces upper measure 2, beat 2.

##### If something is wrong

F11 checks the upper-staff place. Ctrl+Alt+Z removes the last note.

#### Step 10 of 17: Enter E4

##### What to do

Choose E in Pitch letter and press Enter once.

##### What to expect

E4 quarter is added in measure 2. The alert says the next place is measure 2, beat 3.

##### If something is wrong

Ctrl+Alt+Z removes the last note; F11 repeats the next place.

#### Step 11 of 17: Enter F4

##### What to do

Choose F in Pitch letter and press Enter once.

##### What to expect

F4 quarter is added. The alert says the next place is measure 2, beat 4.

##### If something is wrong

Ctrl+Alt+Z removes the last note; F11 repeats the next place.

#### Step 12 of 17: Enter G4

##### What to do

Choose G in Pitch letter and press Enter once.

##### What to expect

G4 quarter finishes the upper hand in measure 2. Its next open place is measure 3, beat 1. The lower hand of measure 2 is still empty; switching to it keeps you in measure 2.

##### If something is wrong

Ctrl+Alt+Z removes the last note; F11 repeats the upper-staff place.

#### Step 13 of 17: Enter G3 under the second measure

##### What to do

Without changing Measure, Tab once to Pitch octave and choose 3. Press Ctrl+Alt+U, choose whole, then Tab back to Pitch letter. G is already selected; press Enter once.

##### What to expect

The lower hand is ready at measure 2, beat 1 automatically. G3 whole goes under the four upper-hand notes of measure 2. Both hands are then ready for measure 3. C3 and G3 are separate whole notes in separate measures.

##### If something is wrong

If F11 does not say lower staff, measure 2, beat 1 and whole before you add G3, check the octave, Duration and Measure. Ctrl+Alt+Z removes a wrong G3.

#### Step 14 of 17: Skip a hand or return to a measure later

##### What to do

Try this on a separate Piano score. At Pitch letter, press Ctrl+M, type 3 and press Enter. Press F11: upper staff, measure 3, beat 1. Set octave 4 and quarter, then add C and D with one Enter each. F11 now says upper measure 3, beat 3. Change Pitch octave to 3. SpeakTab says, 'Lower hand ready: measure 3, beat 1.' Set whole, press F11, then add C with Enter.

Later, while the lower staff is selected, press Ctrl+M, type 1 and press Enter. F11 checks lower measure 1, beat 1. For a later beat, use Ctrl+Alt+B to set it before Enter. Choose the missing pitch and Duration, then press Enter. To resume upper measure 3, beat 3, change octave to 4, press Ctrl+M, type 3 and press Enter, then Ctrl+Alt+B, type 3 and press Enter. Press F11 before adding.

##### What to expect

Measures 1 and 2 stayed blank while you worked in measure 3. Switching hands kept the lower note in measure 3, beat 1. Returning later writes only the lower note you choose in measure 1. The other blank places stay blank.

##### If something is wrong

F11 announces the staff, measure, beat and written value without moving focus from Pitch letter. Press Enter once to add the selected note. Ctrl+Alt+Z removes only the last note you added.

#### Step 15 of 17: Type individual notes instead

##### What to do

Start a fresh Piano score with Ctrl+Shift+N. Press Ctrl+E to open Enter notes, then Ctrl+E again inside that window to focus Piano note or chord. Type one value and press Enter after each: C4 quarter; D4 quarter; E4 quarter; G4 quarter; C3 whole; D4 quarter; E4 quarter; F4 quarter; G4 quarter; G3 whole.

##### What to expect

This is a separate way to enter the same two measures. Each typed value names its written length. After each Enter, the alert gives the next place; F11 repeats it if needed.

##### If something is wrong

C3 whole and G3 whole need separate Enter presses. Joining them with + makes a chord. Typed C3 goes to the lower staff when Staff is Automatic from pitch. If F11 reports the upper staff for C3, open Show additional note options and return Staff to Automatic from pitch before pressing Enter. Ctrl+Alt+Z removes the last entered note.

#### Step 16 of 17: Describe the passage locally instead

##### What to do

Start another fresh Piano score with Ctrl+Shift+N. Stay in the main Composer; Ctrl+D focuses Describe music to add or change and does not open Enter notes. Type these four lines:

```text
measure 1 beat 1 right hand C4 D4 E4 G4 quarter notes
measure 1 beat 1 left hand C3 whole note
measure 2 beat 1 right hand D4 E4 F4 G4 quarter notes
measure 2 beat 1 left hand G3 whole note
```

* Press Ctrl+Enter to preview, read Review changes, then press Ctrl+Shift+Enter to apply.

##### What to expect

The review shows four right-hand quarters and one left-hand whole in each measure. The description is processed locally. C4 qn also means one C4 quarter note at the selected Entry measure and beat; separate bare lines do not automatically advance.

##### If something is wrong

* Give each independent line an explicit measure and beat, or use one phrase such as C4 D4 quarter notes for successive notes. Discard a wrong preview and correct the words. Optional ChatGPT (Alt+I) runs only when you choose it.

#### Step 17 of 17: Save, read and play

##### What to do

Press Ctrl+S in Composer or Enter notes to save the project. While still entering notes, press Ctrl+Alt+G for Applied score reading. Right Arrow reads the next written position; Up or Down Arrow moves between the upper and lower notes at the same place; Ctrl+Page Down moves to the next measure, including an empty one; Ctrl+P plays. Ctrl+E returns to the note selector. For the full Reader, press Ctrl+Alt+Enter and then Ctrl+2 for Notes and chords.

##### What to expect

You can read and play all notes already added to Score without a preview after each note. Reading does not change where the next note will be entered. Enter on the reading list repeats the selected event without adding a note.

##### If something is wrong

Waiting notes are unfinished and do not appear in Applied score reading yet. Press F11 to check the next entry position, then Ctrl+E to return to the selector. If you opened Reader, close it with Alt+F4 to return to Composer.

### Write guitar notes and chords

A guitar pitch can often be played in more than one place. To preserve the fingering, enter strings and frets. Set tuning and capo before trying a chord or playing technique.

#### Step 1 of 8: Choose guitar settings

##### What to do

* Press Ctrl+Shift+N, choose Guitar and activate Create score. On Enter music select Guitar in Entry part.
* Press Ctrl+Tab until Score is selected, press Ctrl+K, type Part settings, press Down Arrow, then Enter. Check the tuning and capo. If they are correct, press Escape.
* If you change them, Tab to Preview change and press Space; in Review changes press Ctrl+Shift+Enter to apply.

##### What to expect

In standard tuning the strings from 1 to 6 are E4, B3, G3, D3, A2 and E2. Capo 0 means no capo.

##### If something is wrong

To work on a saved project press Ctrl+O and select its .speaktabscore file. Check the six open pitches before relying on a fret number.

#### Step 2 of 8: Enter a single string

##### What to do

Press Ctrl+E. Choose the guitar Part, Measure, Beat and Duration. Guitar uses one staff automatically. In Choose notes by select Guitar string and fret. Choose the string and fret, then press Enter from that selector to add the note directly.

##### What to expect

The added note retains the fingering. Fret 0 means open. With Advance on, the next position follows the duration.

##### If something is wrong

If Enter uses a pitch letter instead, change Choose notes by back to Guitar string and fret.

#### Step 3 of 8: Build a guitar chord

##### What to do

* In Enter notes, choose a string and fret. Tab to Add chosen string and fret and press Space for each string that sounds at this position. Review the fingerings in the Chord notes text field and select one Duration. Tab to Add note to score (Enter) and press Space once.

##### What to expect

The strings form one chord at one position. Only its final Enter advances the position.

##### If something is wrong

If one string appears twice, remove the unwanted fingering before entering the chord.

#### Step 4 of 8: Read and play the guitar passage

##### What to do

* Press Ctrl+S in Enter notes to save the project, then Ctrl+Alt+Enter to open the applied score in Reader. There, Ctrl+2 focuses Notes and chords, Tab reads the selected beat and Ctrl+P plays. For a future optional review, check Review before adding to score, then use Preview change and Ctrl+Shift+Enter.

##### What to expect

The guitar passage can be read and played in Reader. Close Reader with Alt+F4 when you are ready to edit the project again.

##### If something is wrong

* Ctrl+Alt+Z in Enter notes removes the last direct addition. If Review before adding to score was checked, Discard proposal keeps the applied score unchanged. Ctrl+E resumes unfinished note entry.

#### Step 5 of 8: Use a pattern when appropriate

##### What to do

* Close Reader with Alt+F4 to return to Composer. On Score, press Ctrl+K, type Guitar or ukulele pattern, press Down Arrow, then Enter. Choose the guitar part and empty measures. Set Length of each pattern step, Played strings and frets and Pattern for one complete measure. Preview, then press Ctrl+Shift+Enter if it fits.

##### What to expect

The proposal lists the attacks, rests and fingerings the pattern will add over the selected range.

##### If something is wrong

For extra space use Measure tools on Score to insert empty measures first. Applying a pattern over occupied music is rejected.

#### Step 6 of 8: Type string pairs and repeated strums

##### What to do

* On Enter music choose Guitar. In an empty 4/4 measure type “measure 1 beat 1 downstroke 6-3, 5-2, 4-0, 3-0, 2-3, 1-3 for two and a half beats then upstroke repeat chord for one and a half beats”. Press Ctrl+Enter.

##### What to expect

The same six-string G chord has a downstroke at beat 1 and an upstroke at beat 3.5. Appendix E has a two-bar example with five attacks.

##### If something is wrong

Give the first chord’s pitches or fingerings in the same description. A repeated chord reattacks. A tie continues one attack.

#### Step 7 of 8: Enter natural and artificial harmonics

##### What to do

* Try “string 1 fret 0 natural harmonic touch fret 12 for 1.5 beats” on standard guitar. In another empty measure try “string 1 fret 3 artificial harmonic touch fret 15 for 1.5 beats”. Press Ctrl+Enter to compare. For named controls press Ctrl+K, type Add guitar harmonic, press Down Arrow, then Enter.

##### What to expect

The natural harmonic sounds E5. The artificial harmonic sounds G5. Both examples touch twelve frets above the base note.

##### If something is wrong

Supply type, base fret and touching fret. Check the calculated sounding pitch in Preview harmonic before applying. A quoted direction alone supplies words.

#### Step 8 of 8: Link a hammer on pull off or slide

##### What to do

* Try “string 1 fret 3 for 0.5 beats then hammer on to fret 5 for 0.5 beats”. To reverse it, start at fret 5 and use “pull off to fret 3”. For a slide use “slide up to fret 5” from fret 3. Press Ctrl+Enter.

##### What to expect

Each example has two timed notes on one string. The connection belongs to the second note. A slide changes pitch gradually in practice playback.

##### If something is wrong

* For fields, use Ctrl+E, show additional note options and Tab to Connection from preceding guitar note. Check for adjacent ordinary notes on the same string, staff and rhythm line.

### Write vocal notes and lyrics

A Voice part holds sounding pitches and lyrics aligned to those pitches. Start with a short melody, then give each note its word or syllable.

#### Step 1 of 5: Choose a vocal part

##### What to do

* Press Ctrl+Shift+N, choose Solo voice or a voice-and-accompaniment template in Parts and activate Create score.

Press Ctrl+E and choose the singer in Part. Voice uses one staff automatically.

##### What to expect

The singer appears as a separate instrument part. Rhythm line 1 is suitable for an ordinary melody.

##### If something is wrong

Use Part to choose the singer. Changing the rhythm-line number selects another rhythm on the same staff.

#### Step 2 of 5: Enter the melody

##### What to do

* Set Measure, Beat, pitch and Duration in Enter notes. Check Advance for a succession of notes. Enter from a pitch control adds each note to Score. Press Ctrl+Alt+Enter to open the applied score in Reader; there, Ctrl+2 focuses Notes and chords and Ctrl+P plays. Optional Review before adding to score uses Preview change and Ctrl+Shift+Enter.

##### What to expect

* Reader lists each applied note’s position, pitch and length. Close Reader with Alt+F4 to return to Composer for editing.

##### If something is wrong

* To hear the applied melody, press Ctrl+Alt+Enter in Enter notes to open Reader. Ctrl+Alt+Z in Enter notes removes the newest direct pitch. In optional review mode, Hear proposed score auditions the waiting group before Apply.

#### Step 3 of 5: Attach words to a note

##### What to do

Close Reader with Alt+F4 to return to Composer. On Score, Tab to Applied score reading and select the note. Press Ctrl+L. Choose Verse, enter the Word or syllable and set Syllable within word.

Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply.

##### What to expect

The word belongs to the selected note and verse. Begin, middle and end can divide a word across several notes.

##### If something is wrong

An empty word removes that verse’s text at this note. Check the pitch and verse in the review before applying.

#### Step 4 of 5: Keep and export the work

##### What to do

* Press Ctrl+S to save the project. To share the applied music, choose File > Save as (Alt+F, then X), select MusicXML score in Save as type and choose a filename.

##### What to expect

MusicXML contains the applied notes and lyrics. Local vocal playback uses a wordless sound.

##### If something is wrong

Keep the .speaktabscore file to resume unfinished entry. Complete or apply any Waiting notes before exporting if they belong in the shared score.

#### Step 5 of 5: Give a singer lyrics and expressive dynamics

##### What to do

In Describe music to add or change on Enter music, try a four-beat Voice phrase. Give C4, D4, E4 and G4 one quarter note each, with “Sing”, “a”, “new” and “song” as their lyric words. Use p, mp, mf and sfz respectively. Appendix E gives the exact lines. Press Ctrl+Enter.

##### What to expect

The notes keep four separate words and their dynamics.

##### If something is wrong

For a typed lyric use a straight-quoted word, as in C4 quarter dynamic piano lyric "Sing". For a gradual change across notes use Expression over passage on Score.

### Write several instrument parts

Use separate parts when instruments play together. A piano can use two staves within one part. Start each additional instrument at the time where its own music enters.

#### Step 1 of 4: Choose or add parts

##### What to do

* Press Ctrl+Shift+N and choose a combined template, then activate Create score.
* To add a part to an existing score, press Ctrl+K, type Add part, press Down Arrow, then Enter. Choose the instrument and a distinct name, preview and press Ctrl+Shift+Enter.

##### What to expect

The new instrument appears in the Part lists. All instruments share the score’s measure numbers.

##### If something is wrong

If you need another instrument, add a part. Another rhythm line still belongs to its existing instrument.

#### Step 2 of 4: Enter one instrument line

##### What to do

* Press Ctrl+E. Choose the first instrument in Part and set Measure, Beat and each event's Duration. Choose Staff for a multi-staff part if needed. Enter each pitch with Enter.

##### What to expect

Next note position identifies the part, staff and place where entry will continue.

##### If something is wrong

Check Advance if a sequence keeps returning to one beat. The next position describes this part only.

#### Step 3 of 4: Return to the start for another part

##### What to do

In Enter notes, Tab to Part and choose the next instrument. Set Measure and Beat explicitly to where it joins, then enter its line.

##### What to expect

The instruments can enter at the same time, or the second can enter later.

##### If something is wrong

Check Part and Staff before the first note. Changing parts does not copy any earlier music.

#### Step 4 of 4: Read and play the ensemble

##### What to do

The direct notes are already on Score. In Enter notes, press Ctrl+Alt+Enter to open the applied score in Reader. There, Ctrl+2 focuses Notes and chords and Ctrl+P plays. Close Reader with Alt+F4 to return to Composer. On Score choose All parts or one named Playback part and set First playback measure and Last playback measure; Ctrl+P plays and Escape stops Composer playback. For a future group review, check Review before adding to score before entry, then use Preview change and Ctrl+Shift+Enter.

##### What to expect

The listening choice affects what you hear. Export MusicXML still includes all applied parts.

##### If something is wrong

* Use Ctrl+S to keep the project. Select an incorrect event on Score and activate Edit selected event to correct it.

Ctrl+Shift+P is Stop in the Reader.

### Correct music, save work and export MusicXML

First check whether the note is marked Waiting in Enter notes or In score. The correction route depends on where the note is.

#### Step 1 of 6: Correct the newest entry

##### What to do

* Press Ctrl+E for Enter notes. Press Ctrl+Alt+Z from any control to remove the last entered note or chord. At the restored position, choose the correct pitch or length and press Enter from a pitch control.

##### What to expect

* In default direct mode, the corrected note appears on Score immediately. If Review before adding to score is checked, it waits for Preview change and Ctrl+Shift+Enter.

##### If something is wrong

* Close entry keeps any Waiting notes and Ctrl+E resumes them.

Ctrl+S saves unfinished entry if you need to stop.

#### Step 2 of 6: Correct applied music

##### What to do

* On Score, choose the applied event in Applied score reading. To change it, Tab to Edit selected event, press Space, change its fields in Edit musical event and activate Preview change. To remove the whole event, use Delete selected event. In Review changes, check the position and press Ctrl+Shift+Enter to apply.

##### What to expect

The review identifies the event being replaced or deleted. Editing one unwanted pitch within a chord preserves its other pitches.

##### If something is wrong

* Discard proposal cancels the preview. Outside a text field:

Ctrl+Z: Undo an applied edit.

* Ctrl+Y: Redo it.

#### Step 3 of 6: Save work at any stage

##### What to do

Press Ctrl+S in Composer or Enter notes and select a project filename if asked.

##### What to expect

The .speaktabscore file stores applied music, any waiting notes, the current entry position, unfinished typing and any pending review.

##### If something is wrong

To make a MusicXML copy for another program, finish intended Waiting notes and choose File > Save as (Alt+F, then X), then MusicXML score.

#### Step 4 of 6: Return to the project

##### What to do

Press Ctrl+O in Composer and select the saved .speaktabscore file.

Ctrl+E resumes note selection. Enter music retains unfinished descriptions and Review changes retains a saved pending proposal.

##### What to expect

You can return to the stage where you left the piece.

##### If something is wrong

* For outside partwise MusicXML, use the Reader first:

* Ctrl+O: Open the partwise MusicXML file.

* Ctrl+Alt+E: Inspect the import and choose Open editable copy.

#### Step 5 of 6: Export an XML score

##### What to do

* Direct selector notes are already applied. Finish any intended Waiting notes, then choose File > Save as (Alt+F, then X), select MusicXML score in Save as type and save the file.

For playback data, choose File > Save as (Alt+F, then X) and MIDI playback in Save as type, or use File > Export music files (Alt+F, then 7).

Ctrl+Alt+R reads the applied music as text for comparison.

##### What to expect

MusicXML carries the supported written notes, lyrics and markings. MIDI carries playback pitches and timing.

##### If something is wrong

If export warns about unfinished work, choose No, complete the review and export again. Keep the editable project.

#### Step 6 of 6: Inspect a score copy

##### What to do

In Composer, press Ctrl+Alt+Enter to open the applied score in Reader. There, press Ctrl+T to select a part, Ctrl+2 to focus the music, then Tab to read the selected position. Close Reader with Alt+F4 to return to Composer. For a Guitar Pro copy, choose File > Save as (Alt+F, then X), select Guitar Pro score in Save as type and save.

##### What to expect

* The applied score opens in a separate Reader window. Guitar Pro export also writes a MusicXML master and reports differences.

##### If something is wrong

* After another Composer edit, press Ctrl+Alt+Enter again for an updated Reader copy.

### Use rhythm and expression options

Select the technique your passage needs. Independent rhythms, tuplets, ties, expression and changes of measure each solve a different musical problem.

#### Step 1 of 7: Write two rhythms on one staff

##### What to do

In Ctrl+E note entry, activate Show additional note options and choose Rhythm line 1 for the first rhythm. For a second rhythm choose line 2 and reset Measure and Beat to its own start.

##### What to expect

A whole-note C4 on line 1 can sound under four quarter notes on line 2 of the same staff.

##### If something is wrong

For ordinary two-hand piano music, upper and lower notes choose their staves by pitch. Each staff can use rhythm line 1.

#### Step 2 of 7: Use or turn off tuplets

##### What to do

In Enter notes show the additional options and check Use a tuplet. For a triplet set Actual notes to 3, Normal notes to 2 and choose the written Duration. Enter each note of the group.

##### What to expect

Three entered notes occupy the time of two of the same written value.

##### If something is wrong

Clear Use a tuplet before entering ordinary notes. With Advance checked the position follows the adjusted duration.

#### Step 3 of 7: Continue one pitch with a tie

##### What to do

For Piano, type the first pitch followed by tie in Piano note or chord, such as “C4 tie”, then press Enter. Enter the continuation on the same staff and rhythm line at the same spelled pitch. For other pitched instruments, Chord notes can contain simultaneous pitches on separate lines.

##### What to expect

The two written notes sound as one held attack, even across a barline.

##### If something is wrong

If the tie is incomplete, check the next pitch and, for fretted music, its string. For a connected phrase with different pitches use a slur.

#### Step 4 of 7: Change expression through a passage

##### What to do

* On Score, press Ctrl+K, type Expression over passage, press Down Arrow, then Enter. Choose the effect, part, staff and start and end measures and beats. Preview and press Ctrl+Shift+Enter.

##### What to expect

A crescendo changes loudness across a range, a piano pedal sustains notes, and a slur connects the selected phrase.

##### If something is wrong

Apply the notes before setting the passage. Check the dynamic endpoints for a crescendo and the rhythm line for a slur.

#### Step 5 of 7: Arrange measures

##### What to do

On Score, press Ctrl+K, type Measure tools, press Down Arrow, then Enter. Choose an operation, enter its range and destination or interval, then preview and press Ctrl+Shift+Enter.

##### What to expect

Insert and Delete change shared measures. Copy and Transpose can target a chosen part. Set measure directions or signature changes written instructions or meter.

##### If something is wrong

* Read the affected measures and parts in the review. Ctrl+Z outside a text field undoes the applied operation.

#### Step 6 of 7: Choose point dynamics articulations and written instructions

##### What to do

* On Enter music try “C4 quarter staccato mf” or “C4 half wide vibrato”, then Ctrl+Enter.

In Ctrl+E, show additional note options and Tab to Dynamic, Articulation or Vibrato. For a written instruction type C4 half direction "dolce e cantabile".

##### What to expect

The applied note can carry a dynamic, an articulation and written words. Slight and wide vibrato produce approximated pitch movement. Appendix E lists available point dynamics and passage controls.

##### If something is wrong

For a crescendo, diminuendo, pedal or slur across notes, use Expression over passage on Score. A quoted instruction such as “breathe” stays as text.

#### Step 7 of 7: Read and answer an optional ChatGPT question

##### What to do

* When Interpret with ChatGPT asks for clarification, F6: Read the conversation.

F5: Focus Your reply to ChatGPT. Type the answer and press Enter.

* Shift+Enter inserts a new line.
* F4: Connect ChatGPT or load its models.
* Ctrl+Alt+M: Select a model.

##### What to expect

The answer stays with the request. Any proposed music still requires Review changes and Ctrl+Shift+Enter.

##### If something is wrong

* If no question is pending, F5 goes to the description.
* Ctrl+S keeps the conversation with the project. Tab to Start a new composition request for a separate request.

### Choose parts, staves, lyrics and score information

Choose one part from a score, then read its supplied staff, lyrics and score information. A piano part can contain two staves without becoming two separate parts.

#### Step 1 of 4: Choose the musical part

##### What to do

Open a score that has several instruments or voices. Choose the part you want from the opening list.

* Ctrl+T: Change the musical part later while the original score is open.

##### What to expect

The Reader opens the chosen part. A saved Text reading resumes the part saved with it; the original score remains available for another part.

##### If something is wrong

Escape keeps the earlier reading or part. A one-part score opens directly.

#### Step 2 of 4: Choose and follow a piano staff

##### What to do

Choose the piano part. If the Piano staff menu is hidden:

* Alt+S, then R, then S: Enable Show staff and voice labels under Settings > Reading, then apply.
* Ctrl+F1: Choose the upper piano staff.
* Ctrl+F2: Choose the lower piano staff.
* Ctrl+Alt+Page Down: Move to the next written note or rest on the selected staff.
* Ctrl+Alt+Page Up: Move to the previous written note or rest on the selected staff.
* Alt+N, then D, then A: Read the selected staff in this measure.

##### What to expect

These selected-staff commands find the next supplied note attack or written rest on that staff, skipping events found only on the other staff. At the beginning or end, your place stays put.

##### If something is wrong

* Alt+N, then D, then C: Choose from other staff labels supplied by the score.
* Ctrl+2: Return focus to Notes and chords.

#### Step 3 of 4: Inspect lyrics and full context

##### What to do

* Alt+Shift+L: Read printed lyrics at the selected beat.

Tab from Notes and chords: Read full Beat attributes for the selected position.

* Ctrl+1: Read the retained source text or score summary.

##### What to expect

A short music-list cue may have a longer lyric in Beat attributes. The score determines which words and marks are available.

##### If something is wrong

If the selected beat has no lyric, try a sung note in the vocal part.

* Ctrl+2: Return to the music.

#### Step 4 of 4: Read score information

##### What to do

* Ctrl+Shift+I: Open Score information.
* Ctrl+4: Open Tuning for a fretted part if you want to enter a missing tuning note.

##### What to expect

Written key, time signature, tuning and capo appear when supplied. Entered tuning affects text-tab practice playback; for a structured fretted score, it remains a labelled note.

##### If something is wrong

Escape: Cancel an unconfirmed tuning entry.

* Ctrl+S: Save as Text to retain an entered tuning.
* Ctrl+Shift+D: Find the next written dynamic.
* Ctrl+Alt+D: Find the previous written dynamic.

### Bookmarks, practice notes and Markdown exchange

A bookmark returns you to a position. A practice reminder records what you want to do there. Both can belong to the same beat, and deleting one leaves the other available.

#### Step 1 of 4: Mark a place

##### What to do

Select a position and press Ctrl+B.

Move away and press Ctrl+Shift+J for the most recent bookmark.

Alt+Shift+K opens the list of saved bookmarks.

##### What to expect

The Reader returns to the bookmarked part and position.

##### If something is wrong

To remove only a bookmark, select it in the list, Tab to Delete selected bookmark, press Space and confirm Yes.

#### Step 2 of 4: Write a practice comment

##### What to do

At the beat press Ctrl+Shift+Y. Type a reminder, Tab to Save note and press Space.

##### What to expect

The reminder is available next time you open this score and part on this computer. The original music file keeps its original contents.

##### If something is wrong

Escape cancels an edit. To remove the reminder, clear the field and choose Save note. A saved Text reading carries a snapshot if you want to take it elsewhere.

#### Step 3 of 4: Review and navigate comments

##### What to do

Press Alt+R, then R to read the selected reminder.

Alt+R, then I lists saved reminders and their locations.

* In that text window Ctrl+A then Ctrl+C copies the list.
* Ctrl+Alt+1 through Ctrl+Alt+9 jump to reminders 1 through 9.

Ctrl+Alt+0 jumps to number 10.

##### What to expect

On first use the read command chooses a reminder at or before the selected position, or the first reminder if needed. Reading it again leaves your score position unchanged.

##### If something is wrong

If a numbered jump has no entry, open the list and check which reminders exist for this part.

#### Step 4 of 4: Add practice notes from Markdown

##### What to do

Markdown is optional when you want to write several practice reminders in a text editor and bring them back to the score. For a reading you simply want to resume, save Text instead.

* Ctrl+S: Open Save file; choose Markdown in Save as type, then save the .md copy where you want it.

In the exported .md file, keep the actual measure, beat and position lines unchanged. Here is one note block; the ellipsis stands for the description already exported:

```markdown
## M1

### B1: ...

<!-- speaktab-position: 0 -->

<!-- speaktab-note:start -->

Practise this beat slowly.

<!-- speaktab-note:end -->
```

Replace only the reminder sentence between the start and end markers, then save the .md file.

Keep the same unchanged score and part open in SpeakTab.

* Alt+R, then 0: Choose the edited .md file.

Read Practice notes to import, then activate Import practice notes.

##### What to expect

New comments attach to matching positions. Existing comments, bookmarks and music stay in place. The original score is unchanged.

##### If something is wrong

A changed score or different part is rejected. Open the exact score version and part used for the Markdown export, then try again.

### Saved songs, reference files and textual Braille

Ctrl+O reopens saved Text readings from wherever you saved them. A reference file can be a score, tab, chord sheet or lyric sheet. Written ChatGPT and the live teacher can compare it with your open reading. Textual Braille exports the reading's words.

#### Step 1 of 3: Resume a saved song

##### What to do

* Ctrl+O: Open the saved Text (.txt) reading from wherever you saved it.
* Alt+Shift+O: Reopen the saved Text reading linked to the current score and part, when one exists.

##### What to expect

The saved part and practice state reopen together. The original score remains separate.

##### If something is wrong

The Text reading can open without its original score. Use Ctrl+O to open the original when you need another part or the full notation.

#### Step 2 of 3: Add a reference file

##### What to do

A score, tab, chord sheet or lyric sheet can supply information missing from your main reading.

* Alt+F, then L: Open Manage reference file and choose Add reference file.
* Ctrl+Alt+F: Open Add reference file directly.

Open the file you want to compare.

##### What to expect

SpeakTab keeps the reference beside the open reading for written ChatGPT or the live teacher. It does not replace the main score, align their measures or change its notes. Check key, capo, tuning, part and section order before relying on a difference.

##### If something is wrong

In Manage reference file, choose Remove reference to detach it; neither file is deleted.

* Ctrl+S: Save the reading as Text to remember the reference or its removal.

#### Step 3 of 3: Export the reading's words as textual Braille

##### What to do

* Ctrl+S: Open Save file.

In Save as type, choose contracted or uncontracted textual Braille. Choose a folder and .brf filename, then save.

##### What to expect

The BRF contains the reading's words in the chosen Braille grade. For experimental music notation from MusicXML, use a separate command:

* Alt+F, then 7: Open Export music files and choose Braille music from MusicXML.

##### If something is wrong

Open the .brf as already-translated Braille on your device. To change the grade, save another copy using the other textual Braille type.

### Instrument sounds, playback settings and practice drums

Try a different sound for existing notes, then try standalone practice drums. The first changes what the score sounds like. The second starts a separate backing rhythm.

#### Step 1 of 4: Choose how the written notes sound

##### What to do

* Press Alt+S, then P, then S. Choose Instrument sound for this reading and activate Apply. Automatic follows the score’s instrument. For the sound bank, press Alt+S, then P, then R. Automatic uses the included Airfont when available. Built-in sounds enables the acoustic-guitar choices under Alt+S, then P, then B.

##### What to expect

Ctrl+P plays the existing notes with the selected sound. Enhanced acoustic guitar adds a room effect to compatible guitar playback.

##### If something is wrong

* Ctrl+Shift+P stops playback.

If an instrument seems missing, choose the appropriate part with Ctrl+T and check the music before changing sounds.

#### Step 2 of 4: Adjust playback settings

##### What to do

* For this reading’s speed, tempo or guitar sound use Alt+S, then P, then S. For defaults for future readings use Alt+S, then P, then D. Tab through the controls, enter values or select with the arrows, then activate Apply or Save defaults.

##### What to expect

The settings affect practice playback. Ctrl+Shift+F8 reports the current music speed without changing it.

##### If something is wrong

Escape cancels unconfirmed changes. If only spoken answers are too fast, adjust the speech setting for the voice you are using.

#### Step 3 of 4: Start practice drums

##### What to do

* Press Alt+R, then D for Practice drums. Choose the rhythm and tempo, Tab to Start / apply and press Space.

##### What to expect

A backing rhythm plays, even when no song is open.

##### If something is wrong

* Tab to Stop and press Space, or use Alt+R, then J in the Reader to stop the drums.

#### Step 4 of 4: Read percussion or write a percussion part

##### What to do

* Open a percussion score and choose a part if needed:
* Ctrl+O: Open the score.
* Ctrl+T: Select its drum part.
* Ctrl+2 and Tab let you inspect a supplied hit.

To write new percussion, press Ctrl+Shift+N and choose Drum kit or unpitched percussion, or Timpani.

##### What to expect

Imported kit notes use supplied sound names. An authored kit uses named hits. Timpani uses pitches. The standalone backing pattern creates no score events.

##### If something is wrong

If an imported name or sticking is unclear, consult Score information with Ctrl+Shift+I and compare the original.

### Set up the AI teacher, voice replies and lesson memory

The live AI teacher needs its own provider key and microphone. Choose a voice and decide what context to share before starting a spoken lesson.

#### Step 1 of 4: Set up the key, voice and microphone

##### What to do

* Press Ctrl+Shift+K for AI teacher voice and key setup. Enter your teacher key in the masked field. Choose whether to remember it, then choose a voice, microphone and speech speed.
* Tab to Save and press Space, or press Ctrl+Alt+K in setup.

##### What to expect

A remembered key belongs to this Windows account. With Remember clear the key lasts for the session. Saving setup leaves the microphone idle. The provider may charge for use.

##### If something is wrong

* Escape cancels. Ctrl+Alt+O: Open setup at the key.
* Ctrl+Alt+V: Open setup at the voice. The written ChatGPT account connection uses separate settings.

#### Step 2 of 4: Choose lesson context

##### What to do

* Open the piece. Ctrl+Alt+F adds an optional lesson reference.
* To set learning preferences, press Alt+S, then A, then T. Choose whether to remember lesson conversation for each piece locally and activate Save.

##### What to expect

The profile and reference can provide lesson context. With memory on, recognized conversation can be retained locally with the piece.

##### If something is wrong

If the reference belongs to another piece, replace it. Save keeps the profile. Spoken onboarding is a separate live-session choice.

#### Step 3 of 4: Start and stop deliberately

##### What to do

* F8: Begin a configured AI teacher lesson.
* Ctrl+Alt+I: Read teacher status.

F9: End the lesson and stop its microphone.

##### What to expect

Status reports whether the teacher is active. Its conversation can continue while the score is open.

##### If something is wrong

* F12 silences or resumes automatic note, beat and measure announcements during playback; music and the teacher continue.
* Ctrl+Alt+L controls the separate local command listener.

#### Step 4 of 4: Control teacher speech

##### What to do

* Press Ctrl+Alt+V to select a teacher voice.
* Ctrl+Alt+Up: Increase its supported speech rate.
* Ctrl+Alt+Down: Decrease its supported speech rate.

Ctrl+Alt+T tests the output without starting the microphone.

##### What to expect

These choices affect spoken replies. Music playback speed stays as set in Playback. A voice test may use provider credits.

##### If something is wrong

* If you hear a second voice reading written answers, check Settings > ChatGPT, Claude and Gemini (Alt+S, then C).

Ctrl+Alt+O reopens teacher setup to check the selected devices.

### Convert complete PDFs with ChatGPT and check the result

Use this lesson to check the completeness of a score recovered from a PDF. A file can open successfully even when its printed source contains passages the conversion missed.

#### Step 1 of 4: Prepare the full source

##### What to do

* Choose File > Open (Ctrl+O or Alt+F, then O) and open the original PDF.

In Read or repair PDF with AI, choose a repair route:

Alt+A: Repair inside SpeakTab.

* Alt+W: Prepare website prompts. The default request covers the whole score. For a narrower request, name the pages, part or measures in What the AI should repair inside SpeakTab, or Score repair request in the website window.

##### What to expect

The request asks for readable parts, staves, notes, rests, lyrics, markings and directions throughout the selected range.

##### If something is wrong

* If you have the edition in MusicXML or Guitar Pro, open it directly with Ctrl+O and compare it with the printed source.

#### Step 2 of 4: Choose in-app or prepared website repair

##### What to do

Review the selected source and range before starting. In-app, press F5 to send the file for repair. For website prompts, choose Copy request and open website, attach the PDF and send there.

From the Reader, Ctrl+Shift+R also opens the prepared website prompts.

##### What to expect

The request aims to recover the written music as a MusicXML score. If suitable, a checked Guitar Pro copy may also be available.

##### If something is wrong

If in-app work is slow, activate Cancel repair to keep received passages. To use the website, copy the prepared request, attach the PDF and send it there.

#### Step 3 of 4: Review the returned reading

##### What to do

* Open the returned score with Ctrl+O.
* Use Ctrl+T to select each part.
* Ctrl+2 focuses the notes.
* Left and Right Arrow move by written position, Ctrl+Page Up and Ctrl+Page Down by measure, and Tab reads Beat attributes.

##### What to expect

* You can check the opening and ending measures, rests, written words and independent lines. Ctrl+3 reads the beat in your preferred style.

##### If something is wrong

Compare any missing or doubtful measures with the PDF. For a true chord or lyric chart the Text option may fit better than note recovery.

#### Step 4 of 4: Keep progress and return to the score

##### What to do

* In repair, choose Continue unfinished repair for more passages, Rebuild saved reading to reconstruct locally, or Repair flagged passages for unresolved groups. From the Reader, Alt+F, then 9, then 1 opens saved PDF repair.

##### What to expect

* F8: Focus a concern.
* Ctrl+Enter: Send discussion.
* F7: Read replies.
* Ctrl+Shift+Enter: Request a corrected score. Open repaired score in reader lets you inspect the saved result.

##### If something is wrong

* Ctrl+2 returns to the Reader while work continues.
* Alt+Tab returns. Cancel preserves received work. Use the coverage report to identify the range requiring another attempt.

### Help, updates, reports and safe exit

Choose local help when a control is unfamiliar. A problem report lets you describe a reproducible issue in your own words.

#### Step 1 of 4: Choose the right reference

##### What to do

* Press F1 for the focused control.
* Ctrl+Shift+U opens User guide and its Open full Word manual button.

Ctrl+Shift+H opens Guided tutorials and its Checked practice exercises.

* Ctrl+Alt+P: Find a command.
* Alt+H, then K: Open Keyboard commands.

##### What to expect

Each opens the relevant help window. In Guided tutorials you can read one activity or the whole lesson. Read displayed text starts local speech when selected.

##### If something is wrong

* Stop audio interrupts tutorial speech. Escape closes the reference and Ctrl+2 focuses the music.

#### Step 2 of 4: Prepare a useful report

##### What to do

* Press Ctrl+Shift+B. Describe what you did, what you expected and what happened. Tab to Save problem report and press Space.

##### What to expect

Problem report status confirms where the local report was saved. Saving leaves it available to inspect.

##### If something is wrong

Before choosing to share it, review any paths or score information and include only what is needed to explain the problem.

#### Step 3 of 4: Check an update

##### What to do

In version 1.0.68 or later press Alt+H, then E for Check for updates. Review the installed and offered versions. The updater prompts about open work before installing.

##### What to expect

The updater reports whether a newer public Windows release is available. If you choose to install one, it downloads the complete Windows package and verifies it before installation.

##### If something is wrong

For 1.0.67 or earlier, download the complete Windows ZIP from the SpeakTab website, extract it into a new folder and run SpeakTab.exe there. Leave existing music and reading folders in place. Alt+S, then S, then F selects the saved-readings folder again.

#### Step 4 of 4: Keep the appropriate working file

##### What to do

* Press Ctrl+S in the Reader for a saved reading or in Composer for its editable project.

Once saved, press Alt+F4 to close the active window.

##### What to expect

A Reader Text file keeps the part and practice state. A Composer project keeps applied music and unfinished entry.

##### If something is wrong

Reopen the relevant file to resume. Keep the editable project when you send a separate exported MusicXML copy to another musician.

### Search written score collections

Find notation (Ctrl+Shift+F) searches written score collections for MusicXML, MuseScore or PDF editions. Results may not include the part you need.

Open the file, then use Ctrl+T to inspect its available parts.

For a file you already have, use Ctrl+O.

#### Step 1 of 4: Open the score search

**What to do**

In the Reader press Ctrl+Shift+F, or choose File > Find tabs or notation; import web music > Find notation (Alt+F, then 8, then Q). Enter a composer or artist, title and instrument when known. Choose a Source such as MuseScore or an OpenScore collection.

**What to expect**

The selected source determines whether Search on website opens your browser or Search collection lists files. Instrument keywords narrow website listings but do not verify a score's parts.

**If something is wrong**

Escape closes the search. Open a score you already have with Ctrl+O.

#### Step 2 of 4: Choose a website score

**What to do**

For MuseScore or another website source, choose Search on website. Check the score edition and whether it offers a file you can download. Save an offered MusicXML, MuseScore or PDF file, then choose Open downloaded file or return to the Reader and press Ctrl+O.

**What to expect**

A website search does not import music by itself. The downloaded file opens through the Reader; a PDF opens its conversion choices.

**If something is wrong**

If the site offers only playback or protected viewing, look for an edition with a permitted file download.

#### Step 3 of 4: Choose a collection file

**What to do**

For OpenScore, choose a collection and Search collection. Select a piece, choose its actual file in File to download, then activate Download and open.

**What to expect**

SpeakTab saves the selected file and opens it in the Reader. A full score and a PDF of one printed part can contain different music.

**If something is wrong**

Try fewer search words or use Browse selected source to inspect the available files.

#### Step 4 of 4: Read the part you need

**What to do**

Press Ctrl+T to choose an available instrument or singer in an original multipart score.

Read the score with these commands:

Ctrl+2: Focus its positions.

Ctrl+Page Down: Move to the next measure.

Ctrl+Page Up: Move to the previous measure.

**What to expect**

The Reader describes the selected part. Ctrl+1 identifies the source and parts.

**If something is wrong**

If the part is absent or a converted PDF seems incomplete, compare the file with its source and choose another edition.

### Enter and edit composer lyrics

Enter a lyric at the note where the syllable starts. Later you can add another verse or change an individual word while keeping the rhythm.

#### Step 1 of 5: Enter a word with its note

##### What to do

* In the Voice part press Ctrl+E. Choose the note, starting position and duration. Tab to Lyric word or syllable, type the word, keep verse 1 and select single for a complete word. Press Enter from a note-entry control.

##### What to expect

In direct mode, the note and word join Score together; in optional review mode, they wait together. The lyric field clears for the next note. A chord takes the word once.

##### If something is wrong

Leave the lyric field empty for instrumental notes and rests. If a rest is rejected, clear its word or choose the intended pitched note.

#### Step 2 of 5: Split a word across notes

##### What to do

* In Enter notes, put one syllable on each note. Tab to Word or syllable type and choose begin for the first syllable, middle for an interior one and end for the last. For “Hello”, try “Hel” then “lo”.

##### What to expect

MusicXML preserves the syllable sequence so a notation reader can show that the notes share one word.

##### If something is wrong

Finish the note’s pitch, position and duration before pressing Enter. Changing the syllable type alone keeps the note in preparation.

#### Step 3 of 5: Hold one syllable over later notes

##### What to do

* On the first note of a held syllable, Tab to This lyric continues over following notes and press Space to check it. Enter the following pitches with their lyric fields empty.

##### What to expect

The lyric receives an extender. Each pitch still has its own attack and duration. The checkbox clears after entering the note.

##### If something is wrong

A tie sustains the same pitch. For a held syllable across different notes use the extender and enter each intended note separately.

#### Step 4 of 5: Add another verse or correct applied words

##### What to do

* Finish any linked Waiting notes or apply notes held by optional Review before adding to score. On Score select the note in Applied score reading and press Ctrl+L. Choose the verse, word or syllable, syllable type and any extender.
* Preview and press Ctrl+Shift+Enter.

##### What to expect

The chosen verse changes at that note. Other verses and pitches remain available.

##### If something is wrong

* Empty text removes the selected verse’s word there. Discard cancels the preview and Ctrl+Z outside a text field undoes an applied edit.

#### Step 5 of 5: Save unfinished lyrics and export

##### What to do

* Press Ctrl+S to save the project.
* Press Ctrl+O and select its .speaktabscore file to resume it.
* Ctrl+E restores unfinished selection entry. To share the applied music, choose File > Save as (Alt+F, then X) and MusicXML score in Save as type.

##### What to expect

The project keeps drafts. MusicXML contains applied verses and syllable information. Playback uses a wordless sound, so read the notes to check the text.

##### If something is wrong

If export warns of unfinished notes, complete a linked group or apply a group held by Review before adding to score.

### Compose for violin and harp

A violin has one staff. A harp can use upper and lower staves, and a pedal harp can carry diagrams. Apply the notes before attaching bowing, fingering or pedal settings to them.

#### Step 1 of 6: Create the parts

##### What to do

* Press Ctrl+Shift+N. Choose Violin, Harp or a template combining the instruments in Parts. Tab to Create score and press Space. To extend an existing score, use Add part on Score.

##### What to expect

The named parts appear separately. A harp part offers upper and lower staves.

##### If something is wrong

Use distinct names for multiple violin or harp parts. Save the current project before starting another.

#### Step 2 of 6: Write violin notes or both harp staves

##### What to do

Press Ctrl+E. Choose Part, Measure, Beat and each note's Duration; for Harp, also choose Staff. Enter from a pitch control adds each ordinary sounding pitch directly to Score. For a lower harp line, choose Lower harp staff and reset the starting position. Press Ctrl+Alt+Enter to check both staves in Reader; Ctrl+2 focuses Notes and chords and Ctrl+P plays. Optional Review before adding to score uses Preview change and Ctrl+Shift+Enter.

##### What to expect

The two harp lines can start together. Upper and lower identify staves. Each can use rhythm line 1 for ordinary writing.

##### If something is wrong

Check the octave explicitly. C4 means middle C. Add this pitch to chord collects pitches that share an onset and duration.

#### Step 3 of 6: Add violin bowing and fingering

##### What to do

* Close Reader with Alt+F4 to return to Composer. Select an applied violin event on Score. Press Ctrl+K, type String or harp markings, press Down Arrow, then Enter. Choose Bow direction. For a chord, use Pitch to mark in this note or chord before assigning a finger and string. Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply.

##### What to expect

The bow mark applies once to the event. Each marked pitch keeps its individual finger and string. Violin strings 1–4 are E, A, D and G.

##### If something is wrong

Finger 0 means an open string. To omit fingering choose Unspecified. Check physical playability on the instrument.

#### Step 4 of 6: Write harp pedal settings

##### What to do

Select an applied harp note, activate String or harp markings and check Write a seven-pedal setting at this position. Set D, C, B, E, F, G and A in that order. Enter −1 for flat, 0 for natural or 1 for sharp. Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply.

##### What to expect

The score records a seven-pedal diagram at that event. D, C and B are the left-foot pedals. E, F, G and A are the right-foot pedals.

##### If something is wrong

The diagram leaves written notes at their entered pitches. For lever harp use a written direction. A piano sustain pedal is a separate expression.

#### Step 5 of 6: Add playing directions and expression

##### What to do

On an applied note, reopen String or harp markings. Select Optional written playing direction or edit Written direction. Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply. For a slur or crescendo use Expression over passage on Score.

##### What to expect

Bow marks, fingering and harp pedal diagrams export as structured markings. A written playing direction exports as words.

##### If something is wrong

A preset replaces the existing direction in that field, so read it before applying. For a glissando you want to hear, enter the intended pitches.

#### Step 6 of 6: Save and inspect the instrument score

##### What to do

* Save with Ctrl+S while in Composer. Use File > Save as (Alt+F, then X) with MusicXML score in Save as type for the written score. Press Ctrl+Alt+Enter in Composer to open Reader.

Use Ctrl+T there to choose the instrument.

##### What to expect

The exported score contains the applied staves and markings. The practice sound follows the chosen instrument and entered pitches.

##### If something is wrong

Keep the project for revision. Reopen the Reader window after an edit and compare the affected note or diagram.

### Write SATB or barbershop vocal parts

A quartet template gives each singer a separate part. Write the notes first, then give each line its own words or copy a verse where the singers’ rhythms match.

#### Step 1 of 5: Choose the vocal template

##### What to do

Press Ctrl+Shift+N. Choose SATB choir or Barbershop quartet in Parts, then activate Create score. Choose an accompanied variant if you also want a piano part.

##### What to expect

SATB creates Soprano, Alto, Tenor and Bass. Barbershop creates Tenor, Lead, Baritone and Bass. Each starts on its own staff.

##### If something is wrong

If you need a singer, select that named Part. Rhythm-line numbers are for independent rhythms within a staff.

#### Step 2 of 5: Enter each singer at the intended octave

##### What to do

Press Ctrl+E and select the first singer in Part. Set the starting measure and beat, then enter sounding pitches and durations. Choose the next singer and reset Measure and Beat to where that part begins.

##### What to expect

The parts can sing different rhythms at the same time. Pitch C4 means middle C in every part.

##### If something is wrong

A change of clef preserves the entered octave. Check Part settings if a line is written in an unexpected clef.

#### Step 3 of 5: Enter common or independent words

##### What to do

* Type one lyric word or syllable for the selected singer before entering its note. Keep verse 1 for the first verse. Enter from a pitch control adds each note and its lyric directly to Score. On Score press Ctrl+L on an applied note to edit its words; the lyric edit opens Review changes, where Ctrl+Shift+Enter applies it.

##### What to expect

The singers can share text or place syllables differently. A second verse is another lyric line for the same part.

##### If something is wrong

If words landed on the wrong singer, select that note and part on Score and use Ctrl+L to correct it.

#### Step 4 of 5: Optionally copy words to aligned notes

##### What to do

* Apply the source lyric and destination notes. On Score Tab to Copy lyrics to aligned voices and press Space. Choose the source singer, destination and verse. Leave Replace existing words clear unless replacement is intended. Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply.

##### What to expect

A destination note on rhythm line 1 receives a syllable when measure, beat and duration match. The review identifies matches and skipped notes.

##### If something is wrong

* Enter words individually where rhythms differ. If existing words were replaced in error, use Ctrl+Z outside a text field.

#### Step 5 of 5: Save the vocal arrangement

##### What to do

* Press Ctrl+S. For a MusicXML copy, choose File > Save as (Alt+F, then X), then MusicXML score in Save as type.
* To inspect the result, press Ctrl+Alt+Enter in Composer to open Reader, then choose each singer with Ctrl+T.

##### What to expect

MusicXML carries the four named parts and their words. The practice preview uses wordless vocal sounds.

##### If something is wrong

For a condensed or engraved score, keep the editable project and inspect the exported parts in the notation software you plan to use.

### Compose for four string ukulele

High-G and low-G ukuleles have the same string names but a different octave on string 4. Set the tuning before entering a fingering or choosing a picking pattern.

#### Step 1 of 5: Choose the ukulele template

##### What to do

* Press Ctrl+Shift+N and select Ukulele, Voice and ukulele, or Ukulele and piano in Parts. Tab to Create score and press Space.

##### What to expect

A Ukulele part starts with four strings. Its default high-G tuning, string 1 first, is A4, E4, C4 and G4.

##### If something is wrong

To add ukulele without starting a new piece, use Add part on Score in the current project.

#### Step 2 of 5: Choose high G or low G explicitly

##### What to do

* Use Ctrl+Tab to reach Enter music and select the ukulele in Entry part. On Score, press Ctrl+K, type Part settings, press Down Arrow, then Enter. Choose High G or Low G in Ukulele tuning preset, or enter four custom pitches. Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply.

##### What to expect

String 4 sounds G4 for high G and G3 for low G. With high G, string 4 sounds higher than string 3.

##### If something is wrong

Read all four pitches and the capo setting before applying. If you change tuning after entering notes, their existing fingerings must still agree.

#### Step 3 of 5: Enter pitches or actual strings and frets

##### What to do

Press Ctrl+E, choose Ukulele and set the starting position. In Choose notes by select Pitch letter and octave or Ukulele string and fret. Set Duration. Enter from a pitch or string selector adds an ordinary note directly to Score; F11 announces your position without moving focus from the selector. For a chord, collect each chosen string and fret, then use Enter from a selector or Space on Add note to score (Enter) to add the chord. Press Ctrl+Alt+Enter to open the applied score in Reader; there, Ctrl+2 focuses Notes and chords and Ctrl+P plays. Optional Review before adding to score uses Preview change and Ctrl+Shift+Enter.

##### What to expect

The entry keeps the actual sounds and fingerings. Two strings playing the same pitch remain distinct when both fingerings are specified.

##### If something is wrong

For tablature, supply a string and fret for each pitch. To add a word, type it in Lyric word or syllable before entering its note.

#### Step 4 of 5: Optionally fill empty measures with a pattern

##### What to do

Close Reader with Alt+F4 to return to Composer. On Score open Guitar or ukulele pattern with Tab and Space. Choose the ukulele and an empty range. For eight eighth notes in 4/4, try “4 3 2 1 4 3 2 1” with an appropriate four-string voicing. Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply.

##### What to expect

Each number selects the string played in that slot. The review shows the actual notes before the pattern is written.

##### If something is wrong

If the target is occupied, select empty measures or insert measures first with Measure tools. Add lyrics on notes separately.

#### Step 5 of 5: Save and export the ukulele score

##### What to do

* Press Ctrl+S for the project. For an applied MusicXML copy, choose File > Save as (Alt+F, then X) and MusicXML score in Save as type.
* To compare a supplied ukulele MusicXML example, press Ctrl+Alt+Enter to open Reader, then Ctrl+O to open the example. Close Reader with Alt+F4 to return to Composer before editing its matching project. In Composer, press Ctrl+O and select the .speaktabscore file. Choose File > Save as (Alt+F, then X) with Editable SpeakTab project in Save as type to make a working copy.

##### What to expect

The ukulele export uses sounding octaves. Comparing the high-G and low-G samples lets you hear the different fourth string.

##### If something is wrong

Keep the project alongside the export and check the written tuning and pitches before sharing.

### Try the free original practice scores

The Samples folder supplies short pieces in several instrument combinations. Open MusicXML to read a piece. Open its matching SpeakTab project when you want to change it.

#### Step 1 of 5: Choose an instrument for reading or composing

##### What to do

* Press Ctrl+Shift+F. In notation lookup, Tab to Source guide – which is useful for what and press Space. Read the instrument guide for the Reader and Composer, then press Escape to return to lookup.

##### What to expect

You can compare supported instruments and templates before choosing a sample. Vocal quartets have separate singer parts.

##### If something is wrong

* After you open a score, press Ctrl+1 to read its source summary.

Press Ctrl+T to inspect the available instrument and vocal parts.

#### Step 2 of 5: Read a sample as supplied

##### What to do

In notation lookup activate Try included practice samples with Tab and Space. Open a .musicxml file from Samples. You can also use Ctrl+O in the Reader and open it directly from Samples.

##### What to expect

The score opens with supplied notes and rhythms. The examples cover solo instruments, accompanied voice, quartets, drum kit and timpani.

##### If something is wrong

If Samples is missing, extract the complete SpeakTab Windows ZIP or download the published sample bundle.

#### Step 3 of 5: Inspect each supplied part

##### What to do

* Press Ctrl+T and select a supplied part.
* Press Ctrl+2 for the music, use the arrows to choose a position and Tab for Beat attributes.
* On a sung note Alt+Shift+L reads the lyric.

##### What to expect

The quartet examples offer four named singers. The piano and harp examples include two staves.

##### If something is wrong

Ctrl+2 returns from an explanation. A silent or instrumental passage may have no lyric to read.

#### Step 4 of 5: Edit the sample in the composer

##### What to do

In Composer press Ctrl+O, or choose File > Open with Alt+F, then O. From Samples choose the matching .speaktabscore file. Choose File > Save as (Alt+F, then X) with Editable SpeakTab project in Save as type to make a working copy before editing.

##### What to expect

The project contains editable notes, markings and parts. Direct notes apply on Enter. For a proposed edit, Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply. Use File > Save as (Alt+F, then X) with MusicXML score in Save as type for a shareable score.

##### If something is wrong

For other supported partwise MusicXML, use these commands in the Reader:

Ctrl+O: Open the partwise MusicXML file.

Ctrl+Alt+E: Check the import review and choose Open editable copy.

#### Step 5 of 5: Understand the matching PDFs

##### What to do

Save and return with separate commands:

* Ctrl+S: Save your project.
* Alt+Tab: Return to the Reader.
* Use Ctrl+O to open the sample’s PDF or its MusicXML.

##### What to expect

The PDF is a printed version of the same music. The MusicXML supplies a direct reading of the notes and gives you a reference for a conversion.

##### If something is wrong

If a PDF conversion omits part of a measure, compare it with the supplied MusicXML. The sample licence explains how the examples may be used or changed.

### Compose for viola cello or string quartet

Choose an individual viola or cello part, or work with all four instruments in a string quartet. Use sounding octaves and apply notes before attaching bow or finger marks.

#### Step 1 of 5: Choose a part or quartet

##### What to do

* Press Ctrl+Shift+N, choose Viola, Cello or String quartet, then Tab to Create score and press Space. In an existing project use Add part on Score and apply the preview.

##### What to expect

Viola starts in alto clef and cello in bass. String quartet creates Violin 1, Violin 2, Viola and Cello.

##### If something is wrong

Save the current project if needed before starting another. A new quartet contains empty parts ready for your music.

#### Step 2 of 5: Enter sounding notes and choose clefs

##### What to do

* Choose Entry part on Enter music. If the part needs another clef, use Part settings on Score, choose the clef and apply its preview. Press Ctrl+E and choose notes at their sounding pitches. Enter from a pitch control, or Space on Add note to score (Enter), adds each ordinary note directly to Score. Press Ctrl+Alt+Enter to inspect the applied score in Reader; Ctrl+2 focuses Notes and chords and Ctrl+P plays. Optional Review before adding to score uses Preview change and Ctrl+Shift+Enter.

##### What to expect

Changing clef changes written placement. C4 still means middle C. A cello can use a part-wide tenor clef if desired.

##### If something is wrong

Check the part, staff, octave and next-position message before adding a direct note. A part-wide clef setting uses Preview change and Apply and affects more than the selected measure.

#### Step 3 of 5: Write bow finger or string markings

##### What to do

* Close Reader with Alt+F4 to return to Composer. On Score select the applied event in Applied score reading. Press Ctrl+K, type String or harp markings, press Down Arrow, then Enter and choose Bow direction. For each pitch in a chord, choose Pitch to mark in this note or chord before setting its finger and string. Tab to Preview change and press Space, then press Ctrl+Shift+Enter to apply.

##### What to expect

The bow mark belongs to the event. Each marked pitch carries its own finger and string. Viola strings 1–4 are A4, D4, G3, C3. Cello uses A3, D3, G2, C2.

##### If something is wrong

For an open string use finger 0. Use Unspecified to omit a fingering. A written direction such as “pizzicato” leaves physical technique to the player.

#### Step 4 of 5: Use expression and save a working project

##### What to do

* On Score activate Expression over passage for a slur, crescendo or diminuendo. Choose the part and range. Tab to Preview change and press Space; in Review changes press Ctrl+Shift+Enter to apply.
* For one note’s vibrato, use Ctrl+E, Show additional note options, Vibrato, then choose slight or wide.
* Ctrl+S saves the project.

##### What to expect

The applied expression is available for export. A note with explicit vibrato has approximated pitch movement in playback.

##### If something is wrong

* A quoted direction alone supplies written words. Discard an incorrect preview or press Ctrl+Z outside a text field after Apply. File > Save as (Alt+F, then X) with MusicXML score in Save as type writes applied music.

#### Step 5 of 5: Read or edit the supplied examples

##### What to do

* Save the project. Press Ctrl+Alt+Enter to open Reader, then Ctrl+O to open the supplied viola, cello or quartet MusicXML.
* Choose a part with Ctrl+T.
* To edit its matching SpeakTab project, close Reader with Alt+F4 to return to Composer. Press Ctrl+O and select its .speaktabscore file.

##### What to expect

* The supplied score can be read as it stands. File > Save as (Alt+F, then X) with Editable SpeakTab project gives you a separate working copy of a supplied project.

##### If something is wrong

* To edit supported downloaded partwise MusicXML, open it in the Reader, press Ctrl+Alt+E, read the import review and choose Open editable copy. A PDF needs conversion first.

### Compose drum kit unpitched percussion or timpani

Kit instruments have named hits at written times. Timpani has sounding pitches. Choose the matching kind of part before entering the percussion line.

#### Step 1 of 6: Choose drum kit or timpani

##### What to do

Press Ctrl+Shift+N and choose Drum kit or unpitched percussion, Piano and drum kit, or Timpani. Activate Create score. Add part on Score also offers Percussion and Timpani.

##### What to expect

A kit part uses unpitched sound names and percussion clef. Timpani uses pitched notes and bass clef.

##### If something is wrong

Use separate parts for pitched and unpitched percussion. Changing an existing instrument checks its events before accepting the change.

#### Step 2 of 6: Choose the part and enter its sound or pitch

##### What to do

* Press Ctrl+E. Choose the percussion Part, starting Measure and Beat, and Duration. For a kit choose a Percussion sound such as Acoustic Snare and press Enter from that selector to add it directly. For Timpani enter a pitch such as D2 with its octave, then press Enter from the pitch selector to add it directly.

##### What to expect

The named hit or pitched note appears on Score in default direct mode. With Advance on, the next position follows its duration.

##### If something is wrong

The combined piano-and-kit template can begin with Piano selected. Check Part if Percussion sound is absent. Choose This is a rest for silence.

#### Step 3 of 6: Gather simultaneous kit hits

##### What to do

* Choose Bass Drum 1, Tab to Add this percussion sound to simultaneous hits and press Space. Add Closed Hi-Hat the same way. Choose one Duration and press Enter once.

##### What to expect

* The bass drum and hi-hat start together. Enter advances once for the complete group.

##### If something is wrong

* Remove a duplicate sound before adding the chord. Separate rhythm lines are needed only for independently overlapping durations. Skip this activity for pitched timpani.

#### Step 4 of 6: Read and play the entered passage

##### What to do

* In Enter notes, press Ctrl+Alt+Enter to open the applied score in Reader. There, Ctrl+2 focuses Notes and chords and Ctrl+P plays. For optional Review before adding to score, use Preview change and Ctrl+Shift+Enter.

##### What to expect

* Reader shows the named percussion events or sounding timpani notes as entered.

##### If something is wrong

* Press Ctrl+Alt+Z in Enter notes to remove an incorrect direct hit; discard an optional reviewed proposal if needed. For separately audible strokes in a roll or rudiment, enter the individual attacks.

#### Step 5 of 6: Save review and export

##### What to do

* Close Reader with Alt+F4 to return to Composer. Press Ctrl+S to save the editable project. Choose File > Save as (Alt+F, then X) and MusicXML score in Save as type.

##### What to expect

Applied kit hits retain individual sound assignments. Timpani retains its pitches and written durations.

##### If something is wrong

If some hits are missing, check for unfinished entry, apply the intended changes, and export again. Keep the editable project.

#### Step 6 of 6: Read an example or imported drum score

##### What to do

Open a supplied or other drum MusicXML in the Reader with Ctrl+O.

Use these commands to inspect a hit:

* Ctrl+T: Choose its part.
* Ctrl+2: Focus the music and move to a hit.

Tab: Read that hit's attributes.

* Ctrl+Shift+I: Open Score information.
* Ctrl+1: Read the source summary.

##### What to expect

The selected beat can report its sound, duration, tuplet ratio and articulation. The score report gives the supplied meter and any evidence for sticking. Ctrl+F11 distinguishes written from practice tempo.

##### If something is wrong

If no right- or left-hand marks are supplied, the reading cannot establish the sticking. A tuplet such as 5:4 does not change a written 4/4 meter. Compare doubtful hits with the original.

### Compose a four-string bass part

Write a one-bar bass line using its four open strings. The entry controls use sounding pitch even when the staff export writes bass one octave higher.

#### Step 1 of 5: Create the bass score

##### What to do

Press Ctrl+Shift+N, choose Bass (four-string instrument) in Parts and activate Create score. Bass and piano and Voice and bass create additional separate parts.

##### What to expect

The new bass instrument uses bass clef and four strings. A bass singer would be a Voice part.

##### If something is wrong

* Save the current project before starting another. Escape cancels the template chooser.

#### Step 2 of 5: Understand pitch and strings

##### What to do

* On Score, press Ctrl+K, type Part settings, press Down Arrow, then Enter. Check the open strings, string 1 first, and the capo. For this exercise use G2, D2, A1, E1 and capo 0. Press Escape if those settings are already present. If you changed them, Tab to Preview change and press Space; in Review changes press Ctrl+Shift+Enter to apply.

##### What to expect

The lowest sounding string is string 4, E1. Staff export writes it one octave higher with octave-down transposition. Tablature records its string and fret.

##### If something is wrong

Use four tuning pitches for the Bass template. Set tuning before entering fingerings.

#### Step 3 of 5: Enter the four open strings

##### What to do

* Press Ctrl+E, choose Bass in Part and Bass string and fret in Choose notes by. Set measure 1, beat 1, quarter duration and check Advance. Enter from the string or fret selector to add string 4 fret 0, then strings 3, 2 and 1 at fret 0, pressing once per note. F11 announces your position without moving focus from the selector.

##### What to expect

The four beats contain E1, A1, D2 and G2 in that order.

##### If something is wrong

* Read Notes entered in this window. Add chosen string and fret collects notes for a chord. To enter a bass line, press Enter from the string or fret control for each successive note.

#### Step 4 of 5: Read and play the bass

##### What to do

The direct notes are already on Score. Press Ctrl+Alt+Enter to open the applied score in Reader. There, Ctrl+2 focuses Notes and chords, Tab reads the selected beat's strings and frets, and Ctrl+P plays. For a future optional group review, check Review before adding to score before entry, then use Preview change and Ctrl+Shift+Enter.

##### What to expect

The applied line plays at its sounding octave with the bass practice sound.

##### If something is wrong

Ctrl+Alt+Z in Enter notes removes an incorrect direct note. Discard proposal applies only to optional review.

#### Step 5 of 5: Save and export

##### What to do

* Close Reader with Alt+F4 to return to Composer. Press Ctrl+S.
* To write tablature, activate Part settings on Score, check Write fretted instrument as tablature, preview and press Ctrl+Shift+Enter. Then choose File > Save as (Alt+F, then X) and MusicXML score in Save as type.

##### What to expect

The exported bass part retains its four-string tuning and supplied fingering. The project preserves unfinished work.

##### If something is wrong

If TAB export reports a missing string or fret, check every played note. Use explicit ordinary notes for a bass line you want to hear.

### Read and follow a score in Braille music

Ordinary Reader text reaches a connected Braille display through your screen reader without any SpeakTab or JAWS setup. Its keyboard emulation can send the normal Reader commands. The optional Braille music panel translates supported MusicXML into experimental music Braille.

#### Step 1 of 4: Open the Braille music panel

##### What to do

Open a supported MusicXML score and choose its piano part.

* Alt+Shift+B: Open the Braille music panel at the selected measure.

##### What to expect

The panel presents translated lines for the selected measure.

##### If something is wrong

The panel needs MusicXML. A measure with unsupported notation may give a translation warning.

#### Step 2 of 4: Read another measure

##### What to do

Read the translated line with your normal screen-reader or Braille display panning commands.

* Ctrl+Left: Show the previous measure in this panel.
* Ctrl+Right: Show the next measure in this panel.

Those measure commands apply to the optional panel. A connected display can send the normal Reader measure keys through keyboard emulation:

* Ctrl+Page Up: Move to the previous measure in the Reader.
* Ctrl+Page Down: Move to the next measure in the Reader.

##### What to expect

The panel shows the selected measure's translated lines.

##### If something is wrong

If experimental music cells look wrong, check Use computer Braille display. With JAWS 2026 or 2027, Set up Braille for JAWS (Alt+S, then B) is optional for this panel; reopen SpeakTab after running it. It is not required for ordinary Reader text on a display. NVDA users can check their Braille output table.

#### Step 3 of 4: Follow playback and switch views

##### What to do

* Alt+S, then P, then F: Open Follow playback. Enable it and apply.
* Ctrl+P: Play from the beginning of the score or the active loop.
* Ctrl+Shift+P: Stop playback.

##### What to expect

The panel advances by measure when the Reader follows playback.

##### If something is wrong

Clear Follow playback to hold the displayed measure.

* Ctrl+2: Return to the score; the panel stays open.
* Alt+Shift+B: Return focus to the open panel.

Escape: Close the panel while it has focus.

#### Step 4 of 4: Save Braille music to read later

##### What to do

With a supported MusicXML score open:

* Alt+F, then 7: Open Export music files.

Choose Braille music from MusicXML. Read the translation report, then choose Save translated music as BRF and name the file.

##### What to expect

The BRF contains translated music cells. Textual Braille from Save file contains the reading's words instead.

##### If something is wrong

If a passage is reported as unsupported, compare the named measure with the original and preserve that qualification when sharing it.

### Enter and check a passage in Braille music

Enter two short piano lines as numbered dots. Listen to the passage before adding it to a composition. Braille music checked exercises in Guided tutorials let you practise recognizing and entering signs.

#### Step 1 of 4: Create a piano score

##### What to do

Press Ctrl+Shift+N, select Piano in Parts and activate Create score. Use the default 4/4 time and start at measure 1, beat 1.

* Press Ctrl+K, type “Braille”, press Down Arrow and choose Braille music with Enter.

##### What to expect

The Braille music window opens in Compose with Braille mode, focused on Braille music cells or numbered dots. If you select an exercise, choose Compose with Braille in the lesson list to return to your own passage.

##### If something is wrong

* If a project is already open, save it first. The Braille music button is also reachable with Tab on Enter music.

#### Step 2 of 4: Enter two hands in numbered dots

##### What to do

* Leave Use six-key Braille input and Use computer Braille input clear for numbered dots. Tab to Braille music cells or numbered dots. On the first line type “46 345 5 1456 156 1246 12456 / 5 1256 1246 156 1456”. Press Enter. On the second type “456 345 456 13456 35 / 456 13456 346”.

##### What to expect

The upper staff plays four quarter notes in each measure. Below them, C3 with G3 holds through the first measure, then C3 with E3 through the second.

##### If something is wrong

Spaces separate numbered cells and a slash separates measures. For six-key entry, enable its checkbox and use F, D, S, J, K, L for dots 1–6. For a display sending computer Braille, select its input option.

#### Step 3 of 4: Hear, review and save the passage

##### What to do

* Tab to Hear passage and press Space. If you want the exact cells you typed, activate Show entered Braille cells to inspect them, or Save entered music as BRF to keep them. Then activate Preview Braille passage. It closes the editor and opens Review changes. Compare both hands.
* Ctrl+Shift+Enter: Apply the reviewed passage.
* Ctrl+S: Save the project. File > Save as (Alt+F, then X) with MusicXML score in Save as type writes a separate score.

##### What to expect

* The two hands sound together. Open the MusicXML in the Reader and press Alt+Shift+B to follow the experimental score translation.

##### If something is wrong

* If the preview fails, check the hand signs, octave signs and measure separators. If you need to translate an exported MusicXML score later, open it in the Reader and choose File > Export music files (Alt+F, then 7), then Braille music from MusicXML.

#### Step 4 of 4: Work through the Braille music course

##### What to do

Press Ctrl+Shift+H for Guided tutorials. Tab to Braille music reading lessons and press Space. Lesson 1 opens in Current Braille music lesson; Ctrl+Page Down moves to the next lesson. Alt+E opens Checked practice exercises. Choose an exercise, then Alt+R reads the whole practice lesson without a check. If you want feedback on your entry, press Alt+S, enter the cells, then Tab to Check exercise and press Space.

##### What to expect

Reading lessons and practice lessons can be read without checking. Check exercise gives feedback on an entered passage and identifies its first difference. Show example answer gives worked dots for comparison.

##### If something is wrong

Correct the first reported difference and check again. For independent music, press Ctrl+K in Composer, type Braille, then choose Braille music; its Compose with Braille mode is selected by default.

### Read a ten-hole harmonica tab

A ten-hole diatonic harmonica tab identifies the hole and whether to blow or draw. The key marked on the instrument determines its sounding pitches. A mention of harmonica in a chord chart can be only a cue. In Reader, press Ctrl+N, enter the tab, then Ctrl+Enter to import it.

#### Step 1 of 4: Read a short hole tab

##### What to do

Read the example “+4 -4 4 -4 | +5 r -5”. A plus sign or no sign means blow. A minus sign means draw. The vertical bar begins a new measure and r is a rest.

##### What to expect

The first measure contains four attacks on hole 4 with alternating breath direction. The second has a blow, a rest and a draw on hole 5.

##### If something is wrong

The tab does not specify exact durations. A slash by itself can be ambiguous. An apostrophe or b indicates a bend only on supported holes.

#### Step 2 of 4: Import the tab in Reader

##### What to do

In the Reader press Ctrl+N, type “+4 -4 4 -4 | +5 r -5” and press Ctrl+Enter. In Key printed on the harmonica, use Up or Down Arrow to choose the letter on your instrument. Tab to Import and read and press Space. For actual tab copied from a page, Ctrl+Shift+V pastes and detects it.

##### What to expect

The Harmonica reading keeps the source text and instrument key. Each supported symbol receives one inferred practice beat.

##### If something is wrong

If SpeakTab asks for a key, dismiss the message, choose a key in Key printed on the harmonica, then Tab to Import and read and press Space again. If no hole notes are found, check the symbols. The File clipboard submenu also offers New tab, Paste and Read at Alt+F, then 0, then N, P or B respectively.

#### Step 3 of 4: Read and hear what was imported

##### What to do

Press Ctrl+2. Left and Right Arrow move through attacks and rests, Ctrl+Page Down and Ctrl+Page Up by measure, and Tab reads Beat attributes. Ctrl+1 shows the original tab and key. Ctrl+P plays, Ctrl+Shift+P stops.

##### What to expect

Each supported symbol identifies its hole, breath direction and sounding pitch. The timing is identified as inferred.

##### If something is wrong

Check the original text for an unsupported symbol. Supported draw bends are on holes 1, 2, 3, 4 and 6, and blow bends on 8, 9 and 10. Use written notation if exact rhythm matters.

#### Step 4 of 4: Distinguish a cue from written harmonica music

##### What to do

Read a cue such as “Intro (w/harmonica)” as text. For a written harmonica part press Ctrl+O and choose it with Ctrl+T. To begin a composition, press Ctrl+Shift+N and select Harmonica or Guitar and harmonica.

##### What to expect

An actual harmonica part provides notes. Choosing Harmonica in Instrument sound (Alt+S, then P, then S) changes the sound of notes already in a reading.

##### If something is wrong

To import hole numbers use Ctrl+N and Ctrl+Enter or paste the tab with Ctrl+Shift+V. For a .txt file, “Harmonica tab” and “Harmonica key: C” can identify the format and key before the symbols.

## Checked practice exercises

Press Ctrl+Shift+H in Reader or Composer for Guided tutorials. Tab to Checked practice exercises and press Space. In Practice lesson, use Up or Down to choose a lesson. Alt+E opens Read whole practice lesson: it shows every step and expected result without starting or checking the task. Escape returns to the same selected lesson and step.

For guided checking, Alt+O opens Open this step's task. Do the action in its Reader or Composer window, then Alt+Tab back to the practice window. Alt+K activates Check this step and continue. If the step does not advance, read its feedback and retry. Checking is optional when you use the whole-lesson reading view.

* Ctrl+Shift+H: Open Guided tutorials.
* Alt+E: Read whole practice lesson without checking or changing progress.
* Alt+O: Open this step's task.
* Alt+Tab: Return to the practice window after working on the task.
* Alt+K: Check this step and continue when ready.
* Ctrl+Tab: Move to Enter music in the separate practice Composer project opened by the lesson.
* Tab: Move to Describe music to add or change and type the example, preserving its line breaks.
* Ctrl+Enter: Preview it. Compare the review with the expected result.
* Ctrl+Shift+Enter: Apply it.
* Tab: Move to Discard proposal to correct an unapplied preview.
* Space: Activate Discard proposal.
* Ctrl+Z: Undo applied music outside a text field.

### Read a MusicXML score

* Tab: Move to Open this step's task.
* Space: Activate Open this step's task to open the three-measure MusicXML practice score.
* Ctrl+2: Focus the music.
* Right Arrow: Move to the next written position, including rests.
* Right Arrow: Move to the next written position once.
* Tab: Read full Beat attributes. Listen for the written rest at measure 1 beat 1.75.
* Left Arrow: Return to the previous written position.

The selected position is the written rest at measure 1 beat 1.75, and full Beat attributes have focus.

* Ctrl+2: Return to the music.
* Left Arrow: Move to the previous written position once. The selected position is the first C chord at measure 1 beat 1.

The first C chord is selected at measure 1 beat 1.

* Alt+Right Arrow: Move to the next chord change.

Measure 2 repeats C, so the next changed chord is G at measure 3 beat 1. The second C must be skipped.

The changed G chord is selected at measure 3 beat 1.

* F11: At that G chord, then report the measure and beat. Read the location in the status text.
* Ctrl+2: If you move away, focus Notes and chords.
* Alt+Right Arrow: Move to the next chord from the first C to return to G.

Where am I reports measure 3 beat 1 while G remains selected.

* Ctrl+F11: Report practice tempo at the selected G chord. The same report is under Navigate > Read position and musical details.
* Alt+N, then G, then M: Practice tempo. Both report the written 90 BPM here and the effective playback tempo.

The status reports written tempo 90 BPM and effective tempo at the selected G chord.

* Ctrl+3: Read the selected position's explanation in your chosen detail style. This focuses the explanation.
* Tab: Give full Beat attributes instead on the music.

The chosen-style explanation has focus at the G chord.

* Ctrl+2: Return to the music.
* Alt+Left Arrow: Move to the previous chord. The C in measure 2 repeats the C in measure 1, so the previous changed chord is the first C in measure 1.

The first C chord is selected at measure 1 beat 1.

* Ctrl+PageDown: Move to the first written position of the next measure.
* Left Arrow: Move between written positions, including the rest at beat 1.
* Right Arrow: Move between written positions, including the rest at beat 1.75.
* Ctrl+PageDown: Move between measures.
* Ctrl+PageUp: Move between measures.

The repeated C chord is selected at measure 2 beat 1.

* Ctrl+PageUp: Return to the first written position of measure 1.

The first C chord is selected at measure 1 beat 1.

### Play and stop

Open this step's task to focus the practice score.

* Ctrl+P: Start playback and wait for it to begin.

The app starts piano playback.

* Alt+Tab: Return to the Reader. Open this step's task is another route.
* Ctrl+Shift+P: Stop Reader playback, even if the short sample has already finished.

The reader has received Stop and playback is stopped.

### Loop a measure

* Ctrl+Shift+9: Open Loop a measure range in the Reader. Open this step's task does the same.
* Tab: Move to First measure included in loop and Last measure included in loop and set both to 1.
* Tab: Move through the choices, leave gradual speed off.
* Tab: Move to Enable loop.
* Space: Activate Enable loop.

The saved loop covers all of measure 1.

* Ctrl+P: Hear the loop.
* Ctrl+Shift+P: Stop playback.
* Ctrl+Shift+0: Clear the loop using the 0 above the letters.
* Alt+R, then C: Alternatively, clear the loop from the Practice menu.

The reader no longer has a loop range.

### Save a note and bookmark

Open this step's task opens the practice note for measure 1 beat 1.

* Ctrl+Shift+Y: Open the same editor from the reader.
* Tab: Type a reminder, then move to Save note.
* Space: Activate Save note. To delete a note, clear its text and choose Save note again.

A nonempty practice note is saved at measure 1 beat 1.

* Ctrl+B: Bookmark this position in the Reader.

Measure 1 beat 1 has the latest bookmark.

* Ctrl+PageDown: Move to the next measure, away from the bookmark.

Measure 2, beat 1.

* Ctrl+Shift+J: Go to the most recent bookmark.

The reader returns to measure 1 beat 1.

### Find written dynamics

* Alt+O: Open this step's task in its separate practice score.
* Ctrl+Shift+D: Move to the next written dynamic in the Reader.
* Tab: Read full beat detail.
* Ctrl+2: Return to the music.

Measure 1 beat 2, with mezzo forte.

* Ctrl+Shift+D: Find the next written dynamic.
* Right Arrow: Move between written positions.
* Left Arrow: Move between written positions.
* Ctrl+PageDown: Also, move by measure around each result.
* Ctrl+PageUp: Move by measure around each result.

Measure 2 beat 2, with piano.

* Ctrl+Alt+D: Find the previous written dynamic.

Measure 1 beat 2 again.

### Loop across a barline by beat

* Alt+O: Open this step's task in its separate practice score.
* Right Arrow: In the reader, move to the next written position once from the start.
* Ctrl+Shift+1: Set the loop start.
* Ctrl+PageDown: Move to the first beat of measure 2.
* Ctrl+Shift+2: Set the end and enable repetition.

A loop starts at measure 1 beat 2 and ends at measure 2 beat 1.

* Ctrl+P: Try the passage.
* Ctrl+Shift+P: Stop playback.
* Ctrl+Shift+0: Clear the loop using the 0 above the letters.
* Alt+R, then C: Clear the loop from the Practice menu.

The loop has no remaining start or end.

### Delete one bookmark and keep the note

* Alt+O: Open this step's task in its separate practice score.
* At measure 1 beat 1, press Ctrl+Shift+Y to open the practice reminder, then type a reminder.
* Tab: Move to Save note.
* Space: Activate Save note. The note belongs to the beat.

A practice note is saved at the opening beat.

* Ctrl+B: Save a bookmark at this same position.

This saves a bookmark alongside the practice note.

The opening beat has the latest bookmark.

* Alt+Shift+K: Open Choose a saved bookmark. Use Up or Down to select the opening bookmark.
* Tab: Move to Delete selected bookmark.
* Space: Activate Delete selected bookmark.
* Tab: Move to Yes.
* Space: Activate Yes when the named confirmation appears.

The bookmark is gone and the note remains.

### Clear a practice reminder

* Alt+O: Open this step's task in its separate practice score.
* Ctrl+Shift+Y: Open the practice reminder, then enter a reminder.
* Tab: Move to Save note.
* Space: Activate Save note.

The opening beat has a practice reminder.

* Ctrl+Shift+Y: Open the note editor again.

In the note field:

* Ctrl+A: Select the existing note.
* Delete: Remove the selected note text.
* Tab: Move to Save note.
* Space: Activate Save note.

The practice reminder is cleared.

### Compose and review marked music

For buttons named in this exercise, press Tab until the button has focus, then Space to activate it.

* Choose Open this step’s task to open the practice score.
* Ctrl+Tab: Move focus until Enter music is selected.
* Tab: Move to Describe music to add or change. Type “measure 1 beat 1 C4 quarter note p then D4 quarter note” or “m1 b1 C4 qn p then D4 qn”.
* Enter: In Describe music to add or change, start a new line and type “crescendo from beat 1 to beat 2”.
* Ctrl+Enter: Preview, check the two notes and the p marking.
* Ctrl+Shift+Enter: Apply the previewed music.
* Apply reviewed changes offers the same apply action as Ctrl+Shift+Enter.

Measure 1 has C4 quarter at beat 1 marked piano (p), then D4 quarter at beat 2.

A crescendo means gradually getting louder. If you added the crescendo with the notes, choose Check this step and continue.

* Choose Open this step's task to continue with the next activity.
* Ctrl+K: To use choices, open Composer commands, type louder.
* Enter: Activate Add crescendo.
* Tab: Move through the fields.
* Choose Piano and the upper staff, set Start measure and End measure to 1.
* Start beat to 1 and End beat to 2. Leave Starting dynamic at p and Ending dynamic at f.
* Choose Preview change and read Review changes.
* Ctrl+Enter: To type it instead, enter crescendo from beat 1 to beat 2 in Describe music to add or change, then preview the pending music. You can also type get louder or cresc. in place of crescendo. To enter notes and a crescendo together, put the crescendo instruction on its own line beneath the notes and preview the whole entry.

Read Review changes.

* Ctrl+Shift+Enter: Apply the previewed music.
* Choose Apply reviewed changes to commit the preview.

A crescendo is applied between the two notes.

* Choose Open this step's task to inspect the practice composition in the Reader.
* Ctrl+2: Focus the music.
* Left Arrow: Move to the previous written position.
* Right Arrow: Move to the next written position.
* Ctrl+Page Up: Move to the previous measure.
* Ctrl+Page Down: Move to the next measure.
* Tab: Read the full description.
* Ctrl+P: Play.
* Ctrl+Shift+P: Stop playback.

Composer stays open and usable while the Reader window is open.

* Alt+Tab: Switch windows while the Reader window is open.
* Alt+F4: Close the Reader window and return to Composer.

Return to the lesson:

* Alt+Tab: Switch back to the lesson.

Choose Check this step and continue.

The practice score has opened in the navigable Reader.

Open this step's task to focus Applied score reading on the Score tab. If needed:

* Ctrl+Tab: Select Score.
* Tab: Move to Applied score reading.

Select D4 at measure 1 beat 2:

* Choose Delete selected event for the selected D4.

Check that Review changes names only that event, then apply. In Review changes:

* Choose Apply reviewed changes after checking the single-event deletion.
* Ctrl+Shift+Enter: Apply the reviewed changes directly.

To remove a single pitch from a chord, use Edit selected event instead.

The D4 is gone. The marked C4 remains.

Return to the practice Composer. Focus the Score list or an ordinary button.

* Ctrl+Z: Undo the last change.
* Choose Undo to restore the deleted note.
* Ctrl+Y: Redo an applied change outside text fields.

The D4 returns beside the marked C4.

### Enter and undo a piano note

Enter the following music in the exercise’s practice project.

measure 1 beat 1 C4 quarter

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

One C4 quarter note is applied at the opening.

* Tab: Move to Undo on the Score tab, or focus the authored list.
* Space: Activate Undo.
* Ctrl+Z: Run the same action outside a text field.

The applied note is gone.

* Ctrl+Y: Redo the last applied change outside a text field.
* Tab: Move to Redo.
* Space: Activate Redo.

The C4 quarter note returns.

### Write fractional rhythms over a held bass

Enter the following music in the exercise’s practice project.

measure 1 beat 1 left hand C3 whole note

measure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats

beat 2.5 E4 eighth note

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

Lower-staff C3 holds four beats. The upper-staff chord lasts one and a half beats, then E4 starts at beat 2.5.

### Strum and repeat a guitar chord

Enter the following music in the exercise’s practice project.

measure 1 beat 1 downstrum 6-3 plus 5-2 plus 4-0 plus 3-0 plus 2-3 plus 1-3 for 2.5 beats then upstroke repeat chord for 1.5 beats

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

The same six-string chord has a downstroke at beat 1 and an upstroke at beat 3.5.

### Write a natural harmonic

Enter the following music in the exercise’s practice project.

measure 1 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1 beat

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

Open string 1 touched at fret 12 sounds E5 for one beat.

### Write a guitar hammer-on

Enter the following music in the exercise’s practice project.

measure 1 beat 1 string 1 fret 3 eighth then hammer-on to fret 5 eighth

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

Two eighth notes on string 1 use fret 3 then fret 5, with a hammer-on on the second note.

### Add a sung word and dynamic

Enter the following music in the exercise’s practice project.

measure 1 beat 1 C4 quarter mf lyric "blue"

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

The C4 quarter carries mezzo forte and the sung word blue.

### Write wide violin vibrato

Enter the following music in the exercise’s practice project.

measure 1 beat 1 C4 half wide vibrato

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

The Violin part has one half note with wide vibrato.

### Mark violin bow direction

Enter the following music in the exercise’s practice project.

measure 1 beat 1 A4 quarter

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

An A4 quarter is applied to the Violin part.

* Ctrl+Tab: Select Score.
* Tab: Move to Applied score reading.

Select A4:

Open String or harp markings:

* Ctrl+K: Type String or harp markings, press Down Arrow, then Enter.
* Tab: Move to Bow direction and choose Down bow.
* Tab: Move to Preview change.
* Space: Preview the change.

Read the review. In Review changes:

* Tab: Move to Apply reviewed changes.
* Space: Apply the reviewed changes.
* Enter: Apply the reviewed changes as an alternative.
* Ctrl+Shift+Enter: Apply the reviewed changes directly.

The same A4 carries a down-bow mark.

### Write a harp pedal diagram

Enter the following music in the exercise’s practice project.

measure 1 beat 1 C4 quarter

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

One C4 quarter is applied to the Harp part.

* Ctrl+Tab: Select Score.
* Tab: Move to Applied score reading and select C4.

Open String or harp markings:

* Ctrl+K: Type String or harp markings, press Down Arrow, then Enter.
* Tab: Move to Write a seven-pedal setting at this position.
* Space: Open the seven-pedal setting.

Set B to -1 and F to 1, leaving the others at 0.

* Tab: Move to Preview change.
* Space: Preview the change.

Read the review. In Review changes:

* Tab: Move to Apply reviewed changes.
* Space: Apply the reviewed changes.
* Enter: Apply the reviewed changes as an alternative.
* Ctrl+Shift+Enter: Apply the reviewed changes directly.

C4 keeps its pitch and has all seven pedal settings, including B flat and F sharp.

### Write named drum hits

Enter the following music in the exercise’s practice project.

measure 1 beat 1 Bass Drum 1 plus Closed Hi-Hat quarter

measure 1 beat 2 Acoustic Snare quarter

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

Bass Drum 1 and Closed Hi-Hat start together. Acoustic Snare starts on beat 2.

### Write pitched timpani

Enter the following music in the exercise’s practice project.

measure 1 beat 1 D2 quarter then A2 quarter

* Ctrl+Enter: Preview the pending music.

Check the notes and markings against the result below.

* Ctrl+Shift+Enter: Apply the previewed music.

Timpani plays D2 at beat 1 and A2 at beat 2.

# Appendix D. Braille music lessons and exercises

## Reading lessons

These 22 reading lessons assume six-dot Braille literacy and teach music signs through worked examples. Reading a lesson does not check your work. Open Help > Braille music course (Alt+H, then 8), Tab to Read 22 Braille music lessons and press Space. The first lesson opens in Current Braille music lesson. Ctrl+L focuses Braille music lessons; Ctrl+Page Down and Ctrl+Page Up move between lessons. Alt+N and Alt+P activate Next lesson and Previous lesson; Alt+I reads the introduction.

For optional entry, press Alt+E for Checked practice exercises. Choose one of 23 exercises. Alt+R opens Read selected practice lesson without checking; Alt+S starts checked practice and focuses Braille music cells or numbered dots. Tab to Check exercise and press Space when you want feedback. Enter in that entry field begins a second hand.

The references in these lessons refer to the Braille Authority of North America (BANA), Music Braille Code, 2015.

<https://brailleauthority.org/music/music.html>

### 1 Read C4 notes and a quarter rest

Music Braille combines pitch and written length in a note cell. Dot 5, written 5 here, sets octave 4, which begins at middle C. Dots 1456 are C quarter; dots 1236 are a quarter rest. In 4/4, each takes one beat. The octave sign takes no time.

#### Read the first worked bar

Read 5 1456 1236 1456 1236. The cells mean C4 quarter, quarter rest, C4 quarter, quarter rest. Count C, silence, C, silence across beats 1 through 4. You can read this example without entering anything.

#### Read the two-measure melody

The other quarter-note cells are D 156, E 1246, F 12456, G 1256, A 246 and B 2456. With those signs, read measure 1 as 5 1456 156 1246 12456 and measure 2 as 5 1256 1246 156 1456. They say C4 D4 E4 F4, then G4 E4 D4 C4, all quarters. If the rest sounds like a note in your reading, compare its dots 1236 with C quarter 1456. To try entry later, use Alt+E for Checked practice exercises.

#### If something is wrong

Compare C quarter 1456 with quarter rest 1236. The octave sign 5 names the register and takes no time.

BANA, Music Braille Code, 2015. See sections 1, 2.1, 3 and 29.3.

### 2 Read both piano hands together

The right-hand line begins with 46 345 and the left-hand line with 456 345. Octave 3 is 456. C whole is 13456. An interval sign adds a pitch with the note's length: 35 adds a fifth and 346 a third. Count intervals upward in an ordinary left-hand line and downward in the right hand.

#### Read bass chords under the melody

Read the right-hand melody from lesson 1 with one left-hand chord under each measure. In the first measure the left hand holds C3 with G3; in the second it holds C3 with E3. Each chord begins with the first melody note of its measure and lasts four beats.

#### Align both hands at the barline

The right hand begins with 46 345 and the two measures from lesson 1. The left hand begins with 456 345. Its first measure is 456 13456 35 and its second is 456 13456 346. Four melody notes sound above each bass chord.

#### If something is wrong

Check the hand sign first. Count interval signs down in the right hand and up in the left hand.

BANA, Music Braille Code, 2015. See sections 2.1, 9.2 and 29.1–29.3.

### 3 Read changing rhythm across two measures

Start with the eighth-note shapes for C through B, in order: 145, 15, 124, 1245, 125, 24 and 245. To form a quarter note, add dot 6 within its cell. Add dot 3 within the cell for a half note, or both dots for a whole note. A separate dot 3 after the note adds half its value. The eighth-rest cell is 1346 and the quarter-rest cell is 1236.

#### Read the dotted note and rest

Read a new right-hand rhythm over the held bass chords from lesson 2. Measure 1 has a dotted-quarter C4, an eighth rest and a half-note D4. Measure 2 has eighth-note E4 and F4, quarter-note G4, a quarter rest and quarter-note C4. Count the silent time while the bass holds.

#### Locate each attack in the changing rhythm

Right-hand measure 1 is 5 1456 3 1346 135. Its rest fills the second half of beat 2 and D4 begins on beat 3. Measure 2 is 5 124 1245 1256 1236 1456. The two eighth notes share beat 1, G4 is on beat 2, and beat 3 is silent in the right hand.

#### If something is wrong

A separate dot 3 lengthens the preceding note; a dot inside the note cell changes its basic value. Count the eighth rest as half a quarter-note beat.

BANA, Music Braille Code, 2015. See sections 2.1, 2.3 and 5.

### 4 Read long and short values

A single pitch cell can have two rhythmic values. The pairs are whole and sixteenth, half and thirty-second, quarter and sixty-fourth, and eighth and hundred twenty-eighth. Meter and grouping often settle which value fits. An explicit longer-value sign is 45 126 2 and a shorter-value sign is 6 126 2. The 256th-note group has a separate prefix.

#### Read the same cells in a bar and a fragment

Read 5 1456 156 1246 12456 as an entire 4/4 bar. Which durations fill the measure? Now read only 5 1456 156 as a short fragment. Look for what would distinguish its longer and shorter values.

#### Resolve quarter notes and sixty-fourths

Four quarter notes fill the 4/4 measure. The shorter fragment gives the octave and two pitch cells. Without the rest of the measure, their durations could be quarters or sixty-fourths. A longer-value sign identifies them as quarters.

#### If something is wrong

A short fragment may not settle the longer or shorter value. Look for a value sign or enough meter context before choosing a length.

BANA, Music Braille Code, 2015. See sections 2.4 and 8.1.

### 5 Find the octave from the interval

Octave 4 starts at middle C. For octave 5 use dots 46. A second or third can cross into the next octave without a new octave sign. A fourth or fifth needs the sign when it changes octave. A sixth or larger needs an octave sign. A new line also needs an octave sign for its opening note.

#### Read B across the octave boundary

Read 5 2456 1456 as two quarter-note pitches. Then consider C4 followed by G4. Decide whether G needs another octave sign.

#### Check the octave of the next pitch

The first example goes from B4 up a second to C5. C4 to G4 reads 5 1456 1256; this fifth stays within octave 4.

#### If something is wrong

B4 to C5 is a step, so the octave can change without a second sign. A wider leap follows the octave-sign rules above.

BANA, Music Braille Code, 2015. See sections 3.1 and 3.2.

### 6 Read accidentals and key signatures

A sharp is dots 146, a flat is 126 and a natural is 16. Place the accidental before its note. When you need an octave sign too, put it between the accidental and the note. Read accidentals in the key and measure where they occur.

#### Read F sharp and F natural

Read 146 5 12456 16 12456. The first F is sharp and the second is natural, both quarters in octave 4. For other accidentals, compare the double-sharp, double-flat and quarter-tone signs in BANA Table 6.

#### Check the order of accidental, octave and pitch

The two notes read 146 5 12456 16 12456. A double sharp repeats 146 and a double flat repeats 126. For a quarter-tone accidental, consult the specific microtonal form in Table 6.

#### If something is wrong

Read the accidental before its note. The natural sign 16 belongs to the second F, not the first.

BANA, Music Braille Code, 2015. See sections 6.1–6.5.

### 7 Read meter and silence

A numerical time signature starts with numeric indicator 3456. Read its numerator in upper-cell digits, then its denominator in lower-cell digits. In these examples, 4/4 reads 3456 145 256 and 6/8 reads 3456 124 236. A whole-measure rest fills the entire bar even when the meter has fewer than four quarter-note beats.

#### Compare two time signatures

Read the two time signatures above, then compare them with BANA Table 7. For a whole-measure rest in 3/4, how many quarter-note beats are silent?

#### Count a full silent measure

Both signatures begin with dots 3456. In 4/4 the next cells are 145 256, and in 6/8 they are 124 236. Count three quarter-note beats for the silent 3/4 bar.

#### If something is wrong

A whole-measure rest takes the full measure. In 3/4 that is three quarter-note beats of silence.

BANA, Music Braille Code, 2015. See sections 5.1, 5.3 and 7.1.

### 8 Read a triplet and beamed groups

A triplet can fit three notes into the time of two of the same written value. The single-cell triplet sign is dots 23. Section 8 of BANA’s Music Braille Code also describes numbered tuplet signs, irregular groups and how beaming affects the written values of small notes.

#### Fit three eighths into one beat

Read 23 5 145 15 124 as C4, D4 and E4 in an eighth-note triplet. The 23 sign comes before the octave and first note. Count the group in the time of two ordinary eighth notes.

#### Check the triplet subdivision

Use 23 at the start of the group. Each triplet eighth lasts one third of a quarter-note beat. All three together fill one beat.

#### If something is wrong

The triplet sign 23 starts the group. Count all three eighths within one quarter-note beat.

BANA, Music Braille Code, 2015. See sections 8.1–8.6.

### 9 Read chords with intervals

For notes of the same duration starting together, write one pitch and use intervals for the other chord tones. In ordinary right-hand piano writing, start with the highest pitch and count downward. In the left hand, start with the lowest and count upward. Dots 346 give a third.

#### Read a chord in each hand

Read a right-hand quarter-note chord with E4 as its anchor and C4 a third below. For the same pitches in the left hand, decide which pitch anchors the chord when intervals count upward.

#### Count the third from each starting note

For the right hand, 5 1246 346 gives E4 with a third below, C4. For the left hand, C4 is the starting pitch and the third reaches up to E4.

#### If something is wrong

For the right hand, begin at the highest chord pitch and count the interval down. For the left hand, begin at the lowest and count up.

BANA, Music Braille Code, 2015. See sections 9.1–9.5.

### 10 Hold a note across a beat or bar

A single-note tie holds the same written pitch from one note into the next. Its two cells are 4 14. Tying an entire chord or a note implied in another figure uses a different form or placement.

#### Read middle C tied across a barline

Read a whole middle C in each of two consecutive bars, joined by the 4 14 tie. Count both bars while sounding the pitch only once.

#### Hear one attack across two measures

On one line, the cells are 5 13456 4 14, a measure boundary, then 13456. C4 sounds once and holds through the second bar. If the continuation starts a new line, it needs an opening octave sign.

#### If something is wrong

The tie 4 14 follows the first note. The matching note after the boundary continues its sound without a second attack.

BANA, Music Braille Code, 2015. See sections 10.1–10.3.

### 11 Read a second voice in the right hand

An in-accord lets you write simultaneous voices one after the other in a measure. The full-measure sign is 126 345; the new voice starts again at beat 1. In ordinary right-hand writing, give the upper voice first. An opening note after the sign needs an octave sign. For the example, octave 3 is 456, octave 2 is 45, G whole is 12356, A half is 234 and B half is 2345.

#### Read two rhythms in the right hand

Read the right-hand melody from lesson 2 with a held G3 beneath measure 1. In measure 2, the inner voice has half-note A3 and B3, changing on beat 3. Both left-hand chords are an octave lower than in lesson 2.

#### Line up both right-hand voices with the bass

Append 126 345 456 12356 to right-hand measure 1. Append 126 345 456 234 2345 to measure 2. Octave 2 is 45, so the left-hand measures are 45 13456 35 and 45 13456 346. The bass, inner voice and melody begin together.

#### If something is wrong

The in-accord sign starts another voice at beat 1, not after the first voice ends. Check the opening octave of that voice.

BANA, Music Braille Code, 2015. See sections 11, 12 and 29.

### 12 Distinguish slurs and tremolo

A slur connects notes, including different pitches; the simple short slur is dots 14. A tremolo calls for repeated attacks. Repeated sixteenths use 45 123; alternating sixteenths use 46 123. Read the pitches and the sign to tell which action is intended.

#### Read a slur and compare tremolos

Read 5 1456 14 156 as C4 quarter slurred to D4 quarter. Then compare the two tremolo signs above with BANA Table 14. A slur connects the phrase; a tremolo asks for repeated attacks.

#### Distinguish a slur from repeated attacks

The slur reads 5 1456 14 156. For repeated sixteenths the tremolo signs are 45 123. For alternating sixteenths they are 46 123.

#### If something is wrong

A slur connects the phrase. A tremolo sign calls for repeated attacks; compare 45 123 with 46 123.

BANA, Music Braille Code, 2015. See sections 13 and 14.

### 13 Read fingering and ornaments

A fingering tells the player which finger to use for a pitch. Dot 1 means finger 1, dots 12 finger 2 and dots 123 finger 3. An ornament changes the pitches or attacks around a note. Dots 235 mark a trill; sharp 146 before it raises the inflection.

#### Read finger signs and a trill

Read 1, 12 and 123 as fingers 1, 2 and 3. Then compare 235 with 146 235: the second trill has a sharp inflection. Use BANA Tables 15 and 16 to check their placement with a note.

#### Check the first three finger signs and trill

The first three fingers use 1, 12 and 123. For the sharp-inflected trill the sharp, 146, comes before the trill, 235.

#### If something is wrong

A finger sign follows the pitch it marks. Sharp 146 comes before the trill sign 235 when the trill is inflected.

BANA, Music Braille Code, 2015. See sections 15 and 16.

### 14 Follow repeats and jumps

A printed repeat sends the performer back through a passage. The opening repeat is 126 2356 and the closing repeat is 126 23. Braille also abbreviates music that repeats within a bar. Da capo returns to the beginning, dal segno to a marked place. Read endings, Fine or coda instructions to determine the route.

#### Read a repeated pair of measures

Imagine measures 1 and 2 between the opening and closing repeat signs, with measure 3 after them. Read the played order once through the repeat, then check the signs in BANA Table 17.

#### Check the played order and repeat signs

The playing order is measures 1, 2, 1, 2, 3. The opening repeat reads 126 2356 and the closing repeat reads 126 23.

#### If something is wrong

Find the opening and closing repeat signs first, then apply any ending, Fine or coda instruction.

BANA, Music Braille Code, 2015. See sections 17–20.

### 15 Read expression and alternate readings

A dynamic gives the loudness at a point. Piano, p or soft, is 345 1234; forte, f or loud, is 345 124. A crescendo hairpin begins with 345 14 and ends with 345 25; a diminuendo begins with 345 145 and ends with 345 256. After a hairpin sign, give the following note its octave. A dot-3 separator can follow a hand sign. Editorial marks can identify a variant separately from the principal reading.

#### Read a four-note phrase with hairpins

Read the worked right-hand phrase below: C4, D4, E4 and F4 are quarters. The first pair grows louder and the second grows softer. The left hand holds C3 with G3. Compare the hairpins with BANA Table 22 after reading the worked cells.

#### Locate each increase and decrease in volume

Right hand: 46 345 3 345 14 5 1456 156 345 25 345 145 5 1246 12456 345 256. Left hand: 456 345 456 13456 35. The crescendo opens with 345 14 and closes with 345 25. The diminuendo opens with 345 145 and closes with 345 256. Each opening or closing requires an octave on the next note. For p use 345 1234 and for f use 345 124.

#### If something is wrong

Match each hairpin opening with its closing sign and read the octave again on the following note.

BANA, Music Braille Code, 2015. See sections 21 and 22.

### 16 Read chord symbols and lead sheets

A lead sheet can align chord names with a melody or sung words. A slash chord uses dots 34 for the slash: C/E names E as bass and C/G names G as bass. The symbol tells you the harmony; its position tells you when it changes. The player chooses a voicing unless notes are supplied.

#### Read the bass in a slash chord

Compare C/E with C/G and name each bass note. Then use BANA Table 23 to check where a chord symbol belongs beside melody or sung words.

#### Place a chord change against the lyric

E is the bass of C/E and G the bass of C/G. The slash is dots 34. Place the new harmony at the syllable or musical position where the change occurs.

#### If something is wrong

Read the chord root and the slash bass separately: C/E still names C harmony, with E in the bass.

BANA, Music Braille Code, 2015. See sections 23, 27 and 36.

### 17 Read bowed strings and guitar

Guitar staff notation is written one octave above its sound and normally reads chord intervals downward. Cello reads intervals upward even in treble clef. A guitar string sign comes before its note or interval: string 3 is 146 123, string 4 is 146 2 and string 6 is 146 23. A fingering follows its pitch: finger 2 is 12, finger 3 is 123 and an open string is 13. Cello down-bow is 126 12.

#### Read guitar string and cello markings

Read the guitar pitch-and-fingering sequence below. It has written A4 with F4 a third below, fingers 2 and 3, then open E3 in a second voice. Read the cello example as C3 with a fifth above under a down-bow. Compare the string sign order with BANA Table 24 and section 26.5.

#### Separate the string, finger and pitch information

The string signs are 146 123 for string 3, 146 2 for string 4 and 146 23 for string 6. The separate guitar pitch-and-fingering sequence is 5 2346 12 346 123 126 345 456 12346 13. It sounds A3, F3 and E2. To include the string numbers in the transcription, place each two-cell sign before its corresponding note or interval in the order given in section 26.5. For cello, 126 12 456 13456 35 gives the down-bow on C3 and G3.

#### If something is wrong

A guitar string sign comes before its pitch or interval; its finger sign follows. The written guitar pitch sounds an octave lower.

BANA, Music Braille Code, 2015. See sections 24–26.

### 18 Read keyboard and harp layout

In bar-over-bar layout the hands or parts align by measure. A harp pedal diagram uses flat 12, natural 2 and sharp 23 for each pedal; dots 123 divide the left-foot group from the right-foot group. Keyboard hands, harp pedals, organ feet and accordion rows have different signs. In the Windows Reader, Alt+Shift+B opens the experimental Braille music panel for a MusicXML score; Ctrl+Page Up/Down move by measure, Ctrl+2 returns to the score, and Escape closes the focused panel.

#### Read a harp pedal diagram

* Read the worked diagram below as D flat, C natural, B sharp, E natural, F flat, G natural and A sharp. The diagram stands on its own line above the right-hand music in BANA section 31.2.3. For a separate entry exercise, use Alt+E for Checked practice exercises; its Braille music cells or numbered dots field takes the cells after you choose Start checked practice (Alt+S).

#### Check left- and right-foot pedal positions

The diagram reads 345 36 12 2 23 123 2 12 2 23 3. Flat is 12, natural is 2 and sharp is 23. Dots 123 divide the left-foot group from the right-foot group. Right hand is 46 345 and left hand is 456 345. Piano damper pedal down (126 14) and up (16 14) are different markings.

#### If something is wrong

Dots 123 divide the pedal groups. Read the seven positions in order before combining the diagram with music lines.

BANA, Music Braille Code, 2015. See sections 28–32.

### 19 Read ensemble parts and percussion

When parts are interleaved, keep track of the instrument, its transposition and its rests. An unpitched percussion note can carry a written rhythm and notehead without naming a sounding pitch. Right-hand sticking is dots 123 and left-hand sticking is dot 1. The instrument label identifies the sound; the sticking sign identifies the hand.

#### Read sticking on a percussion part

Read two quarter notes on a part labeled Snare drum: the first has dots 123 for right hand, the second dot 1 for left hand. Name the instrument and hand for each attack, then compare the signs with BANA Table 30.

#### Distinguish written rhythm from sounding pitch

Right-hand sticking is dots 123 and left-hand sticking is dot 1. The part label names the snare drum. The first quarter uses the right hand, the second the left. In a part with several instruments, use its labels and notehead key to identify the sound. See section 34 for percussion.

#### If something is wrong

The part label names the percussion sound. The sticking sign names the hand; neither sign supplies a pitched note.

BANA, Music Braille Code, 2015. See sections 24, 33 and 34.

### 20 Read sung words with notes

Vocal notation places sung syllables against their notes. A syllabic slur can carry one syllable across several pitches. In a choral score identify the singer first, then follow that part’s words and music together.

#### Read one syllable across several notes

Compare C4, D4 and E4 as three quarter notes with one syllable, 'go', held across them, then with the separate words 'one', 'two' and 'three'. Read the two conventions in BANA section 35 before entering lyrics in a score.

#### Check the words against each attack

In the first example one syllable lasts across all three notes. Section 35.2 describes how a syllabic slur marks that continuation. For separate syllables, pair each with its attack under section 35.1. Follow the word-line rules when the lyrics continue onto another line.

#### If something is wrong

One held syllable spans several notes; separate words pair with separate attacks. Check the singer's line first.

BANA, Music Braille Code, 2015. See sections 35–38.

### 21 Recognize historical layouts

Historical layouts include line-over-line, section-by-section, vertical score and note-for-note. Identifying the layout helps you recognize when familiar cells have a different function.

#### Read about an older transcription format

Read BANA section 43 on note-for-note notation. Compare its chord tones and intervals with the ordinary piano chord in lesson 9. This is a reading comparison; it does not ask you to enter historical notation.

#### Interpret the signs within that layout

The historical note-for-note format can write chord tones as notes and give interval signs another role. Identify the transcription format before deciding what a familiar cell means.

#### If something is wrong

Identify the historical layout before treating an interval cell as an ordinary modern chord interval.

BANA, Music Braille Code, 2015. See sections 39–43.

### 22 Read a four measure piano piece

This final worked reading brings earlier signs together in 4/4. Right hand begins 46 345, left hand 456 345, and a blank cell separates measures. Chord tie 46 14 follows the completed chord. Pedal down 126 14 precedes its note; pedal up 16 14 follows the attack where release belongs. Full-measure in-accord 126 345 starts another voice again at beat 1, with its own opening octave.

#### Read the four-measure piano piece

Measure 1. The right hand has C4, D4, E4 and F4 as quarters, starting piano (p, soft). The left hand holds C3 and G3 for four beats.

Measure 2. Forte (f, loud) begins before right-hand G4, E4, D4 and C4 quarters. The left hand holds C3 and E3.

Measure 3. The right-hand E4–C4 quarter-note chord ties from beat 1 to the same chord on beat 2; G4 is on beat 3 and a rest on beat 4. The left hand has dotted-quarter C3 under pedal, an eighth-note G3 with pedal release, then half-note E3.

Measure 4. The right hand has dotted-quarter C4, an eighth rest and half-note D4 above a held G3 in another voice. The left hand holds C3 and G3 together. Each measure has four beats.

#### Read the worked cells by hand and measure

Right-hand measure 1. Begin the line with 46 345. The measure is 3 345 1234 5 1456 156 1246 12456. The four quarter notes begin softly.

Left-hand measure 1. Begin the line with 456 345. The measure is 456 13456 35. C3 and G3 sound together beneath the four quarters.

Right-hand measure 2 reads 345 124 5 1256 1246 156 1456. The forte sign belongs before G4.

Left-hand measure 2 reads 456 13456 346. C3 and E3 sound together for all four beats.

Right-hand measure 3 reads 5 1246 346 46 14 1246 346 1256 1236. The chord has one attack across beats 1 and 2. G4 begins on beat 3. Beat 4 is silent.

Left-hand measure 3 reads 126 14 456 1456 3 125 16 14 1234. Pedal down comes before C3. The short G3 occupies the second half of beat 2 and carries the release. E3 sounds on beats 3 and 4.

Right-hand measure 4 reads 5 1456 3 1346 135 126 345 456 12356. C4 and its following rest fill the first two beats, and D4 fills the last two. The second voice holds G3 through the bar.

Left-hand measure 4 reads 456 13456 35. C3 and G3 hold for four beats under the independent right-hand rhythms.

#### If something is wrong

Read one hand and one measure at a time. Then align voices at beat 1 after in-accord and count each rest and tie before joining the hands.

BANA, Music Braille Code, 2015. See sections 2, 3, 9, 10.2, 11.1, 22.3.3 and 29.10.

## Checked Braille entry exercises

Choose Braille music checked exercises in Guided tutorials (Ctrl+Shift+H), or open Help > Braille music course (Alt+H, then 8) and Tab to Checked practice exercises. Choose one of 23 Practice lessons with Up or Down. Alt+R opens Read selected practice lesson with signs, worked example, task and answer; this reading requires no check. Alt+S starts checked practice and focuses Braille music cells or numbered dots. Type cells with spaces between numbered groups and a slash between measures. Enter begins a second hand only when needed. Tab to Check exercise and press Space when you want feedback. Correct the first reported difference and check again.

### 1 Read C4 notes and a quarter rest

Start with three music signs: octave 4 is dot 5, C quarter is dots 1456, and quarter rest is dots 1236. In numbered entry, put a space between cells. This lesson uses one 4/4 measure, with each note or rest taking one quarter-note beat. Read the worked example, then enter the different order requested below.

#### Worked example

5 1456 1456 1236 1456 reads C4 quarter, C4 quarter, quarter rest, C4 quarter. The octave sign takes no musical time. Use the same three signs in a different order for the exercise.

5 1456 1456 1236 1456

#### Music signs

* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* C quarter (1456). Play C for one beat.
* Quarter rest (1236). Be silent for one quarter-note beat.

#### Try it

Enter one 4/4 measure: C4 quarter, quarter rest, C4 quarter, C4 quarter. Use the three music signs taught in the explanation and worked example. In Braille music cells or numbered dots, separate numbered cells with spaces. Tab to Check exercise and press Space. Enter is only for starting a second hand on another line; this exercise has one line.

#### Answer in numbered dots

5 1456 1236 1456 1456

#### If something is wrong

The octave sign 5 takes no beat. Compare C quarter 1456 with quarter rest 1236, then check the four positions again.

### 2 Two measure piano melody

A note cell gives the letter and duration together. These quarter notes all include dot 6. Octave 4 starts at middle C. Use a blank between bars in Braille, or a slash in numbered-dot entry.

#### Worked example

This example reads C4, E4, G4 and E4 as quarter notes in one measure.

5 1456 1246 1256 1246

#### Music signs

* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* C quarter (1456). Play C for one beat.
* D quarter (156). Play D for one beat.
* E quarter (1246). Play E for one beat.
* F quarter (12456). Play F for one beat.
* G quarter (1256). Play G for one beat.
* A quarter (246). Play A for one beat.
* B quarter (2456). Play B for one beat.

#### Try it

Play four quarter notes per measure. C through B use 1456, 156, 1246, 12456, 1256, 246 and 2456. Dot 5 opens each measure in octave 4. Write C D E F, then G E D C.

#### Answer in numbered dots

5 1456 156 1246 12456 / 5 1256 1246 156 1456

#### If something is wrong

Use a slash between measures in numbered entry, and start each measure with octave 4, dot 5.

### 3 Count half notes and rests

Adding dot 3 to a basic eighth-note shape makes a half note. A separate dot 3 after the note is a rhythm dot. This example stays on a single staff.

#### Worked example

Count C for two beats, silence for one beat, and D for one beat.

5 1345 1236 156

#### Music signs

* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* C half (1345). Play C for two beats.
* C quarter (1456). Play C for one beat.
* D quarter (156). Play D for one beat.
* Quarter rest (1236). Be silent for one quarter-note beat.
* Half rest (136). Be silent for two quarter-note beats.

#### Try it

Write C4 quarter, quarter rest and C4 half. Count one, silence, then hold for beats three and four.

#### Answer in numbered dots

5 1456 1236 1345

#### If something is wrong

C half is 1345; C quarter is 1456. The quarter rest is 1236 and occupies beat 2.

### 4 Octave changes

If the next note lies a second or third away, its letter tells you the new octave. For a fourth or fifth, mark a change of octave. A sixth or larger interval needs an octave sign.

#### Worked example

The example rises from B4 to C5. The first sign selects octave 4; the second note crosses middle-register B without a new octave sign.

45 126 2 5 2456 1456

#### Music signs

* Longer values (45 126 2). Read the following cells as their longer rhythmic values. For example, C with dots 13456 is a whole note.
* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* Octave 5 (46). Put it before a note when octave 5 must be stated. Here the rise from B to C already identifies it.

#### Try it

Begin with the longer-value sign, 45 126 2, to establish quarter notes in this short example. An octave sign can be omitted for a second or third. Write B quarter (dots 2456) in octave 4, then D in octave 5. The third crosses into octave 5 without a new octave sign.

#### Answer in numbered dots

45 126 2 5 2456 156

#### If something is wrong

The rise from B4 to D5 is a third, so the note letter identifies the new octave without another octave sign.

### 5 Accidentals

An accidental goes before the note. If the note also needs an octave, the octave mark sits between the accidental and the note.

#### Worked example

Read E-flat. The flat comes first, then octave 4 and the E quarter cell.

45 126 2 126 5 1246

#### Music signs

* Sharp (146). Raises a note by a semitone.
* Flat (126). Lowers a note by a semitone.
* Natural (16). Restores the note to its unaltered form.
* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* F quarter (12456). Play F for one beat.

#### Try it

Begin with the longer-value sign, 45 126 2, to establish quarter notes. Dots 146 mark sharp. Dots 16 mark natural. Enter an accidental before the octave sign when both are needed. Write an F-sharp quarter (F quarter is dots 12456) in octave 4 followed by an F-natural quarter.

#### Answer in numbered dots

45 126 2 146 5 12456 16 12456

#### If something is wrong

Put sharp 146 or natural 16 before its note. When both appear, the octave sign sits between accidental and note.

### 6 Sixteenth notes

A note cell can have two rhythmic values. A complete measure can make the value clear. A short fragment can use a value sign to tell the reader.

#### Worked example

G with dots 12356 is a whole note after the longer sign or a sixteenth after the shorter sign. This example explicitly makes it a sixteenth.

6 126 2 5 12356

#### Music signs

* Longer values (45 126 2). Read the following cells as their longer rhythmic values. For example, C with dots 13456 is a whole note.
* Shorter values (6 126 2). Read the following cells as their shorter values. For example, C with dots 13456 is a sixteenth.
* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* C whole or sixteenth (13456). Use the meter or value sign to choose four quarter beats or one quarter of a beat.
* D whole or sixteenth (1356). The D has the same choice of lengths as C, with a different pitch cell.

#### Try it

Dots 6, 126, 2 select the shorter values. The C cell with dots 13456 can then mean a sixteenth. D sixteenth is dots 1356. Write C and D sixteenths in octave 4.

#### Answer in numbered dots

6 126 2 5 13456 1356

#### If something is wrong

The shorter-value prefix is 6 126 2. Check it before the octave sign and the two note cells.

### 7 Ties across measures

A tie sustains the pitch through the second note. Keep counting the measure boundary. For a tie over the barline, the repeated pitch is known from the first note.

#### Worked example

This example holds G4 through two whole notes. Read the two tie cells before the measure boundary.

5 12356 4 14 / 12356

#### Music signs

* Whole C (13456). Hold C for four quarter-note beats in these examples. The same dots can represent a sixteenth in the shorter-value group.
* Note tie (4 14). Put these cells after the first note to hold through the next note of the same pitch.
* G whole (12356). Hold G for four beats; this is the pitch in the worked example.

#### Try it

Dots 4, 14 after a note tie it to the same pitch. C whole is dots 13456 in the default longer values. Write middle C as a whole note tied across a measure to another whole C. Use / between measures when typing numbered dots.

#### Answer in numbered dots

5 13456 4 14 / 13456

#### If something is wrong

Put tie 4 14 after the first whole note. Use a slash between measures in numbered entry.

### 8 Work across the whole piano keyboard

The extreme ends of the piano have doubled octave signs. Each repeated dot is a separate cell. Use the longer-value sign to establish these quarter notes.

#### Worked example

This example moves from the lowest A on the piano to the highest C.

45 126 2 4 4 246 6 6 1456

#### Music signs

* Longer values (45 126 2). Read the following cells as their longer rhythmic values. For example, C with dots 13456 is a whole note.
* A quarter (246). Play A for one beat.
* C quarter (1456). Play C for one beat.
* Half rest (136). Be silent for two quarter-note beats.
* Octave 0 (4 4). Two separate dot 4 cells mark the small octave at the bottom of the piano.
* Octave 8 (6 6). Two separate dot 6 cells mark the top C on the piano.

#### Try it

Use two dot 4 cells for the sub octave and two dot 6 cells for the super octave. In 4/4 write A0 and C8 as quarters with a longer-value sign, then rest for a half. A quarter is 246, C quarter is 1456, and the half rest is 136.

#### Answer in numbered dots

45 126 2 4 4 246 6 6 1456 136

#### If something is wrong

The doubled octave signs are separate cells: 4 4 for A0 and 6 6 for C8.

### 9 Chord intervals

A chord starts with one pitch cell. A following interval adds another pitch with the anchor's duration. For a right-hand chord, start at the highest pitch and read downward.

#### Worked example

Read G4 plus E4. G is the anchor. Count G, F, E for the descending third.

45 126 2 5 1256 346

#### Music signs

* Longer values (45 126 2). Read the following cells as their longer rhythmic values. For example, C with dots 13456 is a whole note.
* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* Third (346). Read this after the anchor note. Count three letter names including the anchor. In the right hand count down; in the left hand count up.

#### Try it

Begin with the longer-value sign, 45 126 2, to establish the quarter-note duration. In the piano right hand, write the highest note, followed by intervals down to the lower notes. Dots 346 add the third below. Write a quarter-note chord with E4 (dots 1246) over middle C.

#### Answer in numbered dots

45 126 2 5 1246 346

#### If something is wrong

Start the right-hand chord with E4 and read the third 346 downward to C4.

### 10 Read a single bass line

Practise the low notes on their own before adding the other hand. In this exercise the bare single line gives a bass melody. In a two-hand arrangement the left-hand line begins with its hand sign.

#### Worked example

In this one-line example, hold G3 for four beats. Read octave 3 before G.

456 12356

#### Music signs

* Left-hand line (456 345). These two cells identify the left-hand line. Start it on a new line, then give the first note an octave.
* Octave 3 (456). Place this before the first bass note. This octave starts at the C below middle C.
* Whole C (13456). Hold C for four quarter-note beats in these examples. The same dots can represent a sixteenth in the shorter-value group.
* G whole (12356). Play G for four beats in this measure.
* E whole (12346). Play E for four beats in this measure.

#### Try it

In the first measure hold C3 for four beats. In the second measure hold E3 for four beats. Use octave 3 at the start of each measure.

#### Answer in numbered dots

456 13456 / 456 12346

#### If something is wrong

Give each measure its own octave 3 sign, 456; a slash separates the measures in numbered entry.

### 11 Both piano hands

Use the right-hand sign on line one and the left-hand sign on line two. Practise each line alone and count the same four beats in both lines. In the left-hand chords, count intervals upward.

#### Worked example

This example pairs a sustained G4 with C3 and G3. The fifth above C makes G in the left hand.

46 345 5 12356

456 345 456 13456 35

#### Music signs

* Right-hand line (46 345). These two cells identify the right-hand line. The note that follows still needs its own octave sign.
* Left-hand line (456 345). These two cells identify the left-hand line. Start it on a new line, then give the first note an octave.
* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.
* Octave 3 (456). Place this before the first bass note. This octave starts at the C below middle C.
* Whole C (13456). Hold C for four quarter-note beats in these examples. The same dots can represent a sixteenth in the shorter-value group.
* Fifth (35). Read this after the anchor note. Count five letter names including the anchor. In the left hand, a fifth above C gives G.
* Third (346). Read this after the anchor note. Count three letter names including the anchor. In the right hand count down; in the left hand count up.
* G whole (12356). Hold G for four beats in the worked example.

#### Try it

Begin the right hand with 46 345. Write C4, D4, E4 and F4 as quarter notes in measure 1, then G4, E4, D4 and C4 as quarters in measure 2. Press Enter for a new line. Begin the left hand with 456 345, then write C3 with a fifth above for measure 1 and C3 with a third above for measure 2. Each chord lasts four beats. Octave 3 is 456, C whole is 13456, the fifth is 35 and the third is 346.

#### Answer in numbered dots

46 345 5 1456 156 1246 12456 / 5 1256 1246 156 1456

456 345 456 13456 35 / 456 13456 346

#### If something is wrong

Use Enter for a second hand line. Right hand begins 46 345; left hand begins 456 345.

### 12 Two hands with changing rhythms

A separate rhythm dot extends the preceding note. Eighth notes take half a beat each. Practise counting both hands so that a rest in one hand can happen while the other sounds.

#### Worked example

The upper line holds C for one and a half beats, rests for half a beat, then holds C for two beats. The bass sounds for all four beats.

46 345 5 1456 3 1346 1345

456 345 456 13456 35

#### Music signs

* Rhythm dot (3). After a note or rest, add half its original length. A dotted quarter lasts one and a half beats.
* Eighth rest (1346). Be silent for half a quarter-note beat.
* Quarter rest (1236). Be silent for one quarter-note beat.
* D half (135). Play D for two beats.
* E eighth (124). Play E for half a beat.
* F eighth (1245). Play F for half a beat.
* C half (1345). Hold C for two beats in the worked example.

#### Try it

In the left hand, hold C3 with G3 through measure 1 and C3 with E3 through measure 2. In right-hand measure 1 write C4 dotted quarter, eighth rest and D4 half. In measure 2 write E4 and F4 eighths, G4 quarter, quarter rest and C4 quarter. Use dots 3 for the rhythm dot, 1346 for eighth rest, and 1236 for quarter rest.

#### Answer in numbered dots

46 345 5 1456 3 1346 135 / 5 124 1245 1256 1236 1456

456 345 456 13456 35 / 456 13456 346

#### If something is wrong

Keep the two hands on separate lines and align their measures. A separate dot 3 extends C4 quarter.

### 13 Tie selected chord tones

A tie can hold one chord tone while the other is played again. Put the note tie after the tone that continues. A chord tie is a different sign.

#### Worked example

Play G and E together twice, holding only E. The tie immediately follows the descending third in the first chord.

5 1256 346 4 14 1256 346 136

#### Music signs

* Third (346). Read this after the anchor note. Count three letter names including the anchor. In the right hand count down; in the left hand count up.
* Note tie (4 14). Put these cells after the first note to hold through the next note of the same pitch.
* Half rest (136). Be silent for two quarter-note beats.
* Chord tie (46 14). After the chord, tie all of its pitches into the next matching chord.

#### Try it

In 4/4 write two identical E4 and C4 quarter-note chords, then a half rest. In the first chord, place 4 14 after its C4 interval to hold only C4 and play E4 again on beat 2.

#### Answer in numbered dots

5 1246 346 4 14 1246 346 136

#### If something is wrong

Put 4 14 after only the C interval of the first chord; the E is played again.

### 14 Play a triplet with a left-hand chord

A triplet fits three equal notes in the time of two of that size. Three eighth-note triplets fit one quarter-note beat. Put the triplet prefix before the group.

#### Worked example

Count the G, E and C group evenly during beat one. The three quarter notes that follow start on beats two, three and four.

46 345 3 23 5 125 124 145 1456 156 1246

456 345 456 13456 35

#### Music signs

* Triplet (23). This sign before the first note makes the next three eighths occupy one beat.
* Dot 3 after a sign (3). A dot here separates the preceding sign from a cell starting with a left-column dot. It belongs to the sign boundary. A dot following a note or rest can instead extend its duration.
* C eighth (145). C for half an ordinary quarter-note beat before triplet timing is applied.
* D eighth (15). D for half an ordinary quarter-note beat before triplet timing is applied.
* E eighth (124). E for half an ordinary quarter-note beat before triplet timing is applied.

#### Try it

In 4/4 start the right hand with C4, D4 and E4 as eighth-note triplets. Use dots 23 before the first note of the group. Follow with quarter notes F4, G4 and C4. Hold C3 and G3 together for the whole measure in the left hand.

#### Answer in numbered dots

46 345 3 23 5 145 15 124 12456 1256 1456

456 345 456 13456 35

#### If something is wrong

Put triplet 23 before the octave and first eighth note; three triplet eighths fill one beat.

### 15 Shape a phrase with dynamics

A dynamic sets the loudness from that point. Piano means soft; forte means loud. Start the next note with an octave sign.

#### Worked example

The example starts with a soft G and repeats G loudly on beat three.

345 1234 5 1256 1256 345 124 5 1256 1256

#### Music signs

* Piano, soft (345 1234). Play softly from this point. Give the next note an octave sign.
* Forte, loud (345 124). Play loudly from this point. Give the next note an octave sign.
* Octave 4 (5). Place this before the first note to put it in the octave that starts at middle C.

#### Try it

Write C4 D4 E4 F4 as quarters in 4/4. Start piano with 345 1234, then change to forte with 345 124 before E4. Put dot 5 after each dynamic to identify octave 4. Listen for the louder third and fourth attacks.

#### Answer in numbered dots

345 1234 5 1456 156 345 124 5 1246 12456

#### If something is wrong

A dynamic changes loudness from its position. Give the next note an octave sign after p or f.

### 16 Use the sustain pedal with both hands

Pedal marks follow the musical timing across both hands. Use pedal down before the attack and pedal up after the attack cell where the release belongs.

#### Worked example

The bass C lasts two beats under pedal. Release at the attack of G. The right hand has four quarter notes.

46 345 5 1456 156 1246 12456

456 345 3 126 14 456 1345 1256 16 14 1246

#### Music signs

* Sustain pedal down (126 14). Place before the note at which the pedal goes down.
* Sustain pedal up (16 14). Place after the note at whose attack the pedal is released.
* Dot 3 after a sign (3). A dot here separates the preceding sign from a cell starting with a left-column dot. It belongs to the sign boundary. A dot following a note or rest can instead extend its duration.
* Rhythm dot (3). After a note or rest, add half its original length. A dotted quarter lasts one and a half beats.
* G eighth (125). G for half a beat.
* E half (1234). E for two beats.

#### Try it

In 4/4 play C4 D4 E4 F4 quarters in the right hand. In the left hand play C3 dotted quarter, G3 eighth, and E3 half. Put pedal down, 126 14, before C3. Put pedal up, 16 14, after G3. Listen for the right-hand C to sustain until the release.

#### Answer in numbered dots

46 345 5 1456 156 1246 12456

456 345 3 126 14 456 1456 3 125 16 14 1234

#### If something is wrong

Pedal down 126 14 comes before C3; pedal up 16 14 follows the G3 attack.

### 17 Write two rhythms in one hand

A full in-accord divides one staff's measure into two voices. Finish the first voice's rhythm, insert the divider, and count the second voice again from beat one. Octave 2 is dots 45 before the first low C.

#### Worked example

The right hand plays four G quarters while a lower C holds for the whole measure. The separate bass staff still begins at beat one.

46 345 5 1256 1256 1256 1256 126 345 456 13456

456 345 456 13456 35

#### Music signs

* Full-measure in-accord (126 345). Start a second voice at the beginning of the same measure and staff.
* Octave 2 (45). Place this before the first C2 or G2 in the bass.

#### Try it

Write both hands for two measures of 4/4. In the right hand write C4 D4 E4 F4 quarters above a held G3 in measure 1. In measure 2 write G4 E4 D4 C4 quarters above two halves, A3 then B3. In each measure put 126 345 between the voices. In the bass, hold C2 with G2 in measure 1 and C2 with E2 in measure 2.

#### Answer in numbered dots

46 345 5 1456 156 1246 12456 126 345 456 12356 / 5 1256 1246 156 1456 126 345 456 234 2345

456 345 45 13456 35 / 45 13456 346

#### If something is wrong

Full in-accord 126 345 starts the second voice again at beat 1 of the same measure.

### 18 Add a voice halfway through a measure

A partial in-accord starts an independent voice during a measure. The measure division marks where the shared opening ends. The partial in-accord divides the voices that begin at that point.

#### Worked example

Two C quarters are shared. Beginning on beat three, the top voice plays two D quarters while G holds for two beats.

46 345 45 126 2 5 1456 1456 46 13 5 156 156 5 2 456 1235

456 345 456 13456 35

#### Music signs

* Measure division (46 13). Mark the point before the independent voices begin.
* Partial in-accord (5 2). Return to the start of the divided section to read its other voice.
* Longer values (45 126 2). Read the following cells as their longer rhythmic values. For example, C with dots 13456 is a whole note.
* G half (1235). Hold G for two beats in the second voice.

#### Try it

Play right-hand C4, D4, E4 and F4 as quarters. Add a half-note G3 under E4 and F4 only. After D4, divide the measure with 46 13. Use 5 2 between the two branches of the second half. Begin with a larger-value sign, 45 126 2, to make the first half clear. Hold C3 and G3 in the left hand.

#### Answer in numbered dots

46 345 45 126 2 5 1456 156 46 13 5 1246 12456 5 2 456 1235

456 345 456 13456 35

#### If something is wrong

Measure division 46 13 starts the split; partial in-accord 5 2 returns to the split point.

### 19 Connect a phrase across a bar line

A bracket slur connects a phrase across several notes, including across a measure boundary. Place its opening before the first note and its close after the final note in the phrase.

#### Worked example

Connect the first three notes, C, D and E. The final F follows after the closing sign.

56 12 5 1456 156 1246 45 23 12456

#### Music signs

* Open bracket slur (56 12). Begin the connected phrase at the next note.
* Close bracket slur (45 23). End the phrase after the preceding note.

#### Try it

Write two bars of quarters. Use C4, D4, E4 and F4 followed by G4, E4, D4 and C4. Open the bracket slur with 56 12 before the first C4. Close it with 45 23 after G4, the first note of measure 2. Listen for where the connected five-note phrase ends.

#### Answer in numbered dots

56 12 5 1456 156 1246 12456 / 5 1256 45 23 1246 156 1456

#### If something is wrong

Open bracket slur 56 12 begins before the first C; 45 23 closes it after G in measure 2.

### 20 Articulate four quarter notes

Articulation signs come before the notes they affect. They shape attacks or release while you keep counting the written rhythm.

#### Worked example

Read four C quarters. Play the first short, accent the second, hold the third to its full length, and make the fourth especially short.

236 5 1456 46 236 1456 456 236 1456 6 236 1456

#### Music signs

* Staccato (236). Play the note short.
* Accent (46 236). Emphasize the attack.
* Tenuto (456 236). Give the note its full length.
* Staccatissimo (6 236). Play even shorter than ordinary staccato.
* Piano, soft (345 1234). Play softly from this point. Give the next note an octave sign.
* Dot 3 after a sign (3). A dot here separates the preceding sign from a cell starting with a left-column dot. It belongs to the sign boundary. A dot following a note or rest can instead extend its duration.

#### Try it

In the right hand, play C4 staccato, D4 accented, E4 tenuto, and F4 staccatissimo. Start C4 piano. The marks go before the note. Use 236, 46 236, 456 236 and 6 236 in that order. Hold a C3 and G3 chord in the left hand.

#### Answer in numbered dots

46 345 3 345 1234 3 236 5 1456 46 236 156 456 236 1246 6 236 12456

### 456 345 456 13456 35

#### If something is wrong

Put each articulation before its note, keeping all four quarter-note positions.

### 21 Finger each note of a chord

Fingering follows the note or interval it belongs to. Give the anchor's finger before its interval, then give the added pitch's finger after the interval.

#### Worked example

* In this example, finger 5 plays G and finger 1 plays the third below, E. The last cells fill the bar with rests.

5 1256 13 346 1 136 1236

#### Music signs

* Piano finger 5 (13). Use the little finger for the preceding pitch.
* Piano finger 1 (1). Use the thumb for the preceding pitch.
* Third (346). Read this after the anchor note. Count three letter names including the anchor. In the right hand count down; in the left hand count up.
* Half rest (136). Be silent for two quarter-note beats.
* Quarter rest (1236). Be silent for one quarter-note beat.

#### Try it

Play the right-hand quarter-note chord E4 and C4. Write E4 first and its finger 5 sign, dots 13. Add the descending third, dots 346, and then finger 1, dot 1, for C4. Fill the bar with a half rest and a quarter rest.

#### Answer in numbered dots

5 1246 13 346 1 136 1236

#### If something is wrong

The anchor's finger follows E4; the other finger follows interval 346 for C4.

### 22 Shape a phrase with hairpins

Hairpins mark gradual loudness changes. Enter the opening before the first affected note and the closing after the last. An opening is followed by a new octave sign for the next note.

#### Worked example

The four C quarters grow through beat two and soften through beat four. Follow the four hairpin signs in the cells.

345 14 5 1456 1456 345 25 345 145 5 1456 1456 345 256

#### Music signs

* Begin crescendo (345 14). Start getting louder.
* End crescendo (345 25). Finish the increase after this note.
* Begin diminuendo (345 145). Start getting softer.
* End diminuendo (345 256). Finish the decrease after this note.
* Dot 3 after a sign (3). A dot here separates the preceding sign from a cell starting with a left-column dot. It belongs to the sign boundary. A dot following a note or rest can instead extend its duration.

#### Try it

Play C4, D4, E4 and F4 as quarters in the right hand. Start crescendo with 345 14 before C4 and close with 345 25 after D4. Start diminuendo with 345 145 before E4 and close with 345 256 after F4. Mark octave 4 at both starts. Put a dot 3 after the right-hand sign before the first hairpin. Hold C3 and G3 for the measure in the left hand. Listen for the rise and fall.

#### Answer in numbered dots

46 345 3 345 14 5 1456 156 345 25 345 145 5 1246 12456 345 256

456 345 456 13456 35

#### If something is wrong

Match each opening hairpin with its close, and give the next note an octave after an opening.

### 23 Compose a four measure piano piece

This four-bar piece combines both hands, a change of dynamics, a held chord, pedal and an independent inner voice. Learn each hand first. Count each measure aloud and line up the hands at beat one.

#### Worked example

This one-bar review keeps a whole bass chord below the upper notes. Repeat the E and C chord under a chord tie, then play G and rest.

46 345 5 1246 346 46 14 1246 346 1256 1236

456 345 456 13456 35

#### Music signs

* Chord tie (46 14). Tie all tones of the chord through the next chord.
* Right-hand line (46 345). These two cells identify the right-hand line. The note that follows still needs its own octave sign.
* Left-hand line (456 345). These two cells identify the left-hand line. Start it on a new line, then give the first note an octave.
* Piano, soft (345 1234). Play softly from this point. Give the next note an octave sign.
* Forte, loud (345 124). Play loudly from this point. Give the next note an octave sign.
* Sustain pedal down (126 14). Place before the note at which the pedal goes down.
* Sustain pedal up (16 14). Place after the note at whose attack the pedal is released.
* Full-measure in-accord (126 345). Begin the lower voice on the same staff at beat one.
* Rhythm dot (3). After a note or rest, add half its original length. A dotted quarter lasts one and a half beats.
* Eighth rest (1346). Be silent for half a quarter-note beat.
* Quarter rest (1236). Be silent for one quarter-note beat.

#### Try it

In measures 1 and 2, use the melody and chords from Both piano hands. Start the right hand piano, then mark forte at the start of measure 2. In measure 3 tie the E4 and C4 quarter chord across beats 1 and 2, then play G4 quarter and take a quarter rest. In the left hand use C3 dotted quarter under pedal, release at G3 eighth, and play E3 half. In measure 4 write C4 dotted quarter, eighth rest and D4 half above a held G3 in the right hand. Hold C3 and G3 in the left hand. The Word course gives the worked example.

#### Answer in numbered dots

46 345 3 345 1234 5 1456 156 1246 12456 / 345 124 5 1256 1246 156 1456 / 5 1246 346 46 14 1246 346 1256 1236 / 5 1456 3 1346 135 126 345 456 12356

456 345 456 13456 35 / 456 13456 346 / 126 14 456 1456 3 125 16 14 1234 / 456 13456 35

#### If something is wrong

Read one hand and one measure at a time; count the tie, rest, pedal and in-accord before joining hands.

# Appendix E. Composition lessons and phrase reference

* Ctrl+Shift+N: Start New score and choose an instrument in Parts.
* Tab: Move to Create score.
* Space: Activate Create score. Start with “Writing notes, chords and rhythm with phrases” to hear what a typed description produces. For an instrument you already know, jump to its heading or to “Complete passages to enter and check.” Use empty measures when trying the examples.

## Writing notes, chords and rhythm with phrases

In the Composer you can write a passage the way you might describe it to another musician.

### Choose a local phrase form

Press Ctrl+D in Composer for Describe music to add or change. Each of these means a C4 quarter note: “measure 1 beat 1 C4 quarter note” sets its place, while “C4 qn” or “C4 /q” uses the visible Entry place. For a quick passage, write “quick m1 b1 C4q D4q”; each quick pitch or rest needs its own value letter. Within one ordinary phrase, “C4 quarter then D4 eighth” advances to D4 after C4. On Windows, “C4 D4 E4 G4 quarter notes” is a four-note sequence, while “C4 plus E4 plus G4 quarter” is one chord. A rest is “rest quarter”. A new line or semicolon starts another instruction at the visible Entry beat unless you give its beat, so use “measure 1 beat 1 C4 quarter; beat 2 D4 quarter” for two separate instructions.

You can also name a part, measure, beat, hand, staff and voice; add a dynamic such as mf, an articulation such as staccato, a quoted direction such as direction "dolce", or lyric "Sing" on a note. The sections below give the exact forms for tuplets, Nashville numbers, string and fret entry, harmonics, bends, tempo and other supported changes. Ties, slurs and pedals use the named note or passage controls explained below. Ctrl+Enter previews local wording; Ctrl+Shift+Enter applies only after you review it. Interpret with ChatGPT (Alt+I) is a separate optional action.

* Tab: Move to Describe music to add or change on Enter music. In an empty 4/4 measure, enter “measure 1 beat 1 G4 dotted quarter then E4 eighth then C4 half”.
* Ctrl+Enter: Preview the described music. Review changes should place G4 on beat 1, E4 halfway through beat 2, and C4 on beat 3. The three notes fill the bar.
* Tab: Move to Hear proposed score.
* Space: Activate Hear proposed score to check the result.
* Ctrl+Shift+Enter: Apply the reviewed proposal. A local preview works without an account.

### Pitches and starting positions

C4 is middle C. C3 is one octave lower and C5 one octave higher. Write a letter A through G, an accidental if needed, and an octave. Examples include F#4, Bb3, C##4 (also Cx4) and Cbb4.

You can write “C sharp four”, “B flat three”, “F natural four”, “C double sharp four”, “C double flat four” or “middle C”. Even if the score is in G major, write F#4 when you want F sharp. The key signature sets what appears on the staff.

Entry part is visible on Enter music. Starting position and options is closed by default. From Describe music, press Shift+Tab to reach Starting position and options, Space to open it, then Tab to Entry measure. Continue with Tab for Entry beat, Entry staff, Rhythm line — normally 1, and Default note duration. Press Ctrl+D to return to Describe music. A position in the phrase overrides these starting fields.

* Tab: Move through the revealed starting fields. Type a number in Entry measure or Entry beat.
* Alt+Down Arrow: Open a focused list.

Give a position in the phrase to override the field. “measure 2 beat 3” and “m2 b3” both mean the third beat of the second bar. Naming measure 2 alone keeps the visible Entry beat; add “beat 1” when you mean the start of that measure. You can use “bar” for “measure” or write “@2.5” for a beat. Lowercase b2 means beat 2. Uppercase B2 is a pitch.

You can name an existing part, such as “part Violin 1”, when more than one instrument is in the score.

* Ctrl+K: Type Add part, press Down Arrow, then Enter.
* In Add part: One part can have several independent rhythms. Write “staff 1 voice 2” or “staff 1 v2” for the second rhythm on that staff. Windows supports rhythm lines 1 through 8. On piano and harp, staff 1 is upper and staff 2 is lower. RH or right hand selects staff 1, and LH or left hand selects staff 2. Those words do not select the instrument.

You can spell out zero through nine after a full field name such as “string” or “fret”. Use digits for larger numbers and decimal beats. The meter determines the beat unit. In 6/8, a quarter note starting at beat 1 ends when beat 3 begins. In 4/4, that quarter note ends when beat 2 begins.

### Consecutive notes, chords and separate rhythms

Write “C4 then D4 then E4 eighth notes” for three successive eighth notes. “C4 D4 E4 eighth notes” gives the same sequence. Write “C4 plus E4 plus G4 half note” for a chord with a common start and length.

The plus sign and the word “together” also join pitches. “rest half note” gives that length of silence. For different successive lengths in one phrase, write “C4 quarter then D4 eighth”. A new line or semicolon starts another instruction but does not advance the beat: give its starting beat, as in “measure 1 beat 1 C4 quarter; beat 2 D4 eighth”.

A held bass note can begin at the same time as a quicker upper line. In an empty 4/4 piano measure, enter the following two lines in the same description.

measure 1 beat 1 left hand C3 whole note

measure 1 beat 1 right hand C4 plus E4 plus G4 half note then D4 quarter note then C4 quarter note

The review should show C3 sounding beneath the chord and both upper notes. On a single staff, give the long note voice 2 and the moving notes voice 1. A second note of different length at an occupied position needs its own rhythm line.

* Tab: Move to Edit selected event after choosing the applied note on Score.

### Note lengths and abbreviations

Whole, half, quarter, eighth, sixteenth (16th), 32nd, 64th and 128th are accepted. The equivalent British names are semibreve, minim, crotchet, quaver, semiquaver, demisemiquaver and hemidemisemiquaver, through the 64th. Thirty-second and sixty-fourth can also be written as two words. You may add “note” or “notes”.

In 4/4, “C4 for half a beat” gives an eighth note. “C4 for 1.5 beats”, “C4 for one and a half beats” and “C4 dotted quarter note” give the same duration. Each dot adds half the preceding addition. A dotted quarter lasts 1.5 beats and a double dotted quarter lasts 1.75.

Plain values extend to 128th, dotted values to 64th and double dotted values to 32nd. When a value cannot fit the exact timing grid, the preview asks you to choose another value.

Use wn, hn, qn, en and sn for whole through sixteenth. One or two dots after these abbreviations add one or two dots to the duration. The slash forms are /w, /h, /q, /e and /s. Put a space before a slash duration, as in “C4 /q.” for a dotted quarter note. In a phrase, “beat 2.5” is a starting position. “for 2.5 beats” is a length.

For compact entry, begin the phrase with “quick”. Try “quick m1 b1 C4q E4e re G4h” in an empty 4/4 measure. This gives C4 on beat 1, E4 on beat 2, an eighth rest at beat 2.5 and G4 on beat 3.

Use w, h, q, e or s immediately after each pitch or r. A dot after the length makes it dotted. Join simultaneous pitches with plus signs, as in C4+E4+G4q. On a fretted part, “quick 1-3q 2-1e re” gives two fingerings and a rest.

### Triplets, ties and pickup measures

For a triplet, try “measure 1 beat 1 C4 then D4 then E4 eighth notes triplet”. Three triplet eighths fill the time of two ordinary eighths.

* Ctrl+E: Open Enter notes to choose another tuplet ratio.
* Tab: Move to Show additional note options.
* Space: Activate Show additional note options. Check Use a tuplet and set Tuplet actual notes and Tuplet normal notes. Enter the value of one note in Duration. Check the proposed positions. For a repeating decimal subdivision, use enough digits to identify it, such as 1.66666667 for a quarter-note triplet position in 4/4.

A tie sustains the same pitch at the next written position. In Notes in selected note or chord, place one pitch per line. Add “tie” to the pitch that continues, for example “C4 tie”. Enter its matching continuation on the same staff and rhythm line and, for a fretted note, the same string.

The direct description box uses durations. The tie word belongs in the pitch lines of the note editor. For a slur connecting different notes, use Expression over passage on Score.

A pickup, or anacrusis, is a short opening measure.

* Ctrl+Shift+Tab: Move from the description on Enter music to Score.
* Ctrl+K: Type Score settings, press Down Arrow, then Enter.
* In Score settings: Set Pickup length in quarter notes, 0 for none. Half a quarter-note unit (0.5) gives an eighth-note pickup.
* Tab: Move to Preview change.
* Enter: Preview the pickup change and review its timing before applying.
* Ctrl+Shift+Enter: Apply the reviewed pickup. The pickup occupies measure 1.

### Naming a piano chord or writing its voicing

“C4 major chord quarter” creates a quarter-note C major chord rooted on C4. For an inversion or a particular spacing, list the pitches, as in “E4 plus G4 plus C5 quarter”. An extended chord can use a slash bass. “C4 maj9/E3 chord quarter” puts E3 below the C major ninth harmony. A basic chord name needs a root octave. An extension or slash bass may supply octave 4 for an unqualified root.

Piano chord qualities include major, minor, diminished, augmented, sus2, sus4, 7, major seventh, minor seventh, diminished seventh and half diminished. The added-note and extended qualities are 6, minor sixth, add9, minor add9, add11, 9, major ninth, minor ninth, 11 and 13. Altered dominant choices are 7b5, 7#5, 7b9, 7#9 and 7#11.

Common equivalents include maj, min or m, dim, aug, maj7 or major7, min7 or m7 or minor7, dim7, m7b5, dominant seventh or dominant7, sixth, m6, suspended second, suspended fourth, maj9, m9 and m(add9).

* Ctrl+E: Open Enter notes; Chord symbol accepts a label such as C or Am. To hear a particular voicing, supply the notes or use a supported chord phrase.

### Nashville number chord phrases

Set Nashville major tonic for number chords in Score settings before entering a numbered chord:

* Ctrl+K: Open Composer commands, type Score settings, press Down Arrow, then Enter.
* Tab: Move to Nashville major tonic for number chords and choose an explicit major tonic.
* Enter: Preview the settings change after moving to Preview change.
* Ctrl+Shift+Enter: Apply the reviewed tonic setting.

A written key signature alone does not choose a Nashville tonic for Composer.

In Describe music, Nashville 1 chord quarter resolves to the tonic chord; Nashville 6m chord quarter resolves to its sixth-degree minor chord; Nashville 5/7 chord quarter uses the seventh degree in the bass. Piano requires an octave, such as Nashville 1 chord octave 4 quarter. Existing named guitar shapes determine the playable voicing when available.

* Ctrl+Enter: Preview the exact pitches and resolved chord symbol.
* Ctrl+Shift+Enter: Apply only after the preview matches the intended harmony and register.

### Dictating or correcting an instruction

* Tab: Move to Start dictation on Enter music.
* Space: Activate Start dictation. Windows transcribes what you say into the description.
* Tab: Move to Stop dictation.
* Space: Activate Stop dictation.
* Escape: End active dictation.

Read the transcript. Speech recognition can hear “C” as “see” or “four” as “for”. Correct the spelling, octave, duration and punctuation in the text field.

* Ctrl+Enter: Preview the corrected description.
* Ctrl+S: Save the project with its unfinished description.
* Ctrl+E: Open Enter notes to set pitch and duration explicitly if a local phrase remains rejected after you read and edit the words identified after “Direct entry does not understand”. A measure must exist before a typed passage can occupy it. If the message mentions overlap, check the part, staff, start and rhythm line. The entire group stays outside the applied score until its proposal is accepted.
* Ctrl+E: In Enter notes, use Remove last entered note or Close entry (keep unfinished notes) to revise a waiting group.
* Ctrl+E: Reopen Enter notes to resume.

If you switch to a connected interpretation, you may be asked to clarify a musical choice.

* F6: Read a clarification question in ChatGPT conversation.
* F5: Focus Your reply to ChatGPT.
* Enter: Send the reply to ChatGPT.
* Shift+Enter: Insert a new line in the reply.
* Tab: Move to Start a new composition request to begin separately.
* F1: Explain the focused field.
* Ctrl+Tab: Return to Enter music and the phrase you were editing.
* Ctrl+Shift+Tab: Return to Enter music.

## Guitar chord shapes and playing techniques

A guitarist can specify the exact strings for a chord or ask for a named shape.

* Tab: Move to Describe music to add or change after choosing the fretted instrument in Entry part.
* Ctrl+Enter: Preview the sounding pitches and fingerings.
* Ctrl+Shift+Enter: Apply after checking the intended instrument and register in the review.

### String numbers, tuning and capo

* Read each pair as string number followed by fret. On guitar, 6-3 means play fret 3 of the sixth string, and 4-0 means play string 4 open. Type “string 6 fret 3” or use the pair. Separate simultaneous pairs with commas or plus signs.
* Ctrl+E: Open Enter notes and choose the instrument’s string-and-fret option under Choose notes by.

Set the chosen string and fret and use Add chosen string and fret for each tone.

* Enter: Add the collected tones as one chord.

In Part settings on Score, Open strings lists pitches for string 1 first. Guitar has six strings. Four-string Bass normally uses G2 D2 A1 E1, with sounding E1 on open string 4. Ukulele uses A4 E4 C4 G4 in high-G tuning or A4 E4 C4 G3 in low-G tuning. Ukulele tuning preset lets you select either or enter four custom pitches.

Check Fretted instrument capo before entering notes. If a phrase gives both fret and pitch, they must agree with that tuning and capo.

Choose Write fretted instrument as tablature in Part settings when you want TAB. Guitar and bass staff notation writes a note an octave above sounding pitch and records the octave transposition. Ukulele stays at sounding pitch. For example, enter E1 for the low open bass E even when the staff export will show E2. Bass, the four-string instrument, is a different choice from a bass singer in a vocal quartet.

### Chord changes, strums and picking patterns

Try “measure 1 beat 1 G chord downstrum for 2.5 beats then upstroke repeat chord for 1.5 beats” in an empty 4/4 measure on standard guitar. It gives two attacks. “repeat chord”, “same chord” and “again” refer to the preceding chord in that description and part. For a written reattack after a long chord, give the repeated chord its own duration. A tie continues the first attack.

The words downstrum, down strum, downstroke and strum down select the downward stroke. Upstrum, up strum, upstroke and strum up reverse it. The alternate spellings downsturm and upsturm are recognized. A named six-string shape needs standard E4 B3 G3 D3 A2 E2 tuning. With a capo, write “G chord shape quarter” to specify the physical G shape measured from the capo. For another tuning, bass or ukulele, supply the string-fret pairs you intend.

* Ctrl+K: Type Guitar or ukulele pattern, press Down Arrow, then Enter.
* In Guitar or ukulele pattern: Choose the part, Pattern type and Length of each pattern step. Enter one string and fret per line in Played strings and frets, then fill Pattern for one complete measure. For eight eighth-note slots in 4/4, “D - D U - U D U” uses downstrokes, upstrokes and rests. For ukulele, “4 3 2 1 4 3 2 1” picks one string in each slot. A plus joins strings picked together, as in 4+1. Check Palm mute the pattern if wanted, then preview a passage with room for the complete pattern.

### Named guitar shapes

The following are the 45 names in the Windows local catalog. Type a name followed by “chord” and a length, as in “Am(add9) chord quarter”. Each line below gives the fingered strings from low string to high string. An omitted string stays silent. To change a single finger, enter your own pairs instead of the name.

#### Major and minor shapes

* G. 6-3, 5-2, 4-0, 3-0, 2-3, 1-3.
* C. 5-3, 4-2, 3-0, 2-1, 1-0.
* D. 4-0, 3-2, 2-3, 1-2.
* A. 5-0, 4-2, 3-2, 2-2, 1-0.
* E. 6-0, 5-2, 4-2, 3-1, 2-0, 1-0.
* Am. 5-0, 4-2, 3-2, 2-1, 1-0.
* Dm. 4-0, 3-2, 2-3, 1-1.
* Em. 6-0, 5-2, 4-2, 3-0, 2-0, 1-0.
* F. 6-1, 5-3, 4-3, 3-2, 2-1, 1-1.
* Bm. 5-2, 4-4, 3-4, 2-3, 1-2.

#### Seventh chords

* G7. 6-3, 5-2, 4-0, 3-0, 2-0, 1-1.
* C7. 5-3, 4-2, 3-3, 2-1, 1-0.
* D7. 4-0, 3-2, 2-1, 1-2.
* A7. 5-0, 4-2, 3-0, 2-2, 1-0.
* E7. 6-0, 5-2, 4-0, 3-1, 2-0, 1-0.
* B7. 5-2, 4-1, 3-2, 2-0, 1-2.
* Cmaj7. 5-3, 4-2, 3-0, 2-0, 1-0.
* Am7. 5-0, 4-2, 3-0, 2-1, 1-0.
* Em7. 6-0, 5-2, 4-2, 3-0, 2-3, 1-0.
* Gmaj7. 6-3, 5-2, 4-0, 3-0, 2-0, 1-2.
* Dmaj7. 4-0, 3-2, 2-2, 1-2.
* Dm7. 4-0, 3-2, 2-1, 1-1.
* Amaj7. 5-0, 4-2, 3-1, 2-2, 1-0.
* Emaj7. 6-0, 5-2, 4-1, 3-1, 2-0, 1-0.
* Fmaj7. 4-3, 3-2, 2-1, 1-0.

#### Suspended and added-note shapes

* Dsus2. 4-0, 3-2, 2-3, 1-0.
* Dsus4. 4-0, 3-2, 2-3, 1-3.
* Asus2. 5-0, 4-2, 3-2, 2-0, 1-0.
* Asus4. 5-0, 4-2, 3-2, 2-3, 1-0.
* Cadd9. 5-3, 4-2, 3-0, 2-3, 1-3.
* Gadd9. 6-3, 5-2, 4-0, 3-2, 2-0, 1-3.
* Dadd9. 5-5, 4-4, 3-2, 2-3, 1-0.
* Aadd9. 5-0, 4-2, 3-4, 2-2, 1-0.
* Eadd9. 6-0, 5-2, 4-4, 3-1, 2-0, 1-0.
* Am(add9). 5-0, 4-2, 3-4, 2-1, 1-0.
* Dm(add9). 5-5, 4-3, 3-2, 2-5, 1-5.
* Em(add9). 6-0, 5-2, 4-4, 3-0, 2-0, 1-0.

#### Ninths, altered chords and slash basses

* Cmaj9. 5-3, 4-2, 3-4, 2-3, 1-3.
* Cmaj9/E. 6-0, 5-3, 4-5, 3-4, 2-3, 1-0.
* Em9. 6-0, 5-2, 4-0, 3-0, 2-0, 1-2.
* D9. 5-5, 4-4, 3-5, 2-5, 1-5.
* C/E. 6-0, 5-3, 4-2, 3-0, 2-1, 1-0.
* G/B. 5-2, 4-0, 3-0, 2-0, 1-3.
* D/F#. 6-2, 4-0, 3-2, 2-3, 1-2.
* E7#9. 6-0, 5-7, 4-6, 3-7, 2-8.

### Bends, slides, trills and vibrato

On a fretted part, try “string 2 fret 16 quarter bend whole step release”. The note starts at its ordinary pitch, rises a whole step and returns. For a note already bent when struck, write “string 2 fret 16 quarter pre-bend half step release”. Supported bend amounts are half a step and a whole step. Omit “release” to leave the note raised.

“string 3 fret 4 quarter slide to fret 6” reaches the destination within the written duration. “string 3 fret 4 quarter trill to fret 6” alternates the two notes. For a trill on a piano or another pitched part, use pitches, as in “C4 quarter trill to D4”. For violin, “A4 half vibrato” adds slight vibrato, and “A4 half wide vibrato” asks for a wider movement.

* Ctrl+E: Open Enter notes and set Vibrato under Show additional note options. Enter from a pitch control, or Space on Add note to score (Enter), adds the pitched note with vibrato directly. Press Ctrl+Alt+Enter to inspect it in Reader; Ctrl+2 focuses Notes and chords and Ctrl+P plays the approximation. Optional Review before adding to score uses Preview change and Ctrl+Shift+Enter.

For two timed notes joined on a string, try “string 1 fret 3 for 0.5 beats then hammer on to fret 5 for 0.5 beats”. With standard tuning this joins G4 to A4. “string 1 fret 5 for 0.5 beats then pull off to fret 3 for 0.5 beats” reverses the two frets.

“slide up to fret 5” and “slide down to fret 3” join notes in the stated direction. Hammer-on and hammeron, or pull-off, hammer off and hammer-off, are accepted spellings.

* Ctrl+E: Open Enter notes to set the connection in fields.
* Tab: Move to Connection from preceding guitar note after checking Show additional note options. Choose hammer-on, pull-off or slide for the second note. It must follow an ordinary single note on the same part, staff, rhythm line and string. A hammer-on goes higher and a pull-off lower. A connection can cover at most two octaves. Read both onsets in the review. You can also change the connection later with Edit selected event.

### Natural and artificial harmonics

A harmonic needs a base and a touching point. Try “string 1 fret 0 natural harmonic touch fret 12 for 1.5 beats”. On standard guitar the open string is E4 and its harmonic sounds E5. To keep a fretted base, write “string 1 fret 3 artificial harmonic touch fret 15 for 1.5 beats”. Here the base is G4, the touch is twelve frets above that base and the result is G5.

The supported distances above the base are 12 frets for an octave, 7 or 19 for an octave plus a fifth, and 5 or 24 for two octaves. “touching fret”, “touch at fret” and “node fret” can name the touching point.

* Ctrl+K: Type Add guitar harmonic, press Down Arrow, then Enter.
* In Add guitar harmonic: Choose Harmonic type and Harmonic string, then set Harmonic base fret, Harmonic touching fret and Harmonic duration.
* Tab: Move to Preview harmonic.
* Space: Activate Preview harmonic. Check all three values in the review, including the sounding pitch.

## Arranging parts and marking a score

When the music needs another instrument, a change of meter, a second verse or an expression across several bars, start from the applied score.

* Ctrl+Tab: Move forward through Composer pages.
* Ctrl+Shift+Tab: Move back through Composer pages.
* Tab: Move to Applied score reading on Score, then select the part and position for the change.
* Ctrl+Alt+R: Open all applied music as ordinary readable text.

### Choosing instruments and hearing the balance

* Ctrl+Shift+N: Open New score and its Parts templates for four separate vocal lines. SATB choir starts with Soprano, Alto, Tenor and Bass. Barbershop quartet gives Tenor, Lead, Baritone and Bass. String quartet provides two violins, viola and cello. Each part begins empty, ready for its own notes.
* Ctrl+K: Type Add part, press Down Arrow, then Enter.
* In Add part: Choose its Instrument and Part name. Up to 16 parts can share the score. A flute or clarinet part can be read from a supported outside score, even though the Composer offers no dedicated authoring type for either instrument. Renaming a voice or keyboard part changes its label. Its instrument type still determines the available notation, entry fields and practice sound.
* Ctrl+K: Type Part settings, press Down Arrow, then Enter.
* In Part settings: You can set the Upper or single staff clef, volume, mute or solo, and a guitar sound where offered. The clef governs written placement and preserves the entered sounding pitch. To hear selected parts together, solo those parts and choose All parts in Playback part.
* Ctrl+P: Play the inclusive range set by First playback measure and Last playback measure.
* Escape: Stop Composer playback. The Composer plays the chosen written measures once. A Reader performance can follow supported written repeats.
* Ctrl+K: Type Remove part, press Down Arrow, then Enter.
* In Remove part: Check the notes that would be removed before applying the proposal. Keep at least one part.
* Ctrl+Z: Undo an applied score change outside a text field.
* Ctrl+Y: Redo that applied score change.
* Ctrl+S: Save the complete working project, including pending entry.
* Alt+F, then X: Choose Editable SpeakTab project in Save as type for a separate editable arrangement.
* Tab: Move to Read score in SpeakTab on the Composer toolbar to hear the applied changes in the Reader.
* Space: Activate Read score in SpeakTab. Open it again after another edit to refresh the Reader copy.
* Ctrl+2: Return to the main Reader while keeping Composer open.
* Alt+Tab: Switch back to the main Reader.

### Copying, transposing and changing measures

* Ctrl+K: Type Measure tools, press Down Arrow, then Enter.
* In Measure tools: Choose the Operation. For Copy measures, select First measure and Last measure, choose one instrument or All parts in Apply music operation to, and give the copy destination. Use an empty destination for the music being copied. For Insert measures, give the first measure and insertion count.
* Insert and Delete measures shift the shared bar numbers for all instruments. Read the proposed range before you apply.

For Transpose passage, enter the change in semitones. A positive value raises pitches and a negative value lowers them. Twelve semitones make an octave. Supplied fretted notes must still fit their strings and frets. Named unpitched drum sounds keep their identities. If you also want a different key signature, set it separately.

* Tab: Move to Delete selected event after choosing the note or chord on Score.
* Space: Activate Delete selected event to preview. The equivalent direct phrases include “delete selected note”, “remove selected event” or simply “delete selected”. An exact internal event ID can follow “delete event” or “remove event”. To remove only one pitch from a chord, edit the event’s pitch lines.

For the opening time and key signature, press Ctrl+Shift+T in Composer. Choose Time signature: beats per measure, Time signature: beat unit, and Key signature, then activate Preview change and press Ctrl+Shift+Enter after checking the review. Score settings also holds Title, Beats in each measure, Beat unit, Key signature, Quarter notes per minute and Number of measures. Projects can hold 1 to 500 measures. For a change from one bar onward, choose Set measure directions or signature in Measure tools. Set the first measure, meter numerator and denominator, new tempo or key. Zero inherits an existing meter or tempo.

Check that the music still fits after a meter change. Start repeat, End repeat and Total plays at repeat end are written into the score. Direction at first measure can hold a written instruction.

* Ctrl+Enter: Preview a basic tempo phrase such as “set tempo to 96 bpm” or “tempo 96” entered in the description. Use digits from 20 to 300 quarter notes per minute. For a change over time, try “slow from 88 to 64 over measures 1 through 2”, or “speed up from 64 to 96 over measures 3 through 4”. Create the measures first. The ending tempo applies to all instruments until another tempo change.

### Loudness, articulation, pedal and written directions

For a note at moderate volume, write “C4 quarter mf”. For a short, accented or sustained attack, add an articulation. The local words are staccato, staccatissimo, tenuto, accent, accented, strong accent, strong-accent and marcato. Use one articulation and one dynamic per event.

* Ctrl+E: Open Enter notes. Ctrl+Alt+D focuses Dynamic and opens Show additional note options. Tab from there reaches Articulation. Ctrl+Alt+W focuses Written direction or note in the same group. These markings belong to the note added with Enter. A note’s written duration still occupies its full rhythmic place even when a staccato makes the sound end early.

The softer dynamic symbols are p through pppppp, with each extra p softer. The louder series runs from f through ffffff. mp means mezzo piano and mf means mezzo forte.

For accented or changing attacks you can enter sf, sfp, sfpp, fp, rf, rfz, sfz, sffz, fz, pf or sfzp. Use n for niente. A marking carries forward on its staff until changed. For a piano part, “dynamic piano” explicitly requests a soft dynamic. “Piano” on its own can identify the instrument.

The corresponding words include pianississimo, pianissimo, mezzo piano, mezzo forte, forte, fortissimo, fortississimo, soft, softly, loud, loudly, sforzando or sforzato, rinforzando or rinforzato, fortepiano, sforzando piano, sforzato piano and niente. For example, “A4 half fortissimo” marks the note ff. A written symbol can be more specific than the difference you hear in practice playback. The export retains the symbol.

To change loudness gradually, enter “crescendo from beat 1 to beat 2” or “get louder from beat 1 to beat 2”. Without specific levels the crescendo moves from p to f and the diminuendo or “get softer” goes the other way. You can give both measures and add “from mp to f”.

* Ctrl+K: Type Expression over passage, press Down Arrow, then Enter for a pedal, slur or precise range.
* In Expression over passage: Set the expression, part, staff, start and end. Crescendo and diminuendo take Starting dynamic and Ending dynamic. A piano pedal sustains notes. A slur joins note onsets in its selected rhythm line. Select an existing span in Expression to edit when you need to change or remove it.

For a written instruction on one note, use Ctrl+Alt+W in Enter notes or type a direction with straight quotation marks, as in measure 1 beat 1 C4 quarter mf direction "dolce". The local description requires those straight quotation marks. Words, direction, instruction and marking can introduce the quoted text. For a direction at the start of a bar, choose Measure tools > Set measure directions or signature > Direction at first measure. For a marking across several notes, use Expression over passage. A performer can interpret “rubato” or “breathe” even where a practice sound plays the ordinary written rhythm.

### Sharing syllables and verses among singers

For one word on a single onset, write C4 quarter lyric "Sing". A local phrase places the word in verse 1. Use a separate onset for each new syllable. A chord takes one lyric at its start.

* Ctrl+L: Open Lyrics at selected note after choosing the note on Score for a second verse or divided word. Choose Verse, type the Word or syllable and set Syllable within word. A complete word is Single.
* Use Begin, optional Middle and End for successive pieces of a word. Clearing a verse’s text at that note removes only that verse’s word there.

If a syllable is held across new notes, check Word continues over later notes on the first syllable and leave its later lyric boxes blank. The extender tells the singer to continue the syllable. Each following pitch still needs its own note. To copy words to other singers who have matching rhythms, apply both the source words and destination notes first.

* Tab: Move to Copy lyrics to aligned voices on Score.
* Space: Activate Copy lyrics to aligned voices. Choose Copy lyrics from voice, destination singers and the verse. Matching notes on rhythm line 1 must have the same measure, beat and duration. Review any request to replace existing words. The preview uses wordless voices, so check copied words by reading those notes.

### Bowed strings and harp pedals

A violin starts in treble clef, a viola in alto and a cello in bass. A cello can also use a part-wide tenor clef. Enter their sounding pitches and choose a clef in Part settings for the notation you need.

For a violin phrase, try “measure 1 beat 1 A4 half mp”, then “beat 3 B4 quarter staccato” on a new line. For viola, C3 half and G3 half fill a 4/4 bar. For cello, C2 and G2 are both in the lower register commonly written in bass clef.

* Ctrl+K: Type String or harp markings, press Down Arrow, then Enter.
* In String or harp markings: For violin, viola or cello, set Bow direction and choose Pitch to mark in this note or chord before assigning a string and finger to that pitch. Finger 0 means open. Violin string numbers 1 through 4 correspond to E, A, D and G. For viola and cello the order is A, D, G and C. Leave No bow mark or Unspecified when you do not want a marking. Optional written playing direction can carry “arco” or another instruction.

For a harp part, choose Write a seven pedal setting at this position in the same dialog. Its pedal order is D, C, B, E, F, G, A. Each pedal takes minus 1 for flat, 0 for natural or 1 for sharp. Preview all seven values. A pedal diagram records the player’s setting. Enter the sounding pitches separately on the appropriate upper or lower staff.

### Drum sounds, simultaneous hits and timpani

* Ctrl+E: Choose Percussion sound in Enter notes for a Percussion part. You can also write a sound name directly in the description. “Bass Drum 1 plus Closed Hi-Hat quarter note” sounds two instruments together. “beat 2 Acoustic Snare quarter note” places a new attack on beat 2. Names also accept hyphens, underscores and spaces interchangeably. Kick, kick drum and bass drum mean Bass Drum 1. Snare and snare drum mean Acoustic Snare. Closed hat and hi hat mean Closed Hi-Hat, and open hat means Open Hi-Hat. To enter a pattern of distinct strokes, specify its separate hits and rhythm.

The names below can be chosen in Percussion sound or used in a phrase. They are grouped here by the instrument you might be looking for.

Kick, snare and hand sounds include Acoustic Bass Drum, Bass Drum 1, Side Stick, Acoustic Snare, Electric Snare and Hand Clap.

The toms are Low Floor Tom, High Floor Tom, Low Tom, Low-Mid Tom, Hi-Mid Tom and High Tom. The hats are Closed Hi-Hat, Pedal Hi-Hat and Open Hi-Hat.

The cymbals are Crash Cymbal 1, Crash Cymbal 2, Ride Cymbal 1, Ride Cymbal 2, Chinese Cymbal, Splash Cymbal and Ride Bell.

Other drum and bell sounds include Hi Bongo, Low Bongo, Mute Hi Conga, Open Hi Conga, Low Conga, High Timbale, Low Timbale, High Agogo, Low Agogo, Tambourine and Cowbell.

For other percussion, the names are Vibraslap, Cabasa, Maracas, Short Whistle, Long Whistle, Short Guiro, Long Guiro, Claves, Hi Wood Block, Low Wood Block, Mute Cuica, Open Cuica, Mute Triangle and Open Triangle.

Choose Timpani for a pitched line. For example, enter “measure 1 beat 1 C2 half note mf then G2 half note f” to fill a 4/4 bar. A written roll or sticking direction may tell the performer how to play. To hear separate attacks in practice, enter the intended hits.

* On Score, press Ctrl+Alt+Enter to open a separate Reader window. There, press Ctrl+Shift+I to inspect available drum sound labels and sticking evidence.

### Entering and checking experimental Braille music

Use this route when you want to type music Braille yourself. In the Composer:

* Ctrl+K: Open Composer commands and type Braille.
* Enter: Open Braille music.

Choose Compose with Braille. In Braille music cells or numbered dots, you can enter numbered dots or paste six-dot Unicode Braille with the input options clear. To type chords on the computer keyboard:

* Tab: Move to Use six-key Braille input.
* Space: Activate Use six-key Braille input.

F, D, S, J, K and L represent dots 1 through 6. The cell enters when you release the last dot. For a display that sends computer Braille text, select Use computer Braille input.

For piano or harp, start at beat 1 and enter one line per hand, with dots 46 345 before the right-hand line and 456 345 before the left. Give both hands the same number of measures. Begin the first note of each measure with its octave sign. Use a blank Braille cell or a slash in numbered dots between measures. Dots 126 345 mark a full-measure in-accord for an independent rhythm on that staff.

For a single-staff instrument, use one line. For guitar staff notation, clear Write fretted instrument as tablature in Part settings and use the guitar’s written octave. Guitar and violin chord intervals read downward. Cello intervals read upward.

* Tab: Move to Hear passage.
* Space: Activate Hear passage to hear your entry. Stop passage audio ends playback. Play the last complete note as you type gives optional feedback.
* Tab: Move to Show entered Braille cells while the Braille editor is open.
* Space: Activate Show entered Braille cells to inspect your entry. Choose Save entered music as BRF if you want those exact cells in a file. When you are ready to add the passage, choose Preview Braille passage. The editor closes and Review changes shows the proposed music.
* Ctrl+Shift+Enter: Apply the previewed Braille music and clear the entry draft.
* Ctrl+S: Save the project.
* Tab: Move to Translate MusicXML to Braille music while the Braille editor is open.
* Space: Activate Translate MusicXML to Braille music.
* Ctrl+K: Open Composer commands, find Braille music, then choose Compose with Braille to reopen the editor. Open the .musicxml, .xml or .mxl score. In Translated Braille music, Use computer Braille display switches to BRF cells.
* Tab: Move to Save translated music as BRF.
* Space: Activate Save translated music as BRF when you want a file. Some notation cannot be represented. Read any message identifying unsupported details. Check experimental output against the source or a worked example.
* Use Braille music reading lessons or Braille music checked exercises from Guided tutorials to compare your entries with known examples.

## Harmonica tab reference

In ten-hole diatonic harmonica tab, a number identifies a hole, a plus sign or no sign means blow, a minus sign means draw, and a vertical bar separates measures. The letter r means a rest. Use the key printed on your instrument.

* In the Reader, press Ctrl+N to create a new text tab for harmonica symbols.

Type Harmonica tab on the first line and Harmonica key: C on the second, replacing C with your instrument's key. Put the hole numbers below, such as +4 -4 | +5 r -5.

* Ctrl+Enter: Read the typed tab.
* Ctrl+Shift+V: Paste copied tab text instead of typing it.

If SpeakTab asks for a key, choose Key printed on the harmonica and activate Import and read. Check pitches and bends against the source and your instrument. Tab without written durations receives practice beats, not verified rhythm.

## Complete passages to enter and check

Press Alt+W to return to an open Composer project, or Ctrl+Shift+N to start New score. Choose one passage below and create or open a score with the named instrument.

* Tab: Move to Describe music to add or change on Enter music. Type the musical instructions on separate lines in their printed order.
* Ctrl+Enter: Preview the passage.
* Ctrl+Shift+Enter: Apply after comparing each onset and length with the description. Composer returns to Score with focus in Applied score reading.
* Ctrl+P: Play the applied music.
* Escape: Stop playback of the applied music.

### Piano melody above a held bass

measure 1 beat 1 left hand C3 whole note

measure 1 beat 1 right hand C4 plus E4 plus G4 for 1.5 beats

beat 2.5 E4 eighth note

beat 3 D4 16th note

beat 3.25 E4 16th note

beat 3.5 F4 quarter note

beat 4.5 C4 eighth note

Read the lower staff first. C3 lasts all four beats. On the upper staff the opening chord lasts one and a half beats. E4 starts on beat 2.5, D4 on beat 3, E4 on beat 3.25, F4 on beat 3.5 and the final C4 on beat 4.5. The last eighth note ends at the barline.

C3 whole note plus C4 E4 G4 1.5 beats gives two lengths to one phrase. Use the separate left-hand and right-hand lines above. If both rhythms belong on the upper staff, replace left hand with staff 1 voice 2 and right hand with staff 1 voice 1. Adding voice 2 does not change the pitch or instrument.

### Guitar strums and a harmonic

measure 1 beat 1 G chord downstrum for 1.5 beats

beat 2.5 upstrum repeat chord for 1 beat

beat 3.5 upstrum repeat chord for 0.5 beats

beat 4 downstrum repeat chord for 0.5 beats

beat 4.5 upstrum repeat chord for 0.5 beats

measure 2 beat 1 string 1 fret 0 natural harmonic touch fret 12 for 1.5 beats

beat 2.5 C chord for 2.5 beats

Listen for five attacks in the first measure, on beats 1, 2.5, 3.5, 4 and 4.5. Each of the last three lasts half a beat. In measure 2, the open first string touched at fret 12 sounds E5 for one and a half beats. The C chord fills the remaining two and a half beats.

Alternative single-line entry: measure 1 beat 1 downstroke 6-3, 5-2, 4-0, 3-0, 2-3, 1-3 for two and a half beats then upstroke repeat chord for one and a half beats. It fills a 4/4 bar with two attacks. It is a different rhythm from the five-attack example above.

### A sung line with changing dynamics

Choose a Voice part, or a clearly named singer using the Voice instrument type. Enter sounding note names and octaves, not guitar string-fret pairs. A singer and the guitar accompaniment must be separate parts. In imported vocal music the reader presents notes and octaves without guitar string labels; lyrics appear only when supplied by the source.

Use this 4/4 example in an empty Voice part. Each lyric belongs to one note. Start with a soft complete word, increase the level, then give a stronger final attack:

measure 1 beat 1 C4 quarter dynamic piano direction "breathe before the phrase" lyric "Sing"

beat 2 D4 quarter mp lyric "a"

beat 3 E4 quarter mf lyric "new"

beat 4 G4 quarter sfz lyric "song"

Alternative vocal markings use the same complete symbol list, including pppppp, ffffff, sfpp, rfz, fp, pf and n. For example A4 half pp lyric "Stay", or A4 half fortissimo lyric "Stay". Use a new event for a new syllable or new attack; do not give several different lengths to a single chord event. The complete list is in:

[Loudness, articulation, pedal and written directions](#loudness-articulation-pedal-and-written-directions)

### Four-string bass

measure 1 beat 1 string 4 fret 0 half mf then string 3 fret 2 half

On standard four-string Bass tuning G2 D2 A1 E1, string 4 fret 0 sounds E1; string 3 fret 2 sounds B1. Set tuning and capo before the notes. Five- or six-string bass is not an authoring type.

### Ukulele with high G

measure 1 beat 1 4-0, 3-0, 2-0, 1-3 for 2 beats then upstrum repeat chord for 2 beats

In high-G tuning A4 E4 C4 G4, string 4 is G4, not the lowest sounding string. The supplied pairs form a C chord. Low-G tuning changes string 4 to G3; check Part settings before entering the same fingering.

### Violin with articulation

measure 1 beat 1 A4 half mp direction "arco"; beat 3 B4 quarter staccato; beat 4 C5 quarter tenuto

A4 sounds for the first two beats at mezzo piano, followed by a short B4 on beat 3 and a sustained C5 on beat 4. The word “arco” tells the violinist to use the bow.

### Viola in alto clef

measure 1 beat 1 C3 half p direction "dolce"; beat 3 G3 half mf

Viola uses sounding octaves. In Windows its default clef is alto. Changing a clef does not transpose the entered sound. The written dolce instruction means a gentle style; playback retains the explicit p and mf levels.

### Cello in bass clef

measure 1 beat 1 C2 half pp; beat 3 G2 half mp direction "espressivo"

C2 sounds softly for the first two beats. G2 begins on beat 3, marked mezzo piano. The direction “espressivo” belongs to G2 in the written score.

### Harp with two staves

measure 1 beat 1 staff 2 C3 whole note; measure 1 beat 1 staff 1 C4 plus E4 plus G4 whole note mf direction "let ring"

Listen for C3 in the bass with the C major chord above it. Both last all four beats. The upper chord carries the written direction “let ring”.

* Ctrl+K: Type String or harp markings, press Down Arrow, then Enter.
* In String or harp markings: Set the seven pedals in D, C, B, E, F, G, A order. The diagram records the pedal positions. The pitches are the ones you entered.
