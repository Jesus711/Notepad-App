using System.Text;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private Font textBoxFont;
        private Font uiFont;
        private Font tabFont;

        private int tabWidth = 240;
        private int tabHeight = 40;
        private int MIN_CHARACTERS_FOR_TAB = 7;
        private StringBuilder measurement_string = new StringBuilder();

        private bool changedTheme = false;

        private Size lastWindowSize;

        private float lastZoomFactor = 1f;

        private int hoverIndex = -1;
        private Dictionary<string, TabPage> openedFiles = new Dictionary<string, TabPage>();
        private Dictionary<TabPage, int> fileStates = new Dictionary<TabPage, int>();
        private Dictionary<TabPage, bool> modified = new Dictionary<TabPage, bool>();

        // May add StringComparer.OrdinalIgnoreCase to make Text.txt and text.txt the same file
        public Form1(string[] args)
        {
            InitializeComponent();
            tabControl1.TabPages.Clear();

            string prevOpenFiles = Properties.Settings.Default.OpenFiles;

            textBoxFont = Properties.Settings.Default.Font;
            uiFont = Properties.Settings.Default.UIFont;
            tabFont = Properties.Settings.Default.TabFont;

            this.StartPosition = FormStartPosition.Manual;

            lastWindowSize = Properties.Settings.Default.LastWindowSize;
            this.Size = lastWindowSize;

            this.WindowState = (FormWindowState)Properties.Settings.Default.lastWindowState;
            this.Location = Properties.Settings.Default.lastLocation;

            MIN_CHARACTERS_FOR_TAB = Properties.Settings.Default.MIN_CHARACTERS;
            ToolStripLabel label = new ToolStripLabel("Tab Title Length");
            ToolStripComboBox comboBox = new ToolStripComboBox();
            comboBox.AutoSize = true;
            comboBox.Font = uiFont;
            comboBox.FlatStyle = FlatStyle.Standard;
            comboBox.DropDownHeight = 200;

            for (int i = 1; i <= 25; i++)
            {
                comboBox.Items.Add(i);
            }

            comboBox.SelectedIndex = MIN_CHARACTERS_FOR_TAB - 1;
            comboBox.SelectedIndexChanged += ComboBox_SelectedChanged;
            editToolStripMenuItem.DropDownItems.Add(label);
            editToolStripMenuItem.DropDownItems.Add(comboBox);

            updateMeasurementString(0);

            bool showLineNumbers = Properties.Settings.Default.ShowLineNumbers;
            string tabAlignment = Properties.Settings.Default.Alignment;


            switch (tabAlignment)
            {
                case "Top":
                    tabControl1.Alignment = TabAlignment.Top;
                    topToolStripMenuItem.Checked = true;
                    tabControl1.Multiline = false;

                    break;
                case "Left":
                    tabControl1.Alignment = TabAlignment.Left;
                    leftToolStripMenuItem.Checked = true;
                    tabControl1.Multiline = true;

                    break;
                case "Bottom":
                    tabControl1.Alignment = TabAlignment.Bottom;
                    bottomToolStripMenuItem.Checked = true;
                    tabControl1.Multiline = false;

                    break;
                case "Right":
                    tabControl1.Alignment = TabAlignment.Right;
                    rightToolStripMenuItem.Checked = true;
                    tabControl1.Multiline = true;
                    break;

                default:
                    tabControl1.Alignment = TabAlignment.Top;
                    topToolStripMenuItem.Checked = true;
                    tabControl1.Multiline = false;
                    break;
            }
            showLineNumbersToolStripMenuItem.Checked = Properties.Settings.Default.ShowLineNumbers;
            statusStrip1.Visible = Properties.Settings.Default.showStatusBar;
            showStatusBarToolStripMenuItem.Checked = Properties.Settings.Default.showStatusBar;

            // Shortcuts
            saveNoteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            openNoteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            newNoteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;

            topToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Up;
            leftToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Left;
            bottomToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Down;
            rightToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Right;

            // Removes the Image and Check Margin from Drop menu items that have no need for them
            var fileMenu = fileToolStripMenuItem.DropDown as ToolStripDropDownMenu;
            if (fileMenu != null)
            {
                fileMenu.ShowImageMargin = false;
                fileMenu.ShowCheckMargin = false;
            }
            var editMenu = editToolStripMenuItem.DropDown as ToolStripDropDownMenu;
            if (editMenu != null)
            {
                editMenu.ShowImageMargin = false;
                editMenu.ShowCheckMargin = false;
            }



            if (!string.IsNullOrEmpty(prevOpenFiles))
            {
                string[] files = prevOpenFiles.Split('|');
                foreach (string file in files)
                {
                    if (File.Exists(file))
                    {
                        TabPage tab = createNewTab(file);
                        openedFiles[file] = tab;
                    }
                }
            }
            else
            {
                TabPage tab = createNewTab();
            }

            if (args != null && args.Length > 0)
            {
                string filePath = args[0];
                checkFileSupported(filePath);
            }

            // Incase files stored in property setting were deleted 
            if (tabControl1.TabPages.Count == 0)
            {
                createNewTab();
            }

            bool enabledWordWrap = Properties.Settings.Default.EnableWordWrap;
            wordWrapToolStripMenuItem.Checked = enabledWordWrap;

            bool savedTheme = Properties.Settings.Default.isDarkMode;
            darkModeToolStripMenuItem.Checked = savedTheme;
            ApplyTheme(savedTheme);
            ApplyFont();
        }

        private bool checkFileSupported(string filePath)
        {
            string extension = Path.GetExtension(filePath);

            if (extension != ".rtf" && extension != ".txt")
            {
                MessageBox.Show("Unable to open that file", "Unsupported File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            // If file trying to be opened using this app,
            // Check if the extension is valid and able to be opened if not, return
            else if (File.Exists(filePath) && (extension == ".rtf" || extension == ".txt"))
            {
                if (openedFiles.ContainsKey(filePath))
                {
                    tabControl1.SelectedTab = openedFiles[filePath];
                }
                else
                {
                    TabPage tab = createNewTab(filePath);
                    openedFiles[filePath] = tab;
                }
            }
            return true;
        }


        private void ComboBox_SelectedChanged(object? sender, EventArgs e)
        {
            ToolStripComboBox? combo = sender as ToolStripComboBox;

            if (combo == null || combo.SelectedItem == null) return;

            updateMeasurementString((int)combo.SelectedItem);

            combo.Owner?.Hide();

            ApplyFont();
        }

        private void updateMeasurementString(int char_length)
        {
            measurement_string.Clear();

            int length = char_length != 0 ? char_length : MIN_CHARACTERS_FOR_TAB;
            length += 1; // For Padding and Modified Indicator Space

            for (int i = 0; i < length; i++)
            {
                measurement_string.Append('M');
            }

            // Increase Size or add extra character space for modified Indicator
            Font size = new Font(tabFont.FontFamily, tabFont.Size + 1, tabFont.Style);

            Size fontSize = TextRenderer.MeasureText(measurement_string.ToString(), tabFont);
            tabWidth = fontSize.Width;
            tabHeight = fontSize.Height;

            MIN_CHARACTERS_FOR_TAB = length - 1;
            Properties.Settings.Default.MIN_CHARACTERS = length - 1;
            Properties.Settings.Default.Save();

        }


        private void newNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabPage tab = createNewTab();
        }

        RichTextBox createNoteEditor()
        {
            RichTextBox rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;

            rtb.BorderStyle = BorderStyle.None;
            rtb.Font = textBoxFont;

            bool enableWordWrap = Properties.Settings.Default.EnableWordWrap;
            rtb.WordWrap = enableWordWrap;
            rtb.AcceptsTab = true;
            rtb.AllowDrop = true;
            rtb.DragEnter += Form1_DragEnter;
            rtb.DragDrop += Form1_DragDrop;
            rtb.VScroll += Rtb_VScroll;
            rtb.TextChanged += Rtb_TextChanged;
            rtb.SizeChanged += Rtb_SizeChanged;
            rtb.MouseWheel += Rtb_MouseWheel;
            rtb.MouseDown += Rtb_MouseDown;

            rtb.ContextMenuStrip = buildContextMenu();

            bool darkMode = Properties.Settings.Default.isDarkMode;

            rtb.BackColor = darkMode ? Color.FromArgb(30, 30, 30) : Color.White;
            rtb.ForeColor = darkMode ? Color.White : Color.Black;
            return rtb;
        }

        private void Rtb_MouseDown(object? sender, MouseEventArgs e)
        {
            RichTextBox? rtb = sender as RichTextBox;

            if (rtb == null) return;

            updateLNCOL(rtb);
        }

        private void Rtb_MouseWheel(object? sender, MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            RichTextBox? rtb = sender as RichTextBox;

            if (rtb == null) return;
            checkZoom(rtb.ZoomFactor);
        }

        private void checkZoom(float zoomFactor)
        {
            if (lastZoomFactor != zoomFactor)
            {
                zoomLabel.Text = "Zoom: " + (int)(zoomFactor * 100) + "%";
                lastZoomFactor = zoomFactor;
            }
        }

        private void updateCharCount(RichTextBox rtb)
        {
            char_count.Text = "Character Count: " + rtb.Text.Length;
        }

        private ContextMenuStrip buildContextMenu()
        {
            ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
            contextMenuStrip.ShowCheckMargin = false;
            contextMenuStrip.ShowImageMargin = false;
            contextMenuStrip.AutoSize = true;

            ToolStripMenuItem undo = new ToolStripMenuItem("Undo");
            undo.Click += Undo_Click;
            undo.ShortcutKeys = Keys.Control | Keys.Z;
            undo.ShowShortcutKeys = true;

            ToolStripMenuItem redo = new ToolStripMenuItem("Redo");
            redo.Click += Redo_Click;
            redo.ShortcutKeys = Keys.Control | Keys.R;
            redo.ShowShortcutKeys = true;


            ToolStripMenuItem copy = new ToolStripMenuItem("Copy");
            copy.Click += Copy_Click;
            copy.ShortcutKeys = Keys.Control | Keys.C;
            copy.ShowShortcutKeys = true;

            ToolStripMenuItem paste = new ToolStripMenuItem("Paste with Formatting");
            paste.Click += Paste_Click;
            paste.ShortcutKeys = Keys.Control | Keys.V;
            paste.ShowShortcutKeys = true;

            ToolStripMenuItem pasteNoFormat = new ToolStripMenuItem("Paste without Formatting");
            pasteNoFormat.Click += pasteWithoutFormat_Click;
            pasteNoFormat.ShortcutKeys = Keys.Control | Keys.Shift | Keys.V;
            pasteNoFormat.ShowShortcutKeys = true;

            ToolStripMenuItem cut = new ToolStripMenuItem("Cut");
            cut.Click += Cut_Click;
            cut.ShortcutKeys = Keys.Control | Keys.X;
            cut.ShowShortcutKeys = true;

            ToolStripMenuItem bold = new ToolStripMenuItem("Bold");
            bold.Click += Bold_Click;
            bold.ShortcutKeys = Keys.Control | Keys.B;

            ToolStripMenuItem italic = new ToolStripMenuItem("Italic");
            italic.Click += Italic_Click;
            italic.ShortcutKeys = Keys.Control | Keys.I;

            ToolStripMenuItem underline = new ToolStripMenuItem("Underline");
            underline.Click += Underline_Click;
            underline.ShortcutKeys = Keys.Control | Keys.U;

            ToolStripMenuItem bulletPoint = new ToolStripMenuItem("Toggle Bullet Point");
            bulletPoint.Click += BulletPoint_Click;


            contextMenuStrip.Items.Add(undo);
            contextMenuStrip.Items.Add(redo);

            contextMenuStrip.Items.Add(new ToolStripSeparator());

            contextMenuStrip.Items.Add(cut);
            contextMenuStrip.Items.Add(copy);
            contextMenuStrip.Items.Add(paste);
            contextMenuStrip.Items.Add(pasteNoFormat);
            contextMenuStrip.Items.Add(new ToolStripSeparator());

            contextMenuStrip.Items.Add(bold);
            contextMenuStrip.Items.Add(italic);
            contextMenuStrip.Items.Add(underline);
            contextMenuStrip.Items.Add(new ToolStripSeparator());

            contextMenuStrip.Items.Add(bulletPoint);

            Font menuFont = new Font("Calibri", 14);
            foreach (ToolStripItem item in contextMenuStrip.Items)
            {
                item.Font = menuFont;
            }

            return contextMenuStrip;
        }

        private void pasteWithoutFormat_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            DataFormats.Format format = DataFormats.GetFormat(DataFormats.Text);
            if (textBox != null)
            {
                textBox.Paste(format);
            }
        }

        private void ToggleStyle(RichTextBox textBox, FontStyle style)
        {
            Font? currentFont = textBox.SelectionFont;

            if (currentFont == null) return;

            FontStyle newStyle;

            if (currentFont.Style.HasFlag(style))
                newStyle = currentFont.Style & ~style;
            else
                newStyle = currentFont.Style | style;

            textBox.SelectionFont =
                new Font(currentFont, newStyle);
        }

        private void Underline_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                ToggleStyle(textBox, FontStyle.Underline);
            }
        }

        private void Italic_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                ToggleStyle(textBox, FontStyle.Italic);

            }
        }

        private void Bold_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                ToggleStyle(textBox, FontStyle.Bold);
            }
        }

        private void BulletPoint_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                textBox.SelectionBullet = !textBox.SelectionBullet;
            }
        }

        private void Redo_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                textBox.Redo();
            }
        }

        private void Undo_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                textBox.Undo();
            }
        }

        private void Cut_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                textBox.Cut();
            }
        }

        private void Paste_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                textBox.Paste();
            }
        }

        private void Copy_Click(object? sender, EventArgs e)
        {
            RichTextBox? textBox = GetCurrentEditor();
            if (textBox != null)
            {
                textBox.Copy();
            }
        }

        private void Rtb_SizeChanged(object? sender, EventArgs e)
        {
            Panel? linePanel = GetLinePanel();
            if (linePanel != null)
            {
                linePanel.Invalidate();
            }
        }

        private void Rtb_TextChanged(object? sender, EventArgs e)
        {
            if (changedTheme)
            {
                return;
            }

            Panel? linePanel = GetLinePanel();
            if (linePanel != null)
            {
                linePanel.Invalidate();
            }

            TabPage? current = tabControl1.SelectedTab;
            if (current != null && !modified[current])
            {
                current.Text = "* " + current.Text;
                modified[current] = true;
            }

            RichTextBox? rtb = sender as RichTextBox;
            if (rtb == null) return;

            updateCharCount(rtb);
            checkZoom(rtb.ZoomFactor);
            updateLNCOL(rtb);
        }


        private void updateLNCOL(RichTextBox rtb)
        {
            int index = rtb.SelectionStart;
            int line = rtb.GetLineFromCharIndex(index);
            int col = index - rtb.GetFirstCharIndexFromLine(line);
            lineColLabel.Text = $"Ln {line + 1}, Col {col + 1}";
        }



        private void Rtb_VScroll(object? sender, EventArgs e)
        {
            Panel? linePanel = GetLinePanel();
            if (linePanel != null)
            {
                linePanel.Invalidate();
            }
        }

        TabPage createNewTab(string filePath = "")
        {
            TabPage tab = new TabPage();
            tab.Tag = filePath;

            modified[tab] = false;

            bool darkMode = Properties.Settings.Default.isDarkMode;
            bool showLineNumbers = Properties.Settings.Default.ShowLineNumbers;

            tab.BorderStyle = BorderStyle.None;

            Panel container = new Panel();
            container.Dock = DockStyle.Fill;
            container.BorderStyle = BorderStyle.None;
            container.BackColor = darkMode ? Color.FromArgb(30, 30, 30) : Color.White;
            container.Padding = new Padding(12);

            Panel lineNumberPanel = new Panel();
            lineNumberPanel.Paint += lineNumberPanel_Paint;
            lineNumberPanel.Dock = DockStyle.Left;
            lineNumberPanel.BorderStyle = BorderStyle.None;
            lineNumberPanel.BackColor = darkMode ? Color.FromArgb(60, 60, 60) : Color.FromArgb(240, 240, 240);
            lineNumberPanel.Visible = showLineNumbers;
            lineNumberPanel.Width = 90 + (int)textBoxFont.Size;
            lineNumberPanel.Padding = new Padding(2, 12, 2, 12);

            RichTextBox editor = createNoteEditor();
            updateCharCount(editor);

            if (string.IsNullOrEmpty(filePath))
            {
                tab.Text = "Untitled";
            }
            else
            {
                if (Path.GetExtension(filePath) == ".rtf")
                {
                    editor.LoadFile(filePath, RichTextBoxStreamType.RichText);
                    fileStates[tab] = editor.Rtf != null ? editor.Rtf.GetHashCode() : -1;
                }
                else
                {
                    using (var reader = new StreamReader(filePath, Encoding.UTF8, true))
                    {
                        editor.Text = reader.ReadToEnd();
                    }
                    fileStates[tab] = editor.Text.GetHashCode();
                }
                tab.Text = Path.GetFileNameWithoutExtension(filePath);
            }

            container.Controls.Add(editor);

            tab.Controls.Add(container);
            tab.Controls.Add(lineNumberPanel);

            tabControl1.TabPages.Add(tab);
            tabControl1.SelectedTab = tab;
            return tab;
        }


        private void lineNumberPanel_Paint(object sender, PaintEventArgs e)
        {
            RichTextBox? editor = GetCurrentEditor();
            Panel? lineNumberPanel = GetLinePanel();

            if (editor == null || lineNumberPanel == null || editor.Lines.Length == 0)
            {
                return;
            }


            Graphics g = e.Graphics;
            g.Clear(lineNumberPanel.BackColor);


            bool darkMode = Properties.Settings.Default.isDarkMode;
            Brush brush = darkMode ? Brushes.WhiteSmoke : Brushes.Black;
            Font font = editor.Font;
            lineNumberPanel.Width = 90 + (int)font.Size;
            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Far,      // right-aligned
                LineAlignment = StringAlignment.Near, // top-aligned to match text
                FormatFlags = StringFormatFlags.NoClip
            };

            //Get first visible character and line
            Point clientTopLeft = new Point(0, 0);
            int firstCharIndex = editor.GetCharIndexFromPosition(clientTopLeft);
            int firstLine = editor.GetLineFromCharIndex(firstCharIndex);

            // Get pixel Y of the first visible line
            Point firstPos = editor.GetPositionFromCharIndex(firstCharIndex);
            int currentY = firstPos.Y + 12; // 12 for Panel Padding

            // Determine absolute line height by sampling two real lines
            int lineHeight = GetActualLineHeight(editor, firstLine);

            // If we couldn't sample (e.g. only 1 line), fallback to font height with small leading
            if (lineHeight <= 0)
            {
                lineHeight = (int)Math.Ceiling(g.MeasureString("Mg", font).Height * 1.15f);
            }

            // Draw loop 
            int visibleHeight = lineNumberPanel.ClientSize.Height;

            for (int line = firstLine; line < editor.Lines.Length; line++)
            {
                // Stop if we've gone past the bottom of the panel
                if (currentY > visibleHeight)
                    break;

                // Skip lines above the top
                if (currentY + lineHeight < 0)
                {
                    currentY += lineHeight;
                    continue;
                }

                string number = (line + 1).ToString();

                // Rectangle positioned at currentY (absolute from panel top)
                Rectangle rect = new Rectangle(
                    0,
                    currentY,
                    lineNumberPanel.ClientSize.Width - 6,  // small right margin
                    lineHeight
                );

                g.DrawString(number, font, brush, rect, sf);

                currentY += lineHeight;
            }

        }


        // Helper Function: Samples real rendered line height from two consecutive lines
        private int GetActualLineHeight(RichTextBox rtb, int startLine)
        {
            if (rtb.Lines.Length < startLine + 2)
                return 0;

            int idx1 = rtb.GetFirstCharIndexFromLine(startLine);
            int idx2 = rtb.GetFirstCharIndexFromLine(startLine + 1);

            if (idx2 <= idx1)
                return 0;

            Point pos1 = rtb.GetPositionFromCharIndex(idx1);
            Point pos2 = rtb.GetPositionFromCharIndex(idx2);

            int height = pos2.Y - pos1.Y;

            return height > 4 ? height : 0;
        }

        private void openNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf|All Files (*.*)|*.*";

            string filePath = "";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;

                if (!checkFileSupported(filePath))
                {
                    return;
                }

                if (openedFiles.TryGetValue(filePath, out var existingTab))
                {

                    tabControl1.SelectedTab = existingTab;
                }
                else
                {
                    TabPage tab = createNewTab(filePath);
                    openedFiles[filePath] = tab;
                }
            }
        }


        private RichTextBox? GetCurrentEditor()
        {
            if (tabControl1.SelectedTab == null)
                return null;

            foreach (Control ctrl in tabControl1.SelectedTab.Controls)
            {
                if (ctrl is Panel panel)
                {
                    foreach (Control inner in panel.Controls)
                    {
                        if (inner is RichTextBox rtb)
                            return rtb;
                    }
                }
            }

            return null;
        }

        private Panel? GetLinePanel()
        {
            if (tabControl1.SelectedTab == null)
                return null;

            foreach (Control ctrl in tabControl1.SelectedTab.Controls)
            {
                if (ctrl is Panel panel)
                {
                    if (panel.Controls.Count == 0)
                    {
                        return panel;
                    }
                }
            }

            return null;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {

            TabPage? tab = tabControl1.SelectedTab;
            RichTextBox? rtb = GetCurrentEditor();

            if (tab == null || rtb == null)
            {
                return;
            }

            string? filePath = tab.Tag as string;

            if (filePath == null)
            {
                return;
            }

            // Prevents from saving empty files
            // If the file empty and the page was not modified, return
            // if file was modified and now empty, allow to save
            if (!modified[tab] && rtb.Text.IsWhiteSpace())
            {
                return;
            }

            if (string.IsNullOrEmpty(filePath))
            {

                SaveFileDialog saveDialog = new SaveFileDialog();

                saveDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = saveDialog.FileName;
                    tab.Tag = filePath;
                }
                else
                {
                    return;
                }
            }

            if (Path.GetExtension(filePath) == ".rtf")
            {
                rtb.SaveFile(filePath, RichTextBoxStreamType.RichText);
                fileStates[tab] = rtb.Rtf != null ? rtb.Rtf.GetHashCode() : -1;
            }
            else
            {
                File.WriteAllText(filePath, rtb.Text, Encoding.UTF8);
                fileStates[tab] = rtb.Text.GetHashCode();
            }

            modified[tab] = false;
            tab.Text = Path.GetFileNameWithoutExtension(filePath);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void darkModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isDark = darkModeToolStripMenuItem.Checked;
            changedTheme = true;

            ApplyTheme(isDark);

            Properties.Settings.Default.isDarkMode = isDark;
            Properties.Settings.Default.Save();
        }

        private void ApplyTheme(bool darkMode)
        {
            Color backColor = darkMode ? Color.FromArgb(30, 30, 30) : Color.White;
            Color foreColor = darkMode ? Color.White : Color.Black;
            Color menuBack = darkMode ? Color.FromArgb(45, 45, 45) : Color.White;
            Color menuFore = darkMode ? Color.White : Color.Black;
            Color lineNumberPanel = darkMode ? Color.FromArgb(60, 60, 60) : Color.FromArgb(240, 240, 240);


            ProfessionalColorTable colorTable = new MenuColorTable(darkMode);
            menuStrip1.Renderer = new DarkModeRenderer(colorTable, menuFore);
            menuStrip1.BackColor = menuBack;
            menuStrip1.ForeColor = menuFore;

            statusStrip1.BackColor = menuBack;
            statusStrip1.ForeColor = menuFore;

            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.BackColor = menuBack;
                item.ForeColor = menuFore;
                foreach (ToolStripItem menus in item.DropDownItems)
                {
                    if (menus is ToolStripComboBox box)
                    {
                        box.BackColor = backColor;
                        box.ForeColor = foreColor;
                    }
                }
            }

            changedTheme = true;

            foreach (TabPage tab in tabControl1.TabPages)
            {
                foreach (Control ctrl in tab.Controls)
                {
                    if (ctrl is Panel panel)
                    {
                        if (panel.Controls.Count == 0)
                        {
                            panel.BackColor = lineNumberPanel;
                        }
                        else
                        {
                            panel.BackColor = backColor;
                            foreach (Control control in panel.Controls)
                            {
                                if (control is RichTextBox rtb)
                                {
                                    rtb.BackColor = backColor;
                                    rtb.ForeColor = foreColor;
                                }
                            }
                        }
                    }
                }
            }

            changedTheme = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            List<string> paths = new List<string>();

            bool notifySaveChanges = false;

            foreach (TabPage tab in tabControl1.TabPages)
            {
                tabControl1.SelectedTab = tab;
                RichTextBox? editor = GetCurrentEditor();

                string? path = tab.Tag as string;
                string extension = "";
                if (path != null)
                {
                    extension = Path.GetExtension(path);
                }

                if (!notifySaveChanges)
                {
                    if (extension == "")
                    {
                        notifySaveChanges = modified[tab];
                    }
                    // Check on Form Closing if any files were modified or has the same hashcode
                    else if (extension == ".rtf" && editor != null && editor.Rtf != null)
                    {
                        notifySaveChanges = editor.Rtf.GetHashCode() != fileStates[tab];
                    }
                    else if (extension == ".txt" && editor != null)
                    {
                        notifySaveChanges = editor.Text.GetHashCode() != fileStates[tab];
                    }
                }

                if (!string.IsNullOrEmpty(path))
                {
                    paths.Add(path);
                }
            }

            if (notifySaveChanges)
            {
                DialogResult result = MessageBox.Show("Closing the application will cause for all unsaved changes to be lost. Do you still want to close the app?",
                "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }



            Properties.Settings.Default.OpenFiles = string.Join("|", paths);


            if (this.WindowState == FormWindowState.Normal)
            {
                Properties.Settings.Default.LastWindowSize = this.Size;
                Properties.Settings.Default.lastLocation = this.Location;

            }
            else
            {
                Properties.Settings.Default.lastLocation = this.RestoreBounds.Location;
                Properties.Settings.Default.LastWindowSize = this.RestoreBounds.Size;
            }

            Properties.Settings.Default.lastWindowState = (int)this.WindowState;


            Properties.Settings.Default.Save();
        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl? tab = sender as TabControl;
            if (tab == null) { return; }
            TabPage page = tab.TabPages[e.Index];
            Rectangle tabRect = tab.GetTabRect(e.Index);

            // Create spacing between tabs
            tabRect.Width -= 6;
            tabRect.X += 3;

            bool darkMode = Properties.Settings.Default.isDarkMode;

            Color backColor = darkMode ? Color.Black : Color.White;
            Color textColor = darkMode ? Color.White : Color.Black;
            Brush brushColor = darkMode ? Brushes.White : Brushes.Black;
            Color activeTab = darkMode ? Color.FromArgb(30, 30, 30) : Color.FromArgb(161, 202, 241);
            Color hoverTab = darkMode ? Color.FromArgb(50, 50, 50) : Color.FromArgb(210, 230, 255);
            Color nonActiveTab = darkMode ? Color.FromArgb(80, 80, 80) : Color.FromArgb(202, 211, 216);

            SolidBrush brush = new SolidBrush(nonActiveTab);

            if (e.Index == tab.SelectedIndex)
            {
                brush = new SolidBrush(activeTab);
            }
            else if (e.Index == hoverIndex)
            {
                brush = new SolidBrush(hoverTab);
            }

            e.Graphics.FillRectangle(brush, tabRect);

            Rectangle textRect = new Rectangle(
                tabRect.Left + 3,   // left padding
                tabRect.Top,
                tabRect.Width - 30, // Right Padding & Close button Space
                tabRect.Height
            );

            // Draw tab text
            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                tabFont,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            );

            FontFamily fontFamily = new FontFamily("Arial");
            Font buttonFont = new Font(
               fontFamily,
               24,
               FontStyle.Bold,
               GraphicsUnit.Pixel);

            // Draw X only on selected tab
            if (e.Index == tab.SelectedIndex || e.Index == hoverIndex)
            {
                Rectangle closeButton = new Rectangle(
                    tabRect.Right - 30,
                    tabRect.Top + 10,
                    26,
                    26
                );

                e.Graphics.DrawString("X", buttonFont, brushColor, closeButton);
            }
        }

        private void tabControl1_MouseDown(object sender, MouseEventArgs e)
        {
            int selectedIndex = tabControl1.SelectedIndex;
            if (selectedIndex < 0) return;

            TabPage tab = tabControl1.TabPages[selectedIndex];
            string? filePath = tab.Tag as string;
            Rectangle tabRect = tabControl1.GetTabRect(selectedIndex);

            Rectangle closeButton = new Rectangle(
                tabRect.Right - 30,
                tabRect.Top + 10,
                26,
                26
            );

            if (closeButton.Contains(e.Location))
            {
                if (modified[tab])
                {
                    DialogResult res = MessageBox.Show("This file contains unsaved changes. Are you sure you want to close this file?", "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (res == DialogResult.Yes)
                    {
                        tabControl1.TabPages.RemoveAt(selectedIndex);
                        if (filePath != null)
                        {
                            openedFiles.Remove(filePath);
                        }
                    }
                    else
                    {
                        return;
                    }

                }
                else
                {
                    tabControl1.TabPages.RemoveAt(selectedIndex);
                    if (filePath != null)
                    {
                        openedFiles.Remove(filePath);
                    }
                }

                if (tabControl1.TabPages.Count == 0)
                {
                    createNewTab();
                }

            }
        }

        private void bottomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Bottom;
            tabControl1.Multiline = false;
            Properties.Settings.Default.Alignment = "Bottom";
            Properties.Settings.Default.Save();
            updateTabSize();
        }

        private void topToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.Multiline = false;
            Properties.Settings.Default.Alignment = "Top";
            Properties.Settings.Default.Save();
            updateTabSize();
        }

        private void leftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Left;
            tabControl1.Multiline = true;
            Properties.Settings.Default.Alignment = "Left";
            Properties.Settings.Default.Save();
            updateTabSize();
        }

        private void rightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Right;
            tabControl1.Multiline = true;
            Properties.Settings.Default.Alignment = "Right";
            Properties.Settings.Default.Save();
            updateTabSize();
        }


        private void updateAlignmentCheck()
        {
            switch (Properties.Settings.Default.Alignment)
            {
                case "Top":
                    topToolStripMenuItem.Checked = false;
                    break;
                case "Left":
                    leftToolStripMenuItem.Checked = false;
                    break;
                case "Bottom":
                    bottomToolStripMenuItem.Checked = false;
                    break;
                case "Right":
                    rightToolStripMenuItem.Checked = false;
                    break;
            }
        }

        private void tabControl1_MouseLeave(object sender, EventArgs e)
        {
            if (hoverIndex != -1)
            {
                hoverIndex = -1;
                tabControl1.Invalidate();
            }
        }

        private void tabControl1_MouseMove(object sender, MouseEventArgs e)
        {
            int newIndex = -1;

            for (int i = 0; i < tabControl1.TabPages.Count; i++)
            {
                if (tabControl1.GetTabRect(i).Contains(e.Location))
                {
                    newIndex = i;
                    break;
                }
            }

            if (newIndex != hoverIndex)
            {
                hoverIndex = newIndex;
                tabControl1.Invalidate();
            }
        }

        private void changeFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = textBoxFont;
            Font? newFont = null;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                newFont = fontDialog.Font;
            }
            else
            {
                return;
            }

            textBoxFont = newFont;
            Properties.Settings.Default.Font = newFont;
            Properties.Settings.Default.Save();
            ApplyFont();
        }

        private void ApplyFont()
        {

            foreach (ToolStripMenuItem menuItem in menuStrip1.Items)
            {
                menuItem.Font = uiFont;

                foreach (ToolStripItem subMenu in menuItem.DropDownItems)
                {
                    subMenu.Font = uiFont;
                }
            }

            zoomLabel.Font = uiFont;
            char_count.Font = uiFont;
            lineColLabel.Font = uiFont;

            updateTabSize();

            tabControl1.Font = uiFont;

            foreach (TabPage tab in tabControl1.TabPages)
            {
                tab.Font = tabFont;
                foreach (Control ctrl in tab.Controls)
                {
                    if (ctrl is Panel panel)
                    {
                        foreach (Control control in panel.Controls)
                        {
                            if (control is RichTextBox rtb)
                            {
                                rtb.Font = textBoxFont;
                            }
                        }
                    }
                }
            }
        }

        private void uIFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = uiFont;
            Font? newFont = null;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                newFont = fontDialog.Font;
            }
            else
            {
                return;
            }

            uiFont = newFont;
            Properties.Settings.Default.UIFont = newFont;
            Properties.Settings.Default.Save();
            ApplyFont();
        }

        private void tabFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = tabFont;
            Font? newFont = null;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                newFont = fontDialog.Font;
            }
            else
            {
                return;
            }

            tabFont = newFont;
            Properties.Settings.Default.TabFont = newFont;
            Properties.Settings.Default.Save();
            ApplyFont();
        }

        private void showLineNumbersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ShowLineNumbers = showLineNumbersToolStripMenuItem.Checked;

            foreach (TabPage tab in tabControl1.TabPages)
            {
                Panel? linePanel = tab.Controls[1] as Panel;

                if (linePanel != null)
                {
                    linePanel.Visible = showLineNumbersToolStripMenuItem.Checked;
                }
            }

            Properties.Settings.Default.Save();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            TabPage? tab = tabControl1.SelectedTab;
            RichTextBox? rtb = GetCurrentEditor();

            if (tab == null || rtb == null)
            {
                return;
            }

            string? filePath = tab.Tag as string;

            if (filePath == null)
            {
                return;
            }

            // Prevents from saving empty files
            if (!modified[tab] && rtb.Text.IsWhiteSpace())
            {
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();

            saveDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = saveDialog.FileName;
                tab.Tag = filePath;
            }
            else
            {
                return;
            }

            if (Path.GetExtension(filePath) == ".rtf")
            {
                rtb.SaveFile(filePath, RichTextBoxStreamType.RichText);
                fileStates[tab] = rtb.Rtf != null ? rtb.Rtf.GetHashCode() : -1;
            }
            else
            {
                File.WriteAllText(filePath, rtb.Text, Encoding.UTF8);
                fileStates[tab] = rtb.Text.GetHashCode();
            }

            modified[tab] = false;
            tab.Text = Path.GetFileNameWithoutExtension(filePath);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to close all existing tabs? All unsaved changes will be lost.", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            tabControl1.TabPages.Clear();
            modified.Clear();
            fileStates.Clear();
            Properties.Settings.Default.OpenFiles = "";
            openedFiles.Clear();
            Properties.Settings.Default.Save();
            createNewTab();
        }
        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data == null)
            {
                return;
            }
            string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0)
            {
                if (Path.GetExtension(files[0]) == ".rtf" || Path.GetExtension(files[0]) == ".txt")
                {

                    if (!openedFiles.ContainsKey(files[0]))
                    {
                        TabPage tab = createNewTab(files[0]);
                        openedFiles[files[0]] = tab;
                    }
                    else
                    {
                        tabControl1.SelectedTab = openedFiles[files[0]];
                    }
                }
            }
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void resetZoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RichTextBox? editor = GetCurrentEditor();
            if (editor != null)
            {
                editor.ZoomFactor = 1;
                checkZoom(1);
            }
        }

        private void updateTabSize()
        {
            if (tabControl1.Alignment == TabAlignment.Left || tabControl1.Alignment == TabAlignment.Right)
            {
                tabControl1.ItemSize = new Size(tabHeight + 10, tabWidth);
            }
            else
            {
                tabControl1.ItemSize = new Size(tabWidth, tabHeight + 10);
            }
        }

        private void wordWrapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var settings = Properties.Settings.Default;
            if (wordWrapToolStripMenuItem.Checked && !settings.HideWordWrapWarning)
            {
                WarningForm warning = new WarningForm();
                if (warning.ShowDialog() == DialogResult.OK)
                {
                    settings.HideWordWrapWarning = warning.hideMessageCheck;
                    settings.Save();
                }
            }


            foreach (TabPage page in tabControl1.TabPages)
            {
                foreach (Panel panel in page.Controls)
                {
                    foreach (Control ctrl in panel.Controls)
                    {
                        if (ctrl is RichTextBox rtb)
                        {
                            rtb.WordWrap = wordWrapToolStripMenuItem.Checked;
                        }
                    }
                }
            }
            Properties.Settings.Default.EnableWordWrap = wordWrapToolStripMenuItem.Checked;
            Properties.Settings.Default.Save();
        }

        private void showStatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip1.Visible = showStatusBarToolStripMenuItem.Checked;
            Properties.Settings.Default.showStatusBar = showStatusBarToolStripMenuItem.Checked;
            Properties.Settings.Default.Save();
        }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RichTextBox? rtb = GetCurrentEditor();

            if (rtb == null) return;

            updateCharCount(rtb);
            updateLNCOL(rtb);
            rtb.ZoomFactor = lastZoomFactor;
        }
    }
}
