namespace MSA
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
            splitContainer1 = new SplitContainer();
            groupBox1 = new GroupBox();
            b_del = new Button();
            b_edit = new Button();
            b_add = new Button();
            dataGridView1 = new DataGridView();
            toolStrip1 = new ToolStrip();
            create = new ToolStripButton();
            open = new ToolStripButton();
            save = new ToolStripButton();
            save_as = new ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 25);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.AutoScroll = true;
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Size = new Size(710, 403);
            splitContainer1.SplitterDistance = 236;
            splitContainer1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(b_del);
            groupBox1.Controls.Add(b_edit);
            groupBox1.Controls.Add(b_add);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(236, 403);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // b_del
            // 
            b_del.Dock = DockStyle.Top;
            b_del.Location = new Point(3, 81);
            b_del.Name = "b_del";
            b_del.Size = new Size(230, 29);
            b_del.TabIndex = 2;
            b_del.Text = "Удалить строку";
            b_del.UseVisualStyleBackColor = true;
            b_del.Click += b_del_Click;
            // 
            // b_edit
            // 
            b_edit.Dock = DockStyle.Top;
            b_edit.Location = new Point(3, 52);
            b_edit.Name = "b_edit";
            b_edit.Size = new Size(230, 29);
            b_edit.TabIndex = 1;
            b_edit.Text = "Редактировать";
            b_edit.UseVisualStyleBackColor = true;
            b_edit.Click += b_edit_Click;
            // 
            // b_add
            // 
            b_add.Dock = DockStyle.Top;
            b_add.Location = new Point(3, 23);
            b_add.Name = "b_add";
            b_add.Size = new Size(230, 29);
            b_add.TabIndex = 0;
            b_add.Text = "Добавить товар";
            b_add.UseVisualStyleBackColor = true;
            b_add.Click += b_add_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(470, 403);
            dataGridView1.TabIndex = 0;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = SystemColors.ControlDark;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { create, open, save, save_as });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(710, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // create
            // 
            create.DisplayStyle = ToolStripItemDisplayStyle.Image;
            create.ImageTransparentColor = Color.Magenta;
            create.Name = "create";
            create.Size = new Size(29, 22);
            create.Text = "create";
            create.Click += create_Click;
            // 
            // open
            // 
            open.DisplayStyle = ToolStripItemDisplayStyle.Image;
            open.ImageTransparentColor = Color.Magenta;
            open.Name = "open";
            open.Size = new Size(29, 22);
            open.Text = "open";
            open.Click += open_Click;
            // 
            // save
            // 
            save.DisplayStyle = ToolStripItemDisplayStyle.Image;
            save.ImageTransparentColor = Color.Magenta;
            save.Name = "save";
            save.Size = new Size(29, 22);
            save.Text = "save";
            save.Click += save_Click;
            // 
            // save_as
            // 
            save_as.DisplayStyle = ToolStripItemDisplayStyle.Image;
            save_as.ImageTransparentColor = Color.Magenta;
            save_as.Name = "save_as";
            save_as.Size = new Size(29, 22);
            save_as.Text = "save_as";
            save_as.Click += save_as_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(710, 428);
            Controls.Add(splitContainer1);
            Controls.Add(toolStrip1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private SplitContainer splitContainer1;
        private DataGridView dataGridView1;
        private ToolStrip toolStrip1;
        private ToolStripButton create;
        private ToolStripButton open;
        private ToolStripButton save;
        private ToolStripButton save_as;
        private GroupBox groupBox1;
        private Button b_edit;
        private Button b_add;
        private Button b_del;
    }
}
