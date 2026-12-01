using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormClientProfile : Form
    {
        public FormClientProfile()
        {
            InitializeComponent();

            this.Load += FormClientProfile_Load;
            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;
        }

        private void FormClientProfile_Load(object sender, EventArgs e)
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                string sql = "SELECT phone_enc, email FROM users WHERE id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", CurrentUser.Id);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string encPhone = reader.IsDBNull(0) ? "" : reader.GetString(0);
                    // Расшифровываем телефон для показа
                    txtPhone.Text = CaesarHelper.Decrypt(encPhone);
                    txtEmail.Text = reader.IsDBNull(1) ? "" : reader.GetString(1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки профиля: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                // Шифруем телефон перед сохранением
                string encPhone = CaesarHelper.Encrypt(txtPhone.Text.Trim());

                string sql = "UPDATE users SET phone_enc = @phone, email = @email WHERE id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@phone", encPhone);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@id", CurrentUser.Id);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Профиль обновлен!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormClientMain().Show();
            this.Hide();
        }
    }
}