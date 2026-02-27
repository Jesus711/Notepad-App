using System.Diagnostics;
using System.Reflection.Emit;

namespace NotepadApp
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            this.Text = "Notepad";
            tabControl1.TabPages.Clear();

            string tabAlignment = Properties.Settings.Default.Alignment;

            switch (tabAlignment)
            {
                case "Top":
                    tabControl1.Alignment = TabAlignment.Top;
                    topToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(200, 40);
                    break;
                case "Left":
                    tabControl1.Alignment = TabAlignment.Left;
                    leftToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(40, 200);
                    break;
                case "Bottom":
                    tabControl1.Alignment = TabAlignment.Bottom;
                    bottomToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(200, 40);
                    break;
                case "Right":
                    tabControl1.Alignment = TabAlignment.Right;
                    rightToolStripMenuItem.Checked = true;
                    tabControl1.ItemSize = new Size(40, 200);
                    break;

                default:
                    tabControl1.Alignment = TabAlignment.Top;
                    topToolStripMenuItem.Checked = true;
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


            string prevOpenFiles = Properties.Settings.Default.OpenFiles;

            if (!string.IsNullOrEmpty(prevOpenFiles))
            {
                string[] files = prevOpenFiles.Split('|');
                foreach (string file in files)
                {
                    if (File.Exists(file))
                    {
                        createNewTab(file);
                    }
                }
            }
            else
            {
                createNewTab();
            }

            bool savedTheme = Properties.Settings.Default.isDarkMode;
            darkModeToolStripMenuItem.Checked = savedTheme;
            ApplyTheme(savedTheme);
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
            rtb.Font = new Font("Segoe UI", 10);
            rtb.WordWrap = true;
            rtb.AcceptsTab = true;
            bool darkMode = Properties.Settings.Default.isDarkMode;

            rtb.BackColor = darkMode ? Color.FromArgb(30, 30, 30) : Color.White;
            rtb.ForeColor = darkMode ? Color.White : Color.Black;
            return rtb;
        }

        void createNewTab(string filePath = "")
        {
            TabPage tab = new TabPage();
            tab.Tag = filePath;

            bool darkMode = Properties.Settings.Default.isDarkMode;

            tab.BorderStyle = BorderStyle.None;
            tab.BackColor = darkMode ? Color.FromArgb(40, 40, 40) : Color.Transparent;
            tab.BackgroundImageLayout = ImageLayout.None;

            Panel container = new Panel();

            container.BorderStyle = BorderStyle.None;
            container.Dock = DockStyle.Fill;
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
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void openNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf|All Files (*.*)|*.*";

            string filePath = "";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;

                createNewTab(filePath);
            }
        }


        private RichTextBox GetCurrentEditor()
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

            var tab = tabControl1.SelectedTab;
            var rtb = GetCurrentEditor();

            if (tab == null || rtb == null)
            {
                return;
            }

            string filePath = tab.Tag as string;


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


        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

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
            Color menuBack = darkMode ? Color.FromArgb(45, 45, 45) : SystemColors.Control;
            Color menuFore = darkMode ? Color.White : Color.Black;
            int textSize = 10;

            this.BackColor = backColor;
            menuStrip1.BackColor = menuBack;
            menuStrip1.ForeColor = menuFore;

            foreach (ToolStripMenuItem menuItem in menuStrip1.Items)
            {
                menuItem.BackColor = menuBack;
                menuItem.ForeColor = menuFore;
                menuItem.Font = new Font("Segoe UI", textSize);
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
                string path = tab.Tag as string;

                if (!string.IsNullOrEmpty(path))
                {
                    paths.Add(path);
                }
            }

            Properties.Settings.Default.OpenFiles = string.Join("|", paths);

            Properties.Settings.Default.Save();
        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tab = sender as TabControl;
            TabPage page = tab.TabPages[e.Index];
            Rectangle tabRect = tab.GetTabRect(e.Index);

            tabRect.Width -= 6;
            tabRect.X += 3;

            bool darkMode = Properties.Settings.Default.isDarkMode;

            Color backColor = darkMode ? Color.Black : Color.White;
            Color textColor = darkMode ? Color.White : Color.Black;
            Brush brushColor = darkMode ? Brushes.White : Brushes.Black;
            Color activeTab = darkMode ? Color.FromArgb(30, 30, 30) : Color.LightSkyBlue;
            Color nonActiveTab = darkMode ? Color.FromArgb(80, 80, 80) : Color.LightGray;

            SolidBrush brush = new SolidBrush(nonActiveTab);

            if (e.Index == tab.SelectedIndex)
            {
                brush = new SolidBrush(activeTab);
            }

            e.Graphics.FillRectangle(brush, tabRect);

            Rectangle textRect = new Rectangle(
                tabRect.Left + 8,   // left padding
                tabRect.Top,
                tabRect.Width - 20, // Close button
                tabRect.Height
            );

            // Draw tab text
            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                e.Font,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            );

            FontFamily fontFamily = new FontFamily("Arial");
            Font buttonFont = new Font(
               fontFamily,
               18,
               FontStyle.Bold,
               GraphicsUnit.Pixel);

            // Draw X only on selected tab
            if (e.Index == tab.SelectedIndex)
            {
                Rectangle closeButton = new Rectangle(
                    tabRect.Right - 24,
                    tabRect.Top + 10,
                    20,
                    20
                );

                e.Graphics.DrawString("X", buttonFont, brushColor, closeButton);
            }
        }

        private void tabControl1_MouseDown(object sender, MouseEventArgs e)
        {
            int selectedIndex = tabControl1.SelectedIndex;
            if (selectedIndex < 0) return;

            Rectangle tabRect = tabControl1.GetTabRect(selectedIndex);

            Rectangle closeButton = new Rectangle(
                tabRect.Right - 24,
                tabRect.Top + 10,
                20,
                20
            );

            if (closeButton.Contains(e.Location))
            {
                tabControl1.TabPages.RemoveAt(selectedIndex);
            }
        }

        private void tabControl1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void bottomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Bottom;
            tabControl1.ItemSize = new Size(200, 40);
            Properties.Settings.Default.Alignment = "Bottom";
            Properties.Settings.Default.Save();
        }

        private void topToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.ItemSize = new Size(200, 40);

            Properties.Settings.Default.Alignment = "Top";
            Properties.Settings.Default.Save();
        }

        private void leftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Left;
            tabControl1.ItemSize = new Size(40, 200);
            Properties.Settings.Default.Alignment = "Left";
            Properties.Settings.Default.Save();
        }

        private void rightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateAlignmentCheck();
            tabControl1.Alignment = TabAlignment.Right;
            tabControl1.ItemSize = new Size(40, 200);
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

        private void tabControl1_MouseHover(object sender, EventArgs e)
        {
            Debug.WriteLine(sender.GetType().ToString() + ": MouseHover");

        }

        private void tabControl1_MouseEnter(object sender, EventArgs e)
        {
            Debug.WriteLine(sender.GetType().ToString() + ": MouseLeave");

        }

        private void tabControl1_MouseLeave(object sender, EventArgs e)
        {
            Debug.WriteLine(sender.GetType().ToString() + ": MouseLeave");
        }
    }
}
