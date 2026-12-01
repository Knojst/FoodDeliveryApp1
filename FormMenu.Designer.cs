namespace FoodDeliveryApp
{
    partial class FormMenu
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
            cmbCategory = new ComboBox();
            label1 = new Label();
            dgvDishes = new DataGridView();
            label2 = new Label();
            txtQuantity = new TextBox();
            label3 = new Label();
            btnAdd = new Button();
            dgvCart = new DataGridView();
            label4 = new Label();
            btnCheckout = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(490, 32);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(280, 28);
            cmbCategory.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(490, 9);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 1;
            label1.Text = "Категории:";
            // 
            // dgvDishes
            // 
            dgvDishes.AllowUserToAddRows = false;
            dgvDishes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDishes.Location = new Point(20, 32);
            dgvDishes.Name = "dgvDishes";
            dgvDishes.ReadOnly = true;
            dgvDishes.RowHeadersWidth = 51;
            dgvDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDishes.Size = new Size(450, 350);
            dgvDishes.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 9);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 3;
            label2.Text = "Таблица блюд:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(20, 414);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(125, 27);
            txtQuantity.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 390);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 5;
            label3.Text = "Количество:";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(295, 407);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(159, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Добавить в корзину";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(490, 104);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersWidth = 51;
            dgvCart.Size = new Size(280, 278);
            dgvCart.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(490, 72);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 8;
            label4.Text = "Корзина";
            // 
            // btnCheckout
            // 
            btnCheckout.Location = new Point(490, 407);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(136, 29);
            btnCheckout.TabIndex = 9;
            btnCheckout.Text = "Оформить заказ";
            btnCheckout.UseVisualStyleBackColor = true;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(632, 407);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(138, 29);
            btnBack.TabIndex = 10;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 453);
            Controls.Add(btnBack);
            Controls.Add(btnCheckout);
            Controls.Add(label4);
            Controls.Add(dgvCart);
            Controls.Add(btnAdd);
            Controls.Add(label3);
            Controls.Add(txtQuantity);
            Controls.Add(label2);
            Controls.Add(dgvDishes);
            Controls.Add(label1);
            Controls.Add(cmbCategory);
            Name = "FormMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Меню";
            Load += FormMenu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDishes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCategory;
        private Label label1;
        private DataGridView dgvDishes;
        private Label label2;
        private TextBox txtQuantity;
        private Label label3;
        private Button btnAdd;
        private DataGridView dgvCart;
        private Label label4;
        private Button btnCheckout;
        private Button btnBack;
    }
}