using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessibleGuitarTabReader
{
    public sealed class BrowserAddressForm : EscapeDialog
    {
        public BrowserAddressForm(string address)
        {
            Text = "Browser page requested"; AccessibleName = Text; Size = new Size(780, 270); StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10);
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) }; Controls.Add(panel);
            panel.Controls.Add(new Label { Text = "Windows was asked to open this address. Use Alt+Tab to reach your browser. If no page opened, copy the address below into your browser. For results inside SpeakTab, use Search with AI.", AutoSize = true, MaximumSize = new Size(730, 0) });
            var text = new TextBox { Text = address, ReadOnly = true, Dock = DockStyle.Fill, AccessibleName = "Requested browser address" }; panel.Controls.Add(text);
            var row = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            var copy = new Button { Text = Loc.T("Copy address"), AutoSize = true }; copy.Click += delegate { try { Clipboard.SetText(address); copy.Text = "Address copied"; } catch (Exception ex) { MessageBox.Show(this, ex.Message, Loc.T("Copy address")); } };
            var close = new Button { Text = "Return to results", DialogResult = DialogResult.OK, AutoSize = true }; row.Controls.Add(copy); row.Controls.Add(close); panel.Controls.Add(row); AcceptButton = close; CancelButton = close;
        }
    }

    public sealed class AiSongSearchForm : EscapeDialog
    {
        private readonly ChatGptPlanClient client = new ChatGptPlanClient();
        private readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        private readonly TextBox queryBox, keyBox, status;
        private readonly ComboBox modeBox, modelBox;
        private readonly Button searchButton, signInButton;
        private readonly string constraints;
        private bool loadingModels;
        public List<SongSearchHit> Results { get; private set; }
        public string SearchQuery { get { return queryBox.Text.Trim(); } }

        public AiSongSearchForm(string query, string requestedMaterial, string selectedUrl, string sourceDomain)
            : this(query, requestedMaterial, selectedUrl, sourceDomain, null) { }

        public AiSongSearchForm(string query, string requestedMaterial, string selectedUrl, string sourceDomain, IEnumerable<string> failedUrls)
        {
            Text = "AI song search"; AccessibleName = Text;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(800, 540); MinimumSize = Size;
            Font = new Font("Segoe UI", 10); KeyPreview = true;
            constraints = "Requested material: " + requestedMaterial + ". " +
                (String.IsNullOrEmpty(sourceDomain) ? "Search across several music sites. " : "Search this source: " + sourceDomain + ". ") +
                (String.IsNullOrEmpty(selectedUrl) ? "" : "Find an available file or copyable notation for the song on this selected page, including alternate publishers: " + selectedUrl + ". ") +
                "Use live web search. Only report source URLs returned by the search or actually opened. Prefer individual files. Do not download anything yet.";
            if (failedUrls != null)
                constraints += "\nThese addresses already failed in the reader. Find different versions; do not return these pages or file links:\n" + String.Join("\n", new List<string>(failedUrls).ToArray());
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, Padding = new Padding(14) };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layout);
            layout.Controls.Add(new Label { Text = "AI searches the web and returns source pages to your results list. Select a result there and choose Download and open. This uses your connected AI account; web search availability depends on the selected model and account.", AutoSize = true, MaximumSize = new Size(740, 0) });
            layout.Controls.Add(new Label { Text = "Song or artist to find:", AutoSize = true });
            queryBox = new TextBox { Text = query, Dock = DockStyle.Fill, AccessibleName = "AI song or artist search" }; layout.Controls.Add(queryBox);
            var connection = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            modeBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200, AccessibleName = "AI connection" };
            modeBox.Items.AddRange(new object[] { "ChatGPT connection", "My OpenAI API key" });
            connection.Controls.Add(modeBox);
            signInButton = new Button { Text = "Connect ChatGPT", AutoSize = true, AccessibleName = "Connect ChatGPT for AI song search" };
            connection.Controls.Add(signInButton); layout.Controls.Add(connection);
            var keyRow = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            keyRow.Controls.Add(new Label { Text = "API key, if used:", AutoSize = true });
            keyBox = new TextBox { Width = 340, UseSystemPasswordChar = true, AccessibleName = "OpenAI API key for this search session only" };
            keyRow.Controls.Add(keyBox); layout.Controls.Add(keyRow);
            var modelRow = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            modelRow.Controls.Add(new Label { Text = "Model:", AutoSize = true });
            modelBox = new ComboBox { Width = 420, AccessibleName = "Model for AI song search" }; modelRow.Controls.Add(modelBox); layout.Controls.Add(modelRow);
            status = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, AccessibleName = "AI song search progress and errors" };
            layout.Controls.Add(status);
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            searchButton = new Button { Text = "Search with AI", AutoSize = true, AccessibleName = "Search live sources with AI and return a list" };
            var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            actions.Controls.Add(searchButton); actions.Controls.Add(cancel); layout.Controls.Add(actions);
            AcceptButton = searchButton; CancelButton = cancel;
            modeBox.SelectedIndexChanged += async delegate {
                keyBox.Enabled = modeBox.SelectedIndex == 1;
                modelBox.Items.Clear(); modelBox.Text = "";
                modelBox.DropDownStyle = modeBox.SelectedIndex == 0 ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;
                if (modeBox.SelectedIndex == 1) modelBox.Text = "gpt-6-luna";
                if (modeBox.SelectedIndex == 0 && Visible && client.IsConnected) await LoadModelsAsync();
            };
            modeBox.SelectedIndex = 0;
            signInButton.Click += async delegate {
                signInButton.Enabled = false;
                try { status.Text = Loc.T("Complete sign-in in your browser, then return here."); await client.SignInAsync(lifetime.Token); if (!IsDisposed) { modeBox.SelectedIndex = 0; await LoadModelsAsync(); } }
                catch (OperationCanceledException) { }
                catch (Exception ex) { if (!IsDisposed) { status.Text = Loc.T("Could not connect. ") + ex.Message; status.Focus(); } }
                finally { if (!IsDisposed) signInButton.Enabled = true; }
            };
            searchButton.Click += async delegate { await SearchAsync(); };
            Shown += async delegate { queryBox.Focus(); if (client.IsConnected) await LoadModelsAsync(); else status.Text = Loc.T("Connect ChatGPT, or choose your API key. Your existing reader connection is reused when available."); };
            FormClosed += delegate { lifetime.Cancel(); keyBox.Text = ""; };
        }

        private async Task LoadModelsAsync()
        {
            if (loadingModels) return;
            loadingModels = true; searchButton.Enabled = false;
            try
            {
                status.Text = Loc.T("Loading models for the connected ChatGPT account.");
                var models = await client.ListModelsAsync(lifetime.Token);
                if (IsDisposed || modeBox.SelectedIndex != 0) return;
                modelBox.Items.Clear(); foreach (var model in models) modelBox.Items.Add(model);
                if (modelBox.Items.Count > 0) modelBox.SelectedIndex = 0;
                status.Text = models.Count > 0 ? Loc.T("Connected. Choose a model and Search with AI.") : Loc.T("No models were returned. Reconnect or use an API key.");
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { if (!IsDisposed) status.Text = Loc.T("Could not load models. ") + ex.Message; }
            finally { loadingModels = false; if (!IsDisposed) searchButton.Enabled = true; }
        }

        private async Task SearchAsync()
        {
            if (String.IsNullOrWhiteSpace(queryBox.Text)) { status.Text = Loc.T("Enter a song or artist."); queryBox.Focus(); return; }
            if (modeBox.SelectedIndex == 0 && (!client.IsConnected || !(modelBox.SelectedItem is ChatGptPlanModel)))
            { status.Text = Loc.T("Connect ChatGPT and select a model first."); status.Focus(); return; }
            if (modeBox.SelectedIndex == 1 && String.IsNullOrWhiteSpace(keyBox.Text)) { status.Text = Loc.T("Enter your API key first."); keyBox.Focus(); return; }
            searchButton.Enabled = false; modeBox.Enabled = false; signInButton.Enabled = false;
            status.Text = Loc.T("Searching music sources with AI."); status.Focus();
            try
            {
                string prompt = "User song/artist request: " + queryBox.Text.Trim() + "\n" + constraints;
                string model = modeBox.SelectedIndex == 0 ? ((ChatGptPlanModel)modelBox.SelectedItem).Slug : modelBox.Text;
                string response;
                using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token))
                {
                    timeout.CancelAfter(TimeSpan.FromMinutes(2));
                    response = modeBox.SelectedIndex == 0 ? await client.SearchSongsAsync(model, prompt, timeout.Token) :
                        await ApiKeyAiClient.SearchSongsAsync(keyBox.Text, model, prompt, timeout.Token);
                }
                if (IsDisposed) return;
                Results = SongSearchAi.Parse(response);
                if (Results.Count == 0) { status.Text = Loc.T("AI returned no usable, sourced page links. Try a song title or another model. Nothing was downloaded."); return; }
                DialogResult = DialogResult.OK; Close();
            }
            catch (OperationCanceledException) { if (!IsDisposed) status.Text = Loc.T("Search cancelled or timed out. Nothing was downloaded."); }
            catch (Exception ex) { if (!IsDisposed) { status.Text = Loc.T("AI web search could not complete. ") + ex.Message + Loc.T("\r\nIf web search is unavailable for this account/model, choose another available model or use a source page. Nothing was downloaded."); status.Focus(); } }
            finally { if (!IsDisposed) { searchButton.Enabled = true; modeBox.Enabled = true; signInButton.Enabled = true; } }
        }
    }

    public sealed class SongDownloadChoiceForm : EscapeDialog
    {
        public SongDownloadLink SelectedLink { get; private set; }
        public bool SavePageText { get; private set; }
        public SongDownloadChoiceForm(SongDownloadPage page)
        {
            Text = "Choose the music to save"; AccessibleName = Text; StartPosition = FormStartPosition.CenterParent;
            Size = new Size(800, 420); Font = new Font("Segoe UI", 10);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); Controls.Add(layout);
            layout.Controls.Add(new Label { Text = (String.IsNullOrEmpty(page.ChartText) ? "No readable chart text was found on this page. " : "Page text checked: " + page.Material + ". " + (page.Material == "Chord chart" ? "No picking or strumming pattern was found. " : "")) + "Choose a linked file, or save the checked page text when available. Linked files are checked separately.", AutoSize = true, MaximumSize = new Size(750, 0) });
            var list = new ListBox { Dock = DockStyle.Fill, AccessibleName = "Downloadable file links found on the source page", HorizontalScrollbar = true };
            foreach (var link in page.Links) list.Items.Add(link); if (list.Items.Count > 0) list.SelectedIndex = 0; layout.Controls.Add(list);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            var download = new Button { Text = "Download selected file", AutoSize = true, Enabled = list.Items.Count > 0 };
            download.Click += delegate { SelectedLink = list.SelectedItem as SongDownloadLink; if (SelectedLink != null) { DialogResult = DialogResult.OK; Close(); } };
            var text = new Button { Text = "Save " + (page.Material ?? "page text"), AutoSize = true, Enabled = !String.IsNullOrEmpty(page.ChartText) };
            text.Click += delegate { SavePageText = true; DialogResult = DialogResult.OK; Close(); };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            actions.Controls.Add(download); actions.Controls.Add(text); actions.Controls.Add(cancel); layout.Controls.Add(actions);
            AcceptButton = download.Enabled ? download : text; CancelButton = cancel;
        }
    }

    public sealed class SongDownloadRecoveryForm : EscapeDialog
    {
        public string SelectedAction { get; private set; }
        public SongDownloadRecoveryForm(string title, string reason, bool hasNext)
        {
            Text = "Choose another way to get this song"; AccessibleName = Text;
            Size = new Size(820, 400); MinimumSize = Size; StartPosition = FormStartPosition.CenterParent; Font = new Font("Segoe UI", 10);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); Controls.Add(layout);
            var message = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, AccessibleName = "Download problem and recovery options",
                Text = title + "\r\n\r\n" + reason + "\r\n\r\n" + Loc.T("No file was saved. This result is marked as failed. You can select another result, ask AI for different links, or open the source page. If the browser shows selectable notation, copy it and use Paste copied tab in the reader.") };
            layout.Controls.Add(message);
            var row = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill }; layout.Controls.Add(row);
            string[] names = { "Select &next result", "Find &other sources with AI", "Open source &page", "Paste page &text", "&Return to results" };
            string[] actions = { "next", "ai", "browser", "paste", "return" };
            for (int i = 0; i < names.Length; i++)
            {
                string action = actions[i]; var button = new Button { Text = names[i], AutoSize = true, Enabled = i != 0 || hasNext };
                button.Click += delegate { SelectedAction = action; DialogResult = DialogResult.OK; Close(); };
                row.Controls.Add(button); if (i == 4) { CancelButton = button; AcceptButton = button; }
            }
            Shown += delegate { message.Focus(); message.Select(0, 0); };
        }
    }
}
