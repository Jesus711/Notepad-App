using System.Diagnostics;

namespace NotepadApp
{
    public partial class Form1 : Form
    {

        private string currentFilePath = "";

        public Form1()
        {
            InitializeComponent();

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

        void createNewTab(string title = "Untitled")
        {
            TabPage tab = new TabPage(title);

            Panel container = new Panel();

            container.Dock = DockStyle.Fill;
            container.Padding = new Padding(4);

            RichTextBox editor = createNoteEditor();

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

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog.FileName;

                if (Path.GetExtension(currentFilePath) == ".rtf")
                {
                    richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                }

                this.Text = Path.GetFileName(currentFilePath);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {

                SaveFileDialog saveDialog = new SaveFileDialog();

                saveDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveDialog.FileName;
                }
                else
                {
                    return;
                }
            }

            if (Path.GetExtension(currentFilePath) == ".rtf")
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
            }
            else
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
            }

            this.Text = Path.GetFileName(currentFilePath);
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
            Color menuFore  = darkMode ? Color.White: Color.Black;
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
    }
}
