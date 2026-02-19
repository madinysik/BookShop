namespace BookShop
{
    partial class BookEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MetkaName = new Label();
            txtTitle = new TextBox();
            label2 = new Label();
            comboAuthor = new ComboBox();
            label3 = new Label();
            comboGenre = new ComboBox();
            Discount = new GroupBox();
            rbNo = new RadioButton();
            rbYes = new RadioButton();
            btnOK = new Button();
            btnCancel = new Button();
            Discount.SuspendLayout();
            SuspendLayout();
            // 
            // MetkaName
            // 
            MetkaName.AutoSize = true;
            MetkaName.ForeColor = SystemColors.MenuHighlight;
            MetkaName.Location = new Point(-3, 0);
            MetkaName.Name = "MetkaName";
            MetkaName.Size = new Size(77, 20);
            MetkaName.TabIndex = 0;
            MetkaName.Text = "Название";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(80, -3);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(250, 27);
            txtTitle.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.MenuHighlight;
            label2.Location = new Point(0, 35);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 2;
            label2.Text = "Автор";
            // 
            // comboAuthor
            // 
            comboAuthor.DropDownStyle = ComboBoxStyle.DropDownList;
            comboAuthor.FormattingEnabled = true;
            comboAuthor.Location = new Point(80, 32);
            comboAuthor.Name = "comboAuthor";
            comboAuthor.Size = new Size(250, 28);
            comboAuthor.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.MenuHighlight;
            label3.Location = new Point(0, 78);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 4;
            label3.Text = "Жанр";
            // 
            // comboGenre
            // 
            comboGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGenre.FormattingEnabled = true;
            comboGenre.Location = new Point(80, 75);
            comboGenre.Name = "comboGenre";
            comboGenre.Size = new Size(250, 28);
            comboGenre.TabIndex = 5;
            // 
            // Discount
            // 
            Discount.Controls.Add(rbNo);
            Discount.Controls.Add(rbYes);
            Discount.ForeColor = SystemColors.MenuHighlight;
            Discount.Location = new Point(0, 120);
            Discount.Name = "Discount";
            Discount.Size = new Size(250, 80);
            Discount.TabIndex = 6;
            Discount.TabStop = false;
            Discount.Text = "Скидка";
            // 
            // rbNo
            // 
            rbNo.AutoSize = true;
            rbNo.Location = new Point(171, 38);
            rbNo.Name = "rbNo";
            rbNo.Size = new Size(55, 24);
            rbNo.TabIndex = 1;
            rbNo.Text = "Нет";
            rbNo.UseVisualStyleBackColor = true;
            // 
            // rbYes
            // 
            rbYes.AutoSize = true;
            rbYes.Location = new Point(80, 38);
            rbYes.Name = "rbYes";
            rbYes.Size = new Size(59, 24);
            rbYes.TabIndex = 0;
            rbYes.Text = "Есть";
            rbYes.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            btnOK.BackColor = SystemColors.WindowFrame;
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(286, 268);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(95, 29);
            btnOK.TabIndex = 7;
            btnOK.Text = "ОК";
            btnOK.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.WindowFrame;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(185, 268);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 29);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // BookEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 298);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(Discount);
            Controls.Add(comboGenre);
            Controls.Add(label3);
            Controls.Add(comboAuthor);
            Controls.Add(label2);
            Controls.Add(txtTitle);
            Controls.Add(MetkaName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookEditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Добавление книг";
            Discount.ResumeLayout(false);
            Discount.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label MetkaName;
        private TextBox txtTitle;
        private Label label2;
        private ComboBox comboAuthor;
        private Label label3;
        private ComboBox comboGenre;
        private GroupBox Discount;
        private RadioButton rbYes;
        private RadioButton rbNo;
        private Button btnOK;
        private Button btnCancel;
    }
}