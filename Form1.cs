namespace NotepadApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void newNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TabPage newPage = new();
            RichTextBox richTextBox = new();
            newPage.Controls.Add(richTextBox);
            richTextBox.Dock = DockStyle.Fill;
            tabControl1.TabPages.Add(newPage);
        }
    }
}
