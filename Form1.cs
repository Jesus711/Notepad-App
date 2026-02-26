using System.Diagnostics;

namespace NotepadApp
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            this.Text = "Notepad";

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

            Panel container = new Panel();

            container.Dock = DockStyle.Fill;
            container.Padding = new Padding(4);

            RichTextBox editor = createNoteEditor();


            if (string.IsNullOrEmpty(filePath))
            {
                tab.Text = "Untitlied";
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
                tab.Text = Path.GetFileName(filePath);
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
                richTextBox1.SaveFile(filePath, RichTextBoxStreamType.RichText);
            }
            else
            {
                richTextBox1.SaveFile(filePath, RichTextBoxStreamType.PlainText);
            }

            tab.Text = Path.GetFileName(filePath);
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
            e.Graphics.DrawString("X", e.Font, Brushes.Black, e.Bounds.Right - 25, e.Bounds.Top + 4);
            e.Graphics.DrawString(this.tabControl1.TabPages[e.Index].Text, e.Font, Brushes.Black, e.Bounds.Left + 5, e.Bounds.Top + 4);
            e.DrawFocusRectangle();
        }

        private void tabControl1_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < tabControl1.TabPages.Count; i++)
            {
                Rectangle r = tabControl1.GetTabRect(i);
                Rectangle closeButton = new Rectangle(r.Right - 25, r.Top + 4, 10, 10);

                if (closeButton.Contains(e.Location))
                {
                    // Prevent from first tab being removed
                    if (i != 0)
                    {
                        tabControl1.TabPages.RemoveAt(i);
                        break;
                    }
                }
            }
        }

    }
}
