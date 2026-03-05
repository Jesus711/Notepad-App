namespace NotepadApp
{
    public partial class WarningForm : Form
    {
        public bool hideMessageCheck => checkBox1.Checked;
        public WarningForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            pictureBox1.Image = SystemIcons.Information.ToBitmap();
            bool darkTheme = Properties.Settings.Default.isDarkMode;
            ApplyTheme(darkTheme);
        }

        private void ApplyTheme(bool darkMode)
        {
            Color backColor = darkMode ? Color.FromArgb(30, 30, 30) : Color.White;
            Color foreColor = darkMode ? Color.White : Color.Black;

            this.ForeColor = foreColor;
            this.BackColor = backColor;

            button1.ForeColor = foreColor;
            button1.BackColor = backColor;
        }
    }
}
