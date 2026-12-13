using System;
using System.Linq;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed partial class ReaderForm
    {
        private ToolStripMenuItem saveFileMenu, editCompositionMenu, correctMusicMenu,
            matchChordsMenu, repairNotesMenu;

        private void RefreshFileCommandAvailability()
        {
            bool reading = HasReading();
            bool musicXml = MusicXmlLoader.CanImportComposition(currentPath) &&
                !System.String.IsNullOrWhiteSpace(currentPath) && System.IO.File.Exists(currentPath);
            if (saveFileMenu != null) saveFileMenu.Visible = reading;
            if (editCompositionMenu != null) editCompositionMenu.Enabled = musicXml;
            if (correctMusicMenu != null) correctMusicMenu.Enabled = musicXml && beatChart != null && PositionCount() > 0;
            if (matchChordsMenu != null) matchChordsMenu.Enabled = beatChart != null &&
                !System.String.IsNullOrWhiteSpace(currentPath) && IsGuitarProPath(currentPath);
            if (repairNotesMenu != null) repairNotesMenu.Enabled = reading;
        }
        // Round 2 rereview RM-02: OrganizeFileMenu overwrote the
        // AccessibleDescription that ShortcutAccess.Menus had just built
        // ("Menu keys Alt F, then X. ..."), dropping the route a screen
        // reader announces. Keep the existing route sentence (if any) in
        // front of the new description; Menus()/ApplyToMenu rebuild it
        // from the stored original either way.
        private static string KeepRoute(ToolStripMenuItem item, string sentence)
        {
            string existing = item.AccessibleDescription ?? "";
            if (existing.StartsWith("Menu keys ", StringComparison.Ordinal) ||
                existing.StartsWith("菜单键 ", StringComparison.Ordinal))
            {
                int cut = existing.IndexOf(". ", StringComparison.Ordinal);
                if (cut < 0) cut = existing.IndexOf("。", StringComparison.Ordinal);
                if (cut >= 0) return existing.Substring(0, cut + 1) + " " + sentence;
            }
            return sentence;
        }

        private void OrganizeFileMenu(ToolStripMenuItem file, ToolStripMenuItem navigate,
            ToolStripMenuItem repairAnother)
        {
            var layout = (FileCommandDropDown)file.DropDown;
            var commands = layout.Items.OfType<ToolStripMenuItem>()
                .ToDictionary(item => Char.ToUpperInvariant(item.Text[item.Text.IndexOf('&') + 1]));
            foreach (var separator in layout.Items.OfType<ToolStripSeparator>().ToArray())
            {
                layout.Items.Remove(separator);
                separator.Dispose();
            }
            layout.Items.Clear();

            // Capture .72 shortcut identities before replacing old type-specific entries.
            commands['O'].Text = "&Open file...";
            commands['O'].AccessibleName = "Open file";
            commands['O'].AccessibleDescription = KeepRoute(commands['O'], "Open a score, saved reading, score project, PDF or scanned image.");
            // Keep the stored shortcut identity for Save reading while using the
            // clearer File menu label. Ctrl+S is handled by the Reader even when
            // this menu entry is hidden because no reading is open.
            commands['S'].Text = "&Save file...";
            saveFileMenu = commands['S'];
            commands['S'].AccessibleName = "Save file";
            commands['S'].AccessibleDescription = KeepRoute(commands['S'],
                "Save the current reading as a Text, Word, Markdown, HTML or textual Braille file. The original music file is unchanged.");
            // My readings remains available through its established Alt+F,G
            // route and any assigned shortcut, but is no longer in the File menu.
            layout.KeepMnemonic(commands['G']);
            Disposed += delegate { commands['G'].Dispose(); };
            foreach (char key in "V36AM")
            {
                layout.KeepMnemonic(commands[key]);
                var legacy = commands[key];
                Disposed += delegate { legacy.Dispose(); };
            }

            commands['R'].AccessibleDescription =
                "Repair the currently open score with AI in SpeakTab. The original music is preserved.";
            commands['Z'].AccessibleDescription =
                "Prepare a correction request for the ChatGPT website. Copy or save the prepared prompt and return the corrected music to SpeakTab.";
            commands['4'].AccessibleDescription =
                "Open an editable correction copy of the imported music. The source file remains unchanged.";
            // The reading-text review is no longer a visible File action. Its
            // original Ctrl+R key was captured before reorganizing the menu.
            var readingReview = commands['X'];
            readerShortcutActions.Single(a => a.Item == readingReview).Id =
                "Ask or correct reading text (Ctrl+R)";
            Disposed += delegate { readingReview.Dispose(); };

            var export = NewMenuItem("Export music files... (&7)", Keys.None,
                async delegate { await ChooseReadingExport(); });
            export.Name = "FileExport";
            export.AccessibleName = "Export music files";
            export.AccessibleDescription = "Menu keys Alt F, then 7.";
            var findMusic = NewMenuItem("&Find music...", Keys.None,
                delegate { ShowFindTabs(null, true); });
            findMusic.Name = "FileFindMusic";
            findMusic.AccessibleName = "Find music";
            findMusic.AccessibleDescription = "Menu keys Alt F, then F. Search tabs, chord charts and notation scores together by artist or title.";
            var otherMusic = FileGroup(layout, commands, "Find tabs or notation; import web music", '8', "FQ", "Q");
            layout.KeepMnemonic(commands['D']);
            LegacyMenuDropDown.Attach(otherMusic).Keep('D', commands['D']);
            var repairGroup = FileGroup(layout, commands, "PDF and score repair", '9', "R1Z4K");
            repairGroup.AccessibleDescription = AppLocale.Text("reader.repair.description",
                "Menu keys Alt F, then 9. Repair means assisted recovery or correction of imported music.");
            correctMusicMenu = commands['4'];
            repairNotesMenu = commands['K'];
            var repairAliases = LegacyMenuDropDown.Attach(repairGroup);
            repairAliases.Keep('A', commands['A']);
            repairAliases.Keep('M', commands['M']);
            // E is the visible Edit as composition key. Give other-file repair
            // its own clear action under PDF and score repair instead.
            repairAnother.Text = "Repair a&nother file with AI...";
            repairAnother.AccessibleDescription =
                "Choose a separate file to repair with AI. The currently open reading is unchanged.";
            repairGroup.DropDownItems.Add(repairAnother);
            var import = NewMenuItem("&Import tab from web address...", Keys.None, delegate { ImportWebTab(); });
            import.AccessibleName = "Import tab from web address";
            import.AccessibleDescription = "Menu keys Alt F, then 8, then I.";
            otherMusic.DropDownItems.Add(import);
            // Keep Alt+F,2 as an older route while the visible command moves to
            // Navigate and the open Composer tab. The same Alt+W key stays active.
            layout.KeepMnemonic(commands['2']);
            commands['2'].Text = "Return to open Composer (&W)";
            navigate.DropDownItems.Add(commands['2']);
            var clipboardGroup = FileGroup(layout, commands, "Use tabs and chord charts from the clipboard", '0', "NPBC");
            // Keep the original shortcut identities and access letters while
            // giving the two distinct actions accurate visible names.
            commands['C'].Text = "Mat&ch copied chords to score";
            matchChordsMenu = commands['C'];
            commands['C'].AccessibleName = "Match copied chords to score";
            commands['C'].AccessibleDescription = "Match copied chord changes to a timed six-string Guitar Pro score. This does not attach a reference file.";
            commands['L'].Text = "Manage reference fi&le...";
            commands['L'].AccessibleName = "Manage reference file";
            commands['L'].AccessibleDescription = KeepRoute(commands['L'], "Add or remove one separate tab, score, chord or lyric reference file for written ChatGPT and the AI teacher.");
            // E belongs exclusively to Edit as composition. Build it with
            // that letter before the File menu is reorganized.
            commands['E'].Text = "&Edit as composition...";
            commands['E'].Name = "FileEditComposition";
            commands['E'].AccessibleDescription =
                "Menu keys Alt F, then E. Open an editable copy of the current MusicXML score after an import review. Ctrl+Alt+E opens the same action.";
            editCompositionMenu = commands['E'];
            layout.Items.AddRange(new ToolStripItem[] {
                commands['O'], commands['S'], export, new ToolStripSeparator(),
                commands['J'], commands['E'], commands['D'],
                findMusic, otherMusic,
                repairGroup,
                clipboardGroup,
                commands['L'], new ToolStripSeparator(), commands['I']
            });
            file.DropDownOpening += delegate { RefreshFileCommandAvailability(); };
        }

        private static ToolStripMenuItem FileGroup(FileCommandDropDown layout,
            System.Collections.Generic.Dictionary<char, ToolStripMenuItem> commands, string title, char key, string members,
            string topLevelAliases = null)
        {
            var group = new ToolStripMenuItem(title + " (&" + key + ")") {
                AccessibleName = title, AccessibleDescription = "Menu keys Alt F, then " + key
            };
            foreach (char member in members)
            {
                var command = commands[member];
                if(topLevelAliases==null || topLevelAliases.IndexOf(member)>=0)
                    layout.KeepMnemonic(command);
                group.DropDownItems.Add(command);
            }
            return group;
        }

        private async System.Threading.Tasks.Task ChooseReadingExport()
        {
            int choice = ReadingFormatDialog.ChooseExport(this, "Export music files",
                "MusicXML from Guitar Pro (.musicxml)",
                "MIDI for playback (.mid)",
                "Braille music from MusicXML (.brf)");
            switch (choice)
            {
                case 0: await ExportOpenGuitarProAsMusicXml(); break;
                case 1: ExportReadingMidi(); break;
                case 2:
                    BrailleMusicForm.TranslateMusicXmlForReader(this,reopeningSavedReading?savedOriginalScorePath:currentPath);
                    break;
            }
        }
    }

    public sealed partial class ScoreComposerForm
    {
        private void ChooseCompositionExport()
        {
            int choice = ReadingFormatDialog.ChooseExport(this, "Export composition",
                "MusicXML score (.musicxml)",
                "Guitar Pro and MusicXML scores (.gp and .musicxml)",
                "MIDI for playback (.mid)");
            switch (choice)
            {
                case 0: Try(Export); break;
                case 1: Try(ExportGuitarPro); break;
                case 2: ExportCompositionMidi(); break;
            }
        }
    }
}
