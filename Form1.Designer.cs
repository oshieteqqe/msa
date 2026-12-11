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
            splitContainer2 = new SplitContainer();
            btnSortPriceDesc = new Button();
            btnSortPriceAsc = new Button();
            btnSortName = new Button();
            splitter2 = new Splitter();
            Фильтр = new GroupBox();
            btnApplyFilter = new Button();
            btnClearFilter = new Button();
            txtFilter = new TextBox();
            splitter1 = new Splitter();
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
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            Фильтр.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 27);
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
            splitContainer1.Size = new Size(710, 401);
            splitContainer1.SplitterDistance = 236;
            splitContainer1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(splitContainer2);
            groupBox1.Controls.Add(splitter2);
            groupBox1.Controls.Add(Фильтр);
            groupBox1.Controls.Add(splitter1);
            groupBox1.Controls.Add(b_del);
            groupBox1.Controls.Add(b_edit);
            groupBox1.Controls.Add(b_add);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(236, 401);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(3, 261);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(btnSortPriceDesc);
            splitContainer2.Panel1.Controls.Add(btnSortPriceAsc);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(btnSortName);
            splitContainer2.Size = new Size(230, 137);
            splitContainer2.SplitterDistance = 76;
            splitContainer2.TabIndex = 6;
            // 
            // btnSortPriceDesc
            // 
            btnSortPriceDesc.Dock = DockStyle.Top;
            btnSortPriceDesc.Location = new Point(0, 29);
            btnSortPriceDesc.Name = "btnSortPriceDesc";
            btnSortPriceDesc.Size = new Size(76, 29);
            btnSortPriceDesc.TabIndex = 1;
            btnSortPriceDesc.Text = "Цена ↓";
            btnSortPriceDesc.UseVisualStyleBackColor = true;
            btnSortPriceDesc.Click += btnSortPriceDesc_Click;
            // 
            // btnSortPriceAsc
            // 
            btnSortPriceAsc.Dock = DockStyle.Top;
            btnSortPriceAsc.Location = new Point(0, 0);
            btnSortPriceAsc.Name = "btnSortPriceAsc";
            btnSortPriceAsc.Size = new Size(76, 29);
            btnSortPriceAsc.TabIndex = 0;
            btnSortPriceAsc.Text = "Цена ↑";
            btnSortPriceAsc.UseVisualStyleBackColor = true;
            btnSortPriceAsc.Click += btnSortPriceAsc_Click;
            // 
            // btnSortName
            // 
            btnSortName.Dock = DockStyle.Top;
            btnSortName.Location = new Point(0, 0);
            btnSortName.Name = "btnSortName";
            btnSortName.Size = new Size(150, 29);
            btnSortName.TabIndex = 0;
            btnSortName.Text = "Имя (А-Я)";
            btnSortName.UseVisualStyleBackColor = true;
            btnSortName.Click += btnSortName_Click;
            // 
            // splitter2
            // 
            splitter2.Dock = DockStyle.Top;
            splitter2.Location = new Point(3, 229);
            splitter2.Name = "splitter2";
            splitter2.Size = new Size(230, 32);
            splitter2.TabIndex = 5;
            splitter2.TabStop = false;
            splitter2.Visible = false;
            // 
            // Фильтр
            // 
            Фильтр.Controls.Add(btnApplyFilter);
            Фильтр.Controls.Add(btnClearFilter);
            Фильтр.Controls.Add(txtFilter);
            Фильтр.Dock = DockStyle.Top;
            Фильтр.Location = new Point(3, 142);
            Фильтр.Name = "Фильтр";
            Фильтр.Size = new Size(230, 87);
            Фильтр.TabIndex = 4;
            Фильтр.TabStop = false;
            Фильтр.Text = "Фильтр";
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Dock = DockStyle.Right;
            btnApplyFilter.Location = new Point(103, 50);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(124, 34);
            btnApplyFilter.TabIndex = 2;
            btnApplyFilter.Text = "Применить";
            btnApplyFilter.UseVisualStyleBackColor = true;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Dock = DockStyle.Left;
            btnClearFilter.Location = new Point(3, 50);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(94, 34);
            btnClearFilter.TabIndex = 1;
            btnClearFilter.Text = "Очистить";
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // txtFilter
            // 
            txtFilter.Dock = DockStyle.Top;
            txtFilter.Location = new Point(3, 23);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(224, 27);
            txtFilter.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.Dock = DockStyle.Top;
            splitter1.Location = new Point(3, 110);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(230, 32);
            splitter1.TabIndex = 3;
            splitter1.TabStop = false;
            splitter1.Visible = false;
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
            dataGridView1.Size = new Size(470, 401);
            dataGridView1.TabIndex = 0;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = SystemColors.ControlDark;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { create, open, save, save_as });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(710, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // create
            // 
            create.DisplayStyle = ToolStripItemDisplayStyle.Image;
            create.Image = Properties.Resources.icons8_плюс_50;
            create.ImageTransparentColor = Color.Magenta;
            create.Name = "create";
            create.Size = new Size(29, 24);
            create.Text = "create";
            create.Click += create_Click;
            // 
            // open
            // 
            open.DisplayStyle = ToolStripItemDisplayStyle.Image;
            open.Image = Properties.Resources.icons8_внешняя_ссылка_128;
            open.ImageTransparentColor = Color.Magenta;
            open.Name = "open";
            open.Size = new Size(29, 24);
            open.Text = "open";
            open.Click += open_Click;
            // 
            // save
            // 
            save.DisplayStyle = ToolStripItemDisplayStyle.Image;
            save.Image = Properties.Resources.icons8_сохранить_48;
            save.ImageTransparentColor = Color.Magenta;
            save.Name = "save";
            save.Size = new Size(29, 24);
            save.Text = "save";
            save.Click += save_Click;
            // 
            // save_as
            // 
            save_as.DisplayStyle = ToolStripItemDisplayStyle.Image;
            save_as.Image = Properties.Resources.icons8_сохранить_32;
            save_as.ImageTransparentColor = Color.Magenta;
            save_as.Name = "save_as";
            save_as.Size = new Size(29, 24);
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
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            Фильтр.ResumeLayout(false);
            Фильтр.PerformLayout();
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
        private Splitter splitter1;
        private GroupBox Фильтр;
        private Button btnClearFilter;
        private Button btnApplyFilter;
        private TextBox txtFilter;
        private SplitContainer splitContainer2;
        private Button btnSortPriceAsc;
        private Button btnSortPriceDesc;
        private Button btnSortName;
        private Splitter splitter2;
    }
}
