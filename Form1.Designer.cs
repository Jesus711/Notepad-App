namespace NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabPage1 = new TabPage();
            richTextBox1 = new RichTextBox();
            menuStrip1 = new MenuStrip();
            fIleToolStripMenuItem1 = new ToolStripMenuItem();
            newNoteToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem1 = new ToolStripMenuItem();
            viewToolStripMenuItem1 = new ToolStripMenuItem();
            emptyToolStripMenuItem = new ToolStripMenuItem();
            tabControl1 = new TabControl();
            tabPage1.SuspendLayout();
            menuStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Transparent;
            tabPage1.Controls.Add(richTextBox1);
            tabPage1.Controls.Add(menuStrip1);
            tabPage1.ForeColor = Color.Black;
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1140, 689);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Untitled";
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.Black;
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.ForeColor = Color.White;
            richTextBox1.Location = new Point(3, 31);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(1134, 655);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Transparent;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fIleToolStripMenuItem1, editToolStripMenuItem1, viewToolStripMenuItem1, emptyToolStripMenuItem });
            menuStrip1.Location = new Point(3, 3);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1134, 28);
            menuStrip1.TabIndex = 1;
            // 
            // fIleToolStripMenuItem1
            // 
            fIleToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { newNoteToolStripMenuItem });
            fIleToolStripMenuItem1.Name = "fIleToolStripMenuItem1";
            fIleToolStripMenuItem1.Size = new Size(46, 24);
            fIleToolStripMenuItem1.Text = "File";
            // 
            // newNoteToolStripMenuItem
            // 
            newNoteToolStripMenuItem.Name = "newNoteToolStripMenuItem";
            newNoteToolStripMenuItem.Size = new Size(186, 26);
            newNoteToolStripMenuItem.Text = "New Note Tab";
            newNoteToolStripMenuItem.Click += newNoteToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem1
            // 
            editToolStripMenuItem1.Name = "editToolStripMenuItem1";
            editToolStripMenuItem1.Size = new Size(49, 24);
            editToolStripMenuItem1.Text = "Edit";
            // 
            // viewToolStripMenuItem1
            // 
            viewToolStripMenuItem1.Name = "viewToolStripMenuItem1";
            viewToolStripMenuItem1.Size = new Size(55, 24);
            viewToolStripMenuItem1.Text = "View";
            // 
            // emptyToolStripMenuItem
            // 
            emptyToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            emptyToolStripMenuItem.Name = "emptyToolStripMenuItem";
            emptyToolStripMenuItem.Size = new Size(76, 24);
            emptyToolStripMenuItem.Text = "Settings";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1148, 722);
            tabControl1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1148, 722);
            Controls.Add(tabControl1);
            ForeColor = Color.Black;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabPage tabPage1;
        private RichTextBox richTextBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fIleToolStripMenuItem1;
        private ToolStripMenuItem newNoteToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem1;
        private ToolStripMenuItem viewToolStripMenuItem1;
        private ToolStripMenuItem emptyToolStripMenuItem;
        private TabControl tabControl1;
    }
}
