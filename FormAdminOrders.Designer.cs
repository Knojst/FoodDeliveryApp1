namespace FoodDeliveryApp
{
    partial class FormAdminOrders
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
            dgvOrders = new DataGridView();
            cmbCouriers = new ComboBox();
            label1 = new Label();
            btnAssign = new Button();
            cmbStatus = new ComboBox();
            label2 = new Label();
            btnUpdateStatus = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(12, 12);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.Size = new Size(776, 337);
            dgvOrders.TabIndex = 0;
            // 
            // cmbCouriers
            // 
            cmbCouriers.FormattingEnabled = true;
            cmbCouriers.Location = new Point(12, 375);
            cmbCouriers.Name = "cmbCouriers";
            cmbCouriers.Size = new Size(157, 28);
            cmbCouriers.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 352);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 2;
            label1.Text = "Выбор курьера:";
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(12, 409);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(157, 29);
            btnAssign.TabIndex = 3;
            btnAssign.Text = "Назначить курьера";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(335, 375);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(157, 28);
            cmbStatus.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(335, 352);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 5;
            label2.Text = "Статус:";
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(335, 409);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(157, 29);
            btnUpdateStatus.TabIndex = 6;
            btnUpdateStatus.Text = "Обновить статус";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(615, 409);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(157, 29);
            btnBack.TabIndex = 7;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormAdminOrders
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnUpdateStatus);
            Controls.Add(label2);
            Controls.Add(cmbStatus);
            Controls.Add(btnAssign);
            Controls.Add(label1);
            Controls.Add(cmbCouriers);
            Controls.Add(dgvOrders);
            Name = "FormAdminOrders";
            Text = "Управление заказами и курьерами";
            Load += FormAdminOrders_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrders;
        private ComboBox cmbCouriers;
        private Label label1;
        private Button btnAssign;
        private ComboBox cmbStatus;
        private Label label2;
        private Button btnUpdateStatus;
        private Button btnBack;
    }
}