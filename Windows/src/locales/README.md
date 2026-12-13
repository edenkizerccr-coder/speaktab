# SpeakTab interface catalogs

English source text is always the stored original. Italian text is applied
when a window is shown, so switching back to English restores the original
text and keeps saved keyboard-shortcut paths working.

There are four UTF-8 catalogs, each a tab-separated file with one
`key<TAB>Italian` row per entry:

| File | Use |
| --- | --- |
| `it-IT.tsv` | Semantic keys for text that contains runtime values, such as `{0}` or a file name. Each key must match a key used in the C# source. |
| `it-IT.ui.tsv` | English menu labels, control labels and menu descriptions. Add a row here to translate ordinary interface text without changing C# code. |
| `it-IT.explain.tsv` | Read-only explanations in setting dialogs. Kept separate because a dialog title and its explanation can be the same English words. |
| `it-IT.welcome.tsv` | The ten Welcome guide pages, indexed by page number. |

Omit ampersands and an automatically appended single-letter access suffix
from `it-IT.ui.tsv` keys, and omit ampersands from their Italian values. For
example, the menu caption `Open file... (&O)` uses the key `Open file...`;
SpeakTab adds the access letter (`&O`) to the Italian text automatically. If
the Italian text does not contain that letter, the caption ends with `(&O)`
so the existing Alt route still works.

## Menu descriptions

A menu description has the form `Menu keys Alt S, then R, then P. Explanation
text.` SpeakTab translates the route mechanically and looks up the explanation
in `it-IT.explain.tsv`, then in `it-IT.ui.tsv`. A translated setting note
therefore translates the matching menu description too.

## Current coverage

The Reader menu labels and every menu description are translated, together
with the Settings explanations, the Welcome frame and topics, the playback
settings dialog, the shortcut editor, the command palette frame and the part
chooser. Dialog controls are translated when their window is shown, so a
dialog needs catalog rows but no new C# code.

Instrument sound names in the playback dialog intentionally stay in English:
they are stored values used to choose a sound, not display-only text. Help and
tutorials remain in English. All ten Welcome guide pages are translated.

## Check a change

Build, then run the Italian inventory probe:

```powershell
powershell -ExecutionPolicy Bypass -File .\src\Build.ps1
powershell -ExecutionPolicy Bypass -File .\Check.ps1 -Probes ItalianUiProbe
```

The probe checks that every Reader menu label is translated, that menu
descriptions and setting explanations are translated, and that English is
restored exactly when the language is switched back.
