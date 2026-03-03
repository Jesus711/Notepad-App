namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private Font textBoxFont;
        private Font uiFont;
        private Font tabFont;
        private int tabWidth = 240;
        private int tabHeight = 50;
        private Size lastWindowSize;

        private int hoverIndex = -1;
        private Dictionary<string, TabPage> openedFiles = new Dictionary<string, TabPage>();
        // May add StringComparer.OrdinalIgnoreCase to make Text.txt and text.txt the same file
        public Form1()
        {
            InitializeComponent();
            tabControl1.TabPages.Clear();

            string tabAlignment = Properties.Settings.Default.Alignment;

            switch (tabAlignment)
            {
                case "Top":
                    tabControl1.Alignment = TabAlignment.Top;
                    topToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(tabWidth, tabHeight);
                    break;
                case "Left":
                    tabControl1.Alignment = TabAlignment.Left;
                    leftToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(tabHeight, tabWidth);
                    break;
                case "Bottom":
                    tabControl1.Alignment = TabAlignment.Bottom;
                    bottomToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(tabWidth, tabHeight);
                    break;
                case "Right":
                    tabControl1.Alignment = TabAlignment.Right;
                    rightToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(tabHeight, tabWidth);
                    break;

                default:
                    tabControl1.Alignment = TabAlignment.Top;
                    topToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(tabWidth, tabHeight);
                    break;
            }

            // Shortcuts
            saveNoteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            openNoteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            newNoteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;

            topToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Up;
            leftToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Left;
            bottomToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Down;
            rightToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Right;
            tabControl1.Multiline = false;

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

            string prevOpenFiles = Properties.Settings.Default.OpenFiles;
            textBoxFont = Properties.Settings.Default.Font;
            uiFont = Properties.Settings.Default.UIFont;
            tabFont = Properties.Settings.Default.TabFont;

            lastWindowSize = Properties.Settings.Default.LastWindowSize;
            this.Size = lastWindowSize;

            bool showLineNumbers = Properties.Settings.Default.ShowLineNumbers;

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
                createNewTab();
            }

            // Incase files stored in property setting were deleted 
            if (tabControl1.TabPages.Count == 0)
            {
                createNewTab();
            }

            bool savedTheme = Properties.Settings.Default.isDarkMode;
            darkModeToolStripMenuItem.Checked = savedTheme;
            ApplyTheme(savedTheme);
            ApplyFont();
        }

        private void newNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            createNewTab();
        }

        RichTextBox createNoteEditor()
        {
            RichTextBox rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;

            rtb.BorderStyle = BorderStyle.None;
            rtb.Font = textBoxFont;
            rtb.WordWrap = true;
            rtb.AcceptsTab = true;
            bool darkMode = Properties.Settings.Default.isDarkMode;

            rtb.BackColor = darkMode ? Color.FromArgb(30, 30, 30) : Color.White;
            rtb.ForeColor = darkMode ? Color.White : Color.Black;
            return rtb;
        }

        TabPage createNewTab(string filePath = "")
        {
            TabPage tab = new TabPage();
            tab.Tag = filePath;

            bool darkMode = Properties.Settings.Default.isDarkMode;

            tab.BorderStyle = BorderStyle.None;

            Panel container = new Panel();

            container.BorderStyle = BorderStyle.None;
            container.Dock = DockStyle.Fill;
            container.BackColor = darkMode ? Color.Black : Color.White;
            container.Padding = new Padding(12);

            RichTextBox editor = createNoteEditor();


            if (string.IsNullOrEmpty(filePath))
            {
                tab.Text = "Untitled";
            }
            else
            {
                if (Path.GetExtension(filePath) == ".rtf")
                {
                    editor.LoadFile(filePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    editor.LoadFile(filePath, RichTextBoxStreamType.PlainText);
                }
                tab.Text = Path.GetFileNameWithoutExtension(filePath);
            }

            container.Controls.Add(editor);
            tab.Controls.Add(container);

            tabControl1.TabPages.Add(tab);
            tabControl1.SelectedTab = tab;
            return tab;
        }


        private void openNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf|All Files (*.*)|*.*";

            string filePath = "";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;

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
            if (rtb.Text.IsWhiteSpace())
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
            }
            else
            {
                rtb.SaveFile(filePath, RichTextBoxStreamType.PlainText);
            }

            tab.Text = Path.GetFileNameWithoutExtension(filePath);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void darkModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isDark = darkModeToolStripMenuItem.Checked;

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

            ProfessionalColorTable colorTable = new MenuColorTable(darkMode);
            menuStrip1.Renderer = new DarkModeRenderer(colorTable, menuFore);

            menuStrip1.BackColor = menuBack;
            menuStrip1.ForeColor = menuFore;

            foreach (ToolStripItem item in menuStrip1.Items)
            {
                item.BackColor = menuBack;
                item.ForeColor = menuFore;
            }


            foreach (TabPage tab in tabControl1.TabPages)
            {
                foreach (Control ctrl in tab.Controls)
                {
                    if (ctrl is Panel panel)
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            List<string> paths = new List<string>();

            foreach (TabPage tab in tabControl1.TabPages)
            {
                string? path = tab.Tag as string;

                if (!string.IsNullOrEmpty(path))
                {
                    paths.Add(path);
                }
            }


            Properties.Settings.Default.OpenFiles = string.Join("|", paths);
            Size window = this.Size;
            Properties.Settings.Default.LastWindowSize = window;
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
                tabRect.Left + 4,   // left padding
                tabRect.Top,
                tabRect.Width - 32, // Close button
                tabRect.Height
            );

            // Draw tab text
            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                tabFont,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            );

            FontFamily fontFamily = new FontFamily("Arial");
            Font buttonFont = new Font(
               fontFamily,
               22,
               FontStyle.Bold,
               GraphicsUnit.Pixel);

            // Draw X only on selected tab
            if (e.Index == tab.SelectedIndex || e.Index == hoverIndex)
            {
                Rectangle closeButton = new Rectangle(
                    tabRect.Right - 28,
                    tabRect.Top + 12,
                    24,
                    24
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
                tabRect.Right - 28,
                tabRect.Top + 12,
                20,
                20
            );

            if (closeButton.Contains(e.Location))
            {
                tabControl1.TabPages.RemoveAt(selectedIndex);
                if (filePath != null)
                {
                    openedFiles.Remove(filePath);
                }
            }
        }

        private void bottomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Bottom;
            tabControl1.ItemSize = new Size(tabWidth, tabHeight);
            Properties.Settings.Default.Alignment = "Bottom";
            Properties.Settings.Default.Save();
        }

        private void topToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.ItemSize = new Size(tabWidth, tabHeight);
            Properties.Settings.Default.Alignment = "Top";
            Properties.Settings.Default.Save();
        }

        private void leftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Left;
            tabControl1.ItemSize = new Size(tabHeight, tabWidth);
            Properties.Settings.Default.Alignment = "Left";
            Properties.Settings.Default.Save();
        }

        private void rightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Right;
            tabControl1.ItemSize = new Size(tabHeight, tabWidth);
            Properties.Settings.Default.Alignment = "Right";
            Properties.Settings.Default.Save();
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
            }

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

        }
    }
}
