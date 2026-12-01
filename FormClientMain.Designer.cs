namespace FoodDeliveryApp
{
    partial class FormClientMain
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
            lblWelcome = new Label();
            btnMyOrders = new Button();
            btnLogout = new Button();
            btnMenu = new Button();
            btnProfile = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(153, 62);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(147, 20);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Добро пожаловать!";
            // 
            // btnMyOrders
            // 
            btnMyOrders.Location = new Point(252, 125);
            btnMyOrders.Name = "btnMyOrders";
            btnMyOrders.Size = new Size(164, 71);
            btnMyOrders.TabIndex = 1;
            btnMyOrders.Text = "Мои заказы";
            btnMyOrders.UseVisualStyleBackColor = true;
            btnMyOrders.Click += btnMyOrders_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(252, 219);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(164, 72);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Выйти";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnMenu
            // 
            btnMenu.Location = new Point(60, 125);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(164, 71);
            btnMenu.TabIndex = 3;
            btnMenu.Text = "Меню/Новый заказ";
            btnMenu.UseVisualStyleBackColor = true;
            btnMenu.Click += btnMenu_Click;
            // 
            // btnProfile
            // 
            btnProfile.Location = new Point(60, 219);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(164, 72);
            btnProfile.TabIndex = 4;
            btnProfile.Text = "Профиль";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // FormClientMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 373);
            Controls.Add(btnProfile);
            Controls.Add(btnMenu);
            Controls.Add(btnLogout);
            Controls.Add(btnMyOrders);
            Controls.Add(lblWelcome);
            Name = "FormClientMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Личный кабинет клиента";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnMyOrders;
        private Button btnLogout;
        private Button btnMenu;
        private Button btnProfile;
    }
}