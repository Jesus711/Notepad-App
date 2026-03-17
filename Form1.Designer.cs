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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newNoteToolStripMenuItem = new ToolStripMenuItem();
            openNoteToolStripMenuItem = new ToolStripMenuItem();
            saveNoteToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            changeFontToolStripMenuItem = new ToolStripMenuItem();
            uIFontToolStripMenuItem = new ToolStripMenuItem();
            tabFontToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            darkModeToolStripMenuItem = new ToolStripMenuItem();
            tabAlignmentToolStripMenuItem = new ToolStripMenuItem();
            topToolStripMenuItem = new ToolStripMenuItem();
            leftToolStripMenuItem = new ToolStripMenuItem();
            bottomToolStripMenuItem = new ToolStripMenuItem();
            rightToolStripMenuItem = new ToolStripMenuItem();
            showLineNumbersToolStripMenuItem = new ToolStripMenuItem();
            resetZoomToolStripMenuItem = new ToolStripMenuItem();
            wordWrapToolStripMenuItem = new ToolStripMenuItem();
            showStatusBarToolStripMenuItem = new ToolStripMenuItem();
            clearTabsMenuStripItem = new ToolStripMenuItem();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            richTextBox1 = new RichTextBox();
            panel1 = new Panel();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            statusStrip1 = new StatusStrip();
            lineColLabel = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            char_count = new ToolStripStatusLabel();
            statusStripSpacer = new ToolStripStatusLabel();
            zoomLabel = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, viewToolStripMenuItem, clearTabsMenuStripItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 8, 0, 8);
            menuStrip1.ShowItemToolTips = true;
            menuStrip1.Size = new Size(1148, 51);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.BackColor = Color.White;
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newNoteToolStripMenuItem, openNoteToolStripMenuItem, saveNoteToolStripMenuItem, saveAsToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Padding = new Padding(10, 4, 10, 4);
            fileToolStripMenuItem.Size = new Size(59, 35);
            fileToolStripMenuItem.Text = "File";
            // 
            // newNoteToolStripMenuItem
            // 
            newNoteToolStripMenuItem.Name = "newNoteToolStripMenuItem";
            newNoteToolStripMenuItem.ShortcutKeyDisplayString = "";
            newNoteToolStripMenuItem.Size = new Size(171, 28);
            newNoteToolStripMenuItem.Text = "New Note";
            newNoteToolStripMenuItem.Click += newNoteToolStripMenuItem_Click;
            // 
            // openNoteToolStripMenuItem
            // 
            openNoteToolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            openNoteToolStripMenuItem.Name = "openNoteToolStripMenuItem";
            openNoteToolStripMenuItem.Size = new Size(171, 28);
            openNoteToolStripMenuItem.Text = "Open";
            openNoteToolStripMenuItem.Click += openNoteToolStripMenuItem_Click;
            // 
            // saveNoteToolStripMenuItem
            // 
            saveNoteToolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            saveNoteToolStripMenuItem.Name = "saveNoteToolStripMenuItem";
            saveNoteToolStripMenuItem.Size = new Size(171, 28);
            saveNoteToolStripMenuItem.Text = "Save";
            saveNoteToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(171, 28);
            saveAsToolStripMenuItem.Text = "Save As";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(171, 28);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.BackColor = Color.White;
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { changeFontToolStripMenuItem, uIFontToolStripMenuItem, tabFontToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Padding = new Padding(10, 4, 10, 4);
            editToolStripMenuItem.Size = new Size(63, 35);
            editToolStripMenuItem.Text = "Edit";
            // 
            // changeFontToolStripMenuItem
            // 
            changeFontToolStripMenuItem.Name = "changeFontToolStripMenuItem";
            changeFontToolStripMenuItem.Size = new Size(196, 28);
            changeFontToolStripMenuItem.Text = "Text Box Font";
            changeFontToolStripMenuItem.Click += changeFontToolStripMenuItem_Click;
            // 
            // uIFontToolStripMenuItem
            // 
            uIFontToolStripMenuItem.Name = "uIFontToolStripMenuItem";
            uIFontToolStripMenuItem.Size = new Size(196, 28);
            uIFontToolStripMenuItem.Text = "Menu Font";
            uIFontToolStripMenuItem.Click += uIFontToolStripMenuItem_Click;
            // 
            // tabFontToolStripMenuItem
            // 
            tabFontToolStripMenuItem.Name = "tabFontToolStripMenuItem";
            tabFontToolStripMenuItem.Size = new Size(196, 28);
            tabFontToolStripMenuItem.Text = "Tab Title Font";
            tabFontToolStripMenuItem.Click += tabFontToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.BackColor = Color.White;
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { darkModeToolStripMenuItem, tabAlignmentToolStripMenuItem, showLineNumbersToolStripMenuItem, resetZoomToolStripMenuItem, wordWrapToolStripMenuItem, showStatusBarToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Padding = new Padding(10, 4, 10, 4);
            viewToolStripMenuItem.Size = new Size(70, 35);
            viewToolStripMenuItem.Text = "View";
            // 
            // darkModeToolStripMenuItem
            // 
            darkModeToolStripMenuItem.CheckOnClick = true;
            darkModeToolStripMenuItem.Name = "darkModeToolStripMenuItem";
            darkModeToolStripMenuItem.Size = new Size(246, 28);
            darkModeToolStripMenuItem.Text = "Dark Mode";
            darkModeToolStripMenuItem.Click += darkModeToolStripMenuItem_Click;
            // 
            // tabAlignmentToolStripMenuItem
            // 
            tabAlignmentToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { topToolStripMenuItem, leftToolStripMenuItem, bottomToolStripMenuItem, rightToolStripMenuItem });
            tabAlignmentToolStripMenuItem.Name = "tabAlignmentToolStripMenuItem";
            tabAlignmentToolStripMenuItem.Size = new Size(246, 28);
            tabAlignmentToolStripMenuItem.Text = "Tab Alignment";
            // 
            // topToolStripMenuItem
            // 
            topToolStripMenuItem.CheckOnClick = true;
            topToolStripMenuItem.Name = "topToolStripMenuItem";
            topToolStripMenuItem.Size = new Size(151, 28);
            topToolStripMenuItem.Text = "Top";
            topToolStripMenuItem.Click += topToolStripMenuItem_Click;
            // 
            // leftToolStripMenuItem
            // 
            leftToolStripMenuItem.CheckOnClick = true;
            leftToolStripMenuItem.Name = "leftToolStripMenuItem";
            leftToolStripMenuItem.Size = new Size(151, 28);
            leftToolStripMenuItem.Text = "Left";
            leftToolStripMenuItem.Click += leftToolStripMenuItem_Click;
            // 
            // bottomToolStripMenuItem
            // 
            bottomToolStripMenuItem.CheckOnClick = true;
            bottomToolStripMenuItem.Name = "bottomToolStripMenuItem";
            bottomToolStripMenuItem.Size = new Size(151, 28);
            bottomToolStripMenuItem.Text = "Bottom";
            bottomToolStripMenuItem.Click += bottomToolStripMenuItem_Click;
            // 
            // rightToolStripMenuItem
            // 
            rightToolStripMenuItem.CheckOnClick = true;
            rightToolStripMenuItem.Name = "rightToolStripMenuItem";
            rightToolStripMenuItem.Size = new Size(151, 28);
            rightToolStripMenuItem.Text = "Right";
            rightToolStripMenuItem.Click += rightToolStripMenuItem_Click;
            // 
            // showLineNumbersToolStripMenuItem
            // 
            showLineNumbersToolStripMenuItem.CheckOnClick = true;
            showLineNumbersToolStripMenuItem.Name = "showLineNumbersToolStripMenuItem";
            showLineNumbersToolStripMenuItem.Size = new Size(246, 28);
            showLineNumbersToolStripMenuItem.Text = "Show Line Numbers";
            showLineNumbersToolStripMenuItem.Click += showLineNumbersToolStripMenuItem_Click;
            // 
            // resetZoomToolStripMenuItem
            // 
            resetZoomToolStripMenuItem.Name = "resetZoomToolStripMenuItem";
            resetZoomToolStripMenuItem.Size = new Size(246, 28);
            resetZoomToolStripMenuItem.Text = "Reset Zoom";
            resetZoomToolStripMenuItem.Click += resetZoomToolStripMenuItem_Click;
            // 
            // wordWrapToolStripMenuItem
            // 
            wordWrapToolStripMenuItem.CheckOnClick = true;
            wordWrapToolStripMenuItem.Name = "wordWrapToolStripMenuItem";
            wordWrapToolStripMenuItem.Size = new Size(246, 28);
            wordWrapToolStripMenuItem.Text = "Word Wrap";
            wordWrapToolStripMenuItem.Click += wordWrapToolStripMenuItem_Click;
            // 
            // showStatusBarToolStripMenuItem
            // 
            showStatusBarToolStripMenuItem.CheckOnClick = true;
            showStatusBarToolStripMenuItem.Name = "showStatusBarToolStripMenuItem";
            showStatusBarToolStripMenuItem.Size = new Size(246, 28);
            showStatusBarToolStripMenuItem.Text = "Show Status Bar";
            showStatusBarToolStripMenuItem.Click += showStatusBarToolStripMenuItem_Click;
            // 
            // clearTabsMenuStripItem
            // 
            clearTabsMenuStripItem.Alignment = ToolStripItemAlignment.Right;
            clearTabsMenuStripItem.Name = "clearTabsMenuStripItem";
            clearTabsMenuStripItem.Size = new Size(103, 35);
            clearTabsMenuStripItem.Text = "Close Tabs";
            clearTabsMenuStripItem.ToolTipText = "Closes all opened files and clears last opened state";
            clearTabsMenuStripItem.Click += toolStripMenuItem1_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabControl1.ItemSize = new Size(240, 40);
            tabControl1.Location = new Point(0, 51);
            tabControl1.Multiline = true;
            tabControl1.Name = "tabControl1";
            tabControl1.Padding = new Point(40, 0);
            tabControl1.SelectedIndex = 0;
            tabControl1.ShowToolTips = true;
            tabControl1.Size = new Size(1148, 637);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 1;
            tabControl1.DrawItem += tabControl1_DrawItem;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            tabControl1.MouseDown += tabControl1_MouseDown;
            tabControl1.MouseLeave += tabControl1_MouseLeave;
            tabControl1.MouseMove += tabControl1_MouseMove;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Transparent;
            tabPage1.BackgroundImageLayout = ImageLayout.None;
            tabPage1.Controls.Add(richTextBox1);
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 44);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1140, 589);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Untitled";
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(43, 3);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(1094, 583);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Dock = DockStyle.Left;
            panel1.ForeColor = Color.Transparent;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(2);
            panel1.Size = new Size(40, 583);
            panel1.TabIndex = 1;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 44);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1140, 589);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 44);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1140, 589);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 44);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1140, 589);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "tabPage4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lineColLabel, toolStripStatusLabel1, char_count, statusStripSpacer, zoomLabel });
            statusStrip1.Location = new Point(0, 688);
            statusStrip1.MinimumSize = new Size(300, 0);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1148, 34);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lineColLabel
            // 
            lineColLabel.Name = "lineColLabel";
            lineColLabel.Size = new Size(102, 28);
            lineColLabel.Text = "Ln 1, Col 1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.AutoSize = false;
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(368, 28);
            toolStripStatusLabel1.Spring = true;
            // 
            // char_count
            // 
            char_count.Name = "char_count";
            char_count.Size = new Size(173, 28);
            char_count.Text = "Character Count: 1";
            // 
            // statusStripSpacer
            // 
            statusStripSpacer.Name = "statusStripSpacer";
            statusStripSpacer.Size = new Size(368, 28);
            statusStripSpacer.Spring = true;
            // 
            // zoomLabel
            // 
            zoomLabel.Name = "zoomLabel";
            zoomLabel.Size = new Size(122, 28);
            zoomLabel.Text = "Zoom: 100%";
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1148, 722);
            Controls.Add(tabControl1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Notepad";
            DragDrop += Form1_DragDrop;
            DragEnter += Form1_DragEnter;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newNoteToolStripMenuItem;
        private ToolStripMenuItem openNoteToolStripMenuItem;
        private ToolStripMenuItem saveNoteToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem darkModeToolStripMenuItem;
        private ToolStripMenuItem tabAlignmentToolStripMenuItem;
        private ToolStripMenuItem topToolStripMenuItem;
        private ToolStripMenuItem leftToolStripMenuItem;
        private ToolStripMenuItem bottomToolStripMenuItem;
        private ToolStripMenuItem rightToolStripMenuItem;
        private ToolStripMenuItem changeFontToolStripMenuItem;
        private ToolStripMenuItem uIFontToolStripMenuItem;
        private ToolStripMenuItem tabFontToolStripMenuItem;
        private ToolStripMenuItem showLineNumbersToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem clearTabsMenuStripItem;
        private ToolStripMenuItem resetZoomToolStripMenuItem;
        private ToolStripMenuItem wordWrapToolStripMenuItem;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private RichTextBox richTextBox1;
        private Panel panel1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel zoomLabel;
        private ToolStripStatusLabel char_count;
        private ToolStripStatusLabel statusStripSpacer;
        private ToolStripMenuItem showStatusBarToolStripMenuItem;
        private ToolStripStatusLabel lineColLabel;
        private ToolStripStatusLabel toolStripStatusLabel1;
    }
}
