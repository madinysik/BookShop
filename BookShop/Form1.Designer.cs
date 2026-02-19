namespace BookShop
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
            menuStrip1 = new MenuStrip();
            Exit = new ToolStripMenuItem();
            Edit = new ToolStripMenuItem();
            Add = new ToolStripMenuItem();
            Delete = new ToolStripMenuItem();
            BookList = new DataGridView();
            InfoBook = new GroupBox();
            rbNo = new RadioButton();
            rbYes = new RadioButton();
            label3 = new Label();
            txtAuthor = new TextBox();
            label2 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            Filter = new GroupBox();
            FilterGenre = new ComboBox();
            label5 = new Label();
            FilterAuthor = new ComboBox();
            label4 = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BookList).BeginInit();
            InfoBook.SuspendLayout();
            Filter.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { Exit, Edit, Add, Delete });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(852, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // Exit
            // 
            Exit.BackColor = SystemColors.ActiveCaption;
            Exit.Name = "Exit";
            Exit.Size = new Size(67, 24);
            Exit.Text = "Выйти";
            Exit.Click += Exit_Click;
            // 
            // Edit
            // 
            Edit.BackColor = SystemColors.ActiveCaption;
            Edit.Name = "Edit";
            Edit.Size = new Size(92, 24);
            Edit.Text = "Изменить";
            Edit.Click += Edit_Click;
            // 
            // Add
            // 
            Add.BackColor = SystemColors.ActiveCaption;
            Add.Name = "Add";
            Add.Size = new Size(90, 24);
            Add.Text = "Добавить";
            Add.Click += Add_Click;
            // 
            // Delete
            // 
            Delete.BackColor = SystemColors.ActiveCaption;
            Delete.Name = "Delete";
            Delete.Size = new Size(79, 24);
            Delete.Text = "Удалить";
            Delete.Click += Delete_Click;
            // 
            // BookList
            // 
            BookList.AllowUserToAddRows = false;
            BookList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            BookList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BookList.Location = new Point(12, 30);
            BookList.MultiSelect = false;
            BookList.Name = "BookList";
            BookList.ReadOnly = true;
            BookList.RowHeadersWidth = 51;
            BookList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BookList.Size = new Size(510, 408);
            BookList.TabIndex = 1;
            BookList.SelectionChanged += BookList_SelectionChanged;
            // 
            // InfoBook
            // 
            InfoBook.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            InfoBook.Controls.Add(rbNo);
            InfoBook.Controls.Add(rbYes);
            InfoBook.Controls.Add(label3);
            InfoBook.Controls.Add(txtAuthor);
            InfoBook.Controls.Add(label2);
            InfoBook.Controls.Add(txtName);
            InfoBook.Controls.Add(label1);
            InfoBook.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            InfoBook.Location = new Point(528, 30);
            InfoBook.Name = "InfoBook";
            InfoBook.Size = new Size(312, 150);
            InfoBook.TabIndex = 2;
            InfoBook.TabStop = false;
            InfoBook.Text = "Информация о книге";
            // 
            // rbNo
            // 
            rbNo.AutoSize = true;
            rbNo.Checked = true;
            rbNo.Enabled = false;
            rbNo.Location = new Point(221, 88);
            rbNo.Name = "rbNo";
            rbNo.Size = new Size(58, 22);
            rbNo.TabIndex = 5;
            rbNo.TabStop = true;
            rbNo.Text = "Нет";
            rbNo.UseVisualStyleBackColor = true;
            // 
            // rbYes
            // 
            rbYes.AutoSize = true;
            rbYes.Enabled = false;
            rbYes.Location = new Point(133, 88);
            rbYes.Name = "rbYes";
            rbYes.Size = new Size(66, 22);
            rbYes.TabIndex = 4;
            rbYes.Text = "Есть";
            rbYes.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 88);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 3;
            label3.Text = "Наличие скидки:";
            // 
            // txtAuthor
            // 
            txtAuthor.BackColor = SystemColors.InactiveCaption;
            txtAuthor.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAuthor.Location = new Point(112, 52);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.ReadOnly = true;
            txtAuthor.Size = new Size(200, 27);
            txtAuthor.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 55);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 2;
            label2.Text = "Автор:";
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.InactiveCaption;
            txtName.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(112, 23);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(200, 27);
            txtName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 23);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "Название:";
            // 
            // Filter
            // 
            Filter.Controls.Add(FilterGenre);
            Filter.Controls.Add(label5);
            Filter.Controls.Add(FilterAuthor);
            Filter.Controls.Add(label4);
            Filter.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Filter.Location = new Point(528, 205);
            Filter.Name = "Filter";
            Filter.Size = new Size(312, 115);
            Filter.TabIndex = 6;
            Filter.TabStop = false;
            Filter.Text = "Фильтры";
            // 
            // FilterGenre
            // 
            FilterGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            FilterGenre.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FilterGenre.FormattingEnabled = true;
            FilterGenre.Location = new Point(76, 70);
            FilterGenre.Name = "FilterGenre";
            FilterGenre.Size = new Size(151, 28);
            FilterGenre.TabIndex = 3;
            FilterGenre.SelectedIndexChanged += FilterGenre_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(10, 73);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 2;
            label5.Text = "Жанр:";
            // 
            // FilterAuthor
            // 
            FilterAuthor.BackColor = SystemColors.InactiveCaption;
            FilterAuthor.DropDownStyle = ComboBoxStyle.DropDownList;
            FilterAuthor.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FilterAuthor.FormattingEnabled = true;
            FilterAuthor.Location = new Point(76, 30);
            FilterAuthor.Name = "FilterAuthor";
            FilterAuthor.Size = new Size(151, 28);
            FilterAuthor.TabIndex = 1;
            FilterAuthor.SelectedIndexChanged += FilterAuthor_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(10, 31);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 0;
            label4.Text = "Автор:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(852, 450);
            Controls.Add(Filter);
            Controls.Add(InfoBook);
            Controls.Add(BookList);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "✧˚࿔ Книжная лавка𝜗𝜚˚✧";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BookList).EndInit();
            InfoBook.ResumeLayout(false);
            InfoBook.PerformLayout();
            Filter.ResumeLayout(false);
            Filter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private DataGridView BookList;
        private GroupBox InfoBook;
        private RadioButton rbYes;
        private Label label3;
        private TextBox txtAuthor;
        private Label label2;
        private TextBox txtName;
        private Label label1;
        private RadioButton rbNo;
        private GroupBox Filter;
        private ComboBox FilterAuthor;
        private Label label4;
        private ComboBox FilterGenre;
        private Label label5;
        private ToolStripMenuItem Exit;
        private ToolStripMenuItem Edit;
        private ToolStripMenuItem Add;
        private ToolStripMenuItem Delete;
    }
}
