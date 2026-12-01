using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();

            // Привязка событий
            btnLogin.Click += btnLogin_Click;
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            btnBack.Click += btnBack_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Внимание");
                return;
            }

            string hash = PasswordHelper.HashPassword(password);

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                string sql = "SELECT id, role, is_blocked, last_name, first_name FROM users WHERE login = @login AND password_hash = @hash";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", hash);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка");
                    return;
                }

                int userId = reader.GetInt32("id");
                string role = reader.GetString("role");
                bool isBlocked = reader.GetBoolean("is_blocked");
                string lastName = reader.GetString("last_name");
                string firstName = reader.GetString("first_name");

                if (isBlocked)
                {
                    MessageBox.Show("Аккаунт заблокирован.", "Доступ запрещён");
                    return;
                }

                reader.Close();

                CurrentUser.Id = userId;
                CurrentUser.Role = role;
                CurrentUser.FullName = $"{lastName} {firstName}";

                if (role == "admin")
                {
                    new FormAdminMain().Show();
                }
                else
                {
                    new FormClientMain().Show();
                }
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка");
            }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new FormRegister().Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormWelcome().Show();
            this.Hide();
        }
    }
}