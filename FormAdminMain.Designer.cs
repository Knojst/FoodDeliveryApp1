namespace FoodDeliveryApp
{
    partial class FormAdminMain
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
            btnCouriers = new Button();
            btnLogout = new Button();
            btnOrders = new Button();
            btnClients = new Button();
            btnReports = new Button();
            btnMenu = new Button();
            lblWelcome = new Label();
            SuspendLayout();
            // 
            // btnCouriers
            // 
            btnCouriers.Location = new Point(251, 194);
            btnCouriers.Name = "btnCouriers";
            btnCouriers.Size = new Size(201, 84);
            btnCouriers.TabIndex = 0;
            btnCouriers.Text = "Курьеры";
            btnCouriers.UseVisualStyleBackColor = true;
            btnCouriers.Click += btnCouriers_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(251, 295);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(201, 84);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Выйти";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(30, 95);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(201, 84);
            btnOrders.TabIndex = 2;
            btnOrders.Text = "Заказы";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnClients
            // 
            btnClients.Location = new Point(30, 194);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(201, 84);
            btnClients.TabIndex = 3;
            btnClients.Text = "Клиенты";
            btnClients.UseVisualStyleBackColor = true;
            btnClients.Click += btnClients_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(30, 295);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(201, 84);
            btnReports.TabIndex = 4;
            btnReports.Text = "Отчёты";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnMenu
            // 
            btnMenu.Location = new Point(251, 95);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(201, 84);
            btnMenu.TabIndex = 5;
            btnMenu.Text = "Меню";
            btnMenu.UseVisualStyleBackColor = true;
            btnMenu.Click += btnMenu_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F);
            lblWelcome.Location = new Point(90, 30);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(321, 37);
            lblWelcome.TabIndex = 6;
            lblWelcome.Text = "Панель администратора";
            // 
            // FormAdminMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 413);
            Controls.Add(lblWelcome);
            Controls.Add(btnMenu);
            Controls.Add(btnReports);
            Controls.Add(btnClients);
            Controls.Add(btnOrders);
            Controls.Add(btnLogout);
            Controls.Add(btnCouriers);
            Name = "FormAdminMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Панель администратора";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCouriers;
        private Button btnLogout;
        private Button btnOrders;
        private Button btnClients;
        private Button btnReports;
        private Button btnMenu;
        private Label lblWelcome;
    }
}