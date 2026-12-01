namespace FoodDeliveryApp
{
    partial class FormAdminMenu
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
            dgvDishes = new DataGridView();
            txtName = new TextBox();
            txtPrice = new TextBox();
            cmbCategory = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).BeginInit();
            SuspendLayout();
            // 
            // dgvDishes
            // 
            dgvDishes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDishes.Location = new Point(12, 12);
            dgvDishes.Name = "dgvDishes";
            dgvDishes.RowHeadersWidth = 51;
            dgvDishes.Size = new Size(776, 337);
            dgvDishes.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(36, 375);
            txtName.Name = "txtName";
            txtName.Size = new Size(234, 27);
            txtName.TabIndex = 1;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(286, 376);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(234, 27);
            txtPrice.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(540, 375);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(234, 28);
            cmbCategory.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(480, 409);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(580, 409);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(680, 409);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 6;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(286, 352);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 7;
            label1.Text = "Цена:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(540, 352);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 8;
            label2.Text = "Категория:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 352);
            label3.Name = "label3";
            label3.Size = new Size(80, 20);
            label3.TabIndex = 9;
            label3.Text = "Название:";
            // 
            // FormAdminMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(cmbCategory);
            Controls.Add(txtPrice);
            Controls.Add(txtName);
            Controls.Add(dgvDishes);
            Name = "FormAdminMenu";
            Text = "Управление блюдами";
            ((System.ComponentModel.ISupportInitialize)dgvDishes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDishes;
        private TextBox txtName;
        private TextBox txtPrice;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnBack;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}