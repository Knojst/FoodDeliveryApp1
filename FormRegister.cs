using FoodDeliveryApp.Helpers;
using MySql.Data.MySqlClient;

namespace FoodDeliveryApp
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtCity.Text) ||
                string.IsNullOrWhiteSpace(txtStreet.Text) ||
                string.IsNullOrWhiteSpace(txtHouse.Text))
            {
                MessageBox.Show("Заполните обязательные поля.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtPassword2.Text)
            {
                MessageBox.Show("Пароли не совпадают.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Пароль должен быть не менее 6 символов.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hash = PasswordHelper.HashPassword(txtPassword.Text);
            string phoneEnc = CaesarHelper.Encrypt(txtPhone.Text.Trim());

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                // Проверка уникальности логина
                using (var check = new MySqlCommand(
                    "SELECT COUNT(*) FROM users WHERE login = @login", conn))
                {
                    check.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                    int count = Convert.ToInt32(check.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Логин уже занят.", "Внимание",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Вставка пользователя
                string sqlUser = @"INSERT INTO users
                    (last_name, first_name, middle_name, login, password_hash, role, phone_enc, email)
                    VALUES (@ln, @fn, @mn, @login, @hash, 'client', @phone, @email);
                    SELECT LAST_INSERT_ID();";

                int newId;
                using (var cmd = new MySqlCommand(sqlUser, conn))
                {
                    cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@mn", txtMiddleName.Text.Trim());
                    cmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                    cmd.Parameters.AddWithValue("@hash", hash);
                    cmd.Parameters.AddWithValue("@phone", phoneEnc);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Вставка адреса
                string sqlAddr = @"INSERT INTO addresses
                    (client_id, city, street, house, apartment, is_default)
                    VALUES (@cid, @city, @street, @house, @apt, 1)";
                using (var cmd = new MySqlCommand(sqlAddr, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", newId);
                    cmd.Parameters.AddWithValue("@city", txtCity.Text.Trim());
                    cmd.Parameters.AddWithValue("@street", txtStreet.Text.Trim());
                    cmd.Parameters.AddWithValue("@house", txtHouse.Text.Trim());
                    cmd.Parameters.AddWithValue("@apt", txtApt.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                var loginForm = new FormLogin();
                loginForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var form = new FormWelcome();
            form.Show();
            this.Hide();
        }
    }
}