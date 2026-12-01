namespace FoodDeliveryApp
{
    partial class FormRegister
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
            lblTitle = new Label();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblPassword2 = new Label();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblLogin = new Label();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtPassword2 = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblHouse = new Label();
            lblApt = new Label();
            lblStreet = new Label();
            lblCity = new Label();
            txtApt = new TextBox();
            txtHouse = new TextBox();
            txtStreet = new TextBox();
            txtCity = new TextBox();
            btnRegister = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(138, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(155, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Регистрация клиента";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(28, 42);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(76, 20);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Фамилия:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(28, 65);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(175, 27);
            txtLastName.TabIndex = 2;
            // 
            // lblPassword2
            // 
            lblPassword2.AutoSize = true;
            lblPassword2.Location = new Point(210, 201);
            lblPassword2.Name = "lblPassword2";
            lblPassword2.Size = new Size(119, 20);
            lblPassword2.TabIndex = 3;
            lblPassword2.Text = "Повтор пароля:";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(28, 95);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(42, 20);
            lblFirstName.TabIndex = 4;
            lblFirstName.Text = "Имя:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(28, 118);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(175, 27);
            txtFirstName.TabIndex = 5;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new Point(210, 42);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(75, 20);
            lblMiddleName.TabIndex = 6;
            lblMiddleName.Text = "Отчество:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(210, 65);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(175, 27);
            txtMiddleName.TabIndex = 7;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(29, 148);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(55, 20);
            lblLogin.TabIndex = 8;
            lblLogin.Text = "Логин:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(28, 171);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(175, 27);
            txtLogin.TabIndex = 9;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(210, 171);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(175, 27);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(210, 148);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 20);
            lblPassword.TabIndex = 11;
            lblPassword.Text = "Пароль:";
            // 
            // txtPassword2
            // 
            txtPassword2.Location = new Point(210, 224);
            txtPassword2.Name = "txtPassword2";
            txtPassword2.PasswordChar = '*';
            txtPassword2.Size = new Size(171, 27);
            txtPassword2.TabIndex = 12;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(28, 201);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(72, 20);
            lblPhone.TabIndex = 13;
            lblPhone.Text = "Телефон:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(28, 224);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(175, 27);
            txtPhone.TabIndex = 14;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(29, 254);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 15;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(28, 277);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(353, 27);
            txtEmail.TabIndex = 16;
            // 
            // lblHouse
            // 
            lblHouse.AutoSize = true;
            lblHouse.Location = new Point(299, 307);
            lblHouse.Name = "lblHouse";
            lblHouse.Size = new Size(42, 20);
            lblHouse.TabIndex = 17;
            lblHouse.Text = "Дом:";
            // 
            // lblApt
            // 
            lblApt.AutoSize = true;
            lblApt.Location = new Point(29, 369);
            lblApt.Name = "lblApt";
            lblApt.Size = new Size(78, 20);
            lblApt.TabIndex = 18;
            lblApt.Text = "Квартира:";
            // 
            // lblStreet
            // 
            lblStreet.AutoSize = true;
            lblStreet.Location = new Point(168, 307);
            lblStreet.Name = "lblStreet";
            lblStreet.Size = new Size(55, 20);
            lblStreet.TabIndex = 19;
            lblStreet.Text = "Улица:";
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Location = new Point(28, 307);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(54, 20);
            lblCity.TabIndex = 20;
            lblCity.Text = "Город:";
            // 
            // txtApt
            // 
            txtApt.Location = new Point(29, 392);
            txtApt.Name = "txtApt";
            txtApt.Size = new Size(125, 27);
            txtApt.TabIndex = 21;
            // 
            // txtHouse
            // 
            txtHouse.Location = new Point(299, 330);
            txtHouse.Name = "txtHouse";
            txtHouse.Size = new Size(125, 27);
            txtHouse.TabIndex = 22;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(160, 330);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(125, 27);
            txtStreet.TabIndex = 23;
            // 
            // txtCity
            // 
            txtCity.Location = new Point(29, 330);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(124, 27);
            txtCity.TabIndex = 24;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(29, 436);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(174, 51);
            btnRegister.TabIndex = 25;
            btnRegister.Text = "Зарегистрироваться";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(235, 436);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(174, 51);
            btnBack.TabIndex = 26;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 513);
            Controls.Add(btnBack);
            Controls.Add(btnRegister);
            Controls.Add(txtCity);
            Controls.Add(txtStreet);
            Controls.Add(txtHouse);
            Controls.Add(txtApt);
            Controls.Add(lblCity);
            Controls.Add(lblStreet);
            Controls.Add(lblApt);
            Controls.Add(lblHouse);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtPassword2);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Controls.Add(lblLogin);
            Controls.Add(txtMiddleName);
            Controls.Add(lblMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(lblPassword2);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Регистрация";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblPassword2;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblMiddleName;
        private TextBox txtMiddleName;
        private Label lblLogin;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtPassword2;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblHouse;
        private Label lblApt;
        private Label lblStreet;
        private Label lblCity;
        private TextBox txtApt;
        private TextBox txtHouse;
        private TextBox txtStreet;
        private TextBox txtCity;
        private Button btnRegister;
        private Button btnBack;
    }
}