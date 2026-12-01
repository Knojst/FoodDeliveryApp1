using System;
using System.Windows.Forms;

namespace FoodDeliveryApp
{
    public partial class FormWelcome : Form
    {
        public FormWelcome()
        {
            InitializeComponent();

            // Привязываем кнопки к коду вручную (на случай если в конструкторе слетело)
            btnLogin.Click += btnLogin_Click;
            btnRegister.Click += btnRegister_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new FormLogin();
                form.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии формы входа:\n" + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new FormRegister();
                form.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии формы регистрации:\n" + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}