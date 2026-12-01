using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormAdminCouriers : Form
    {
        public FormAdminCouriers()
        {
            InitializeComponent();
            this.Load += FormAdminCouriers_Load;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnBack.Click += btnBack_Click;
        }

        private void FormAdminCouriers_Load(object sender, EventArgs e) => LoadCouriers();

        private void LoadCouriers()
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            string sql = "SELECT id, last_name AS 'Фамилия', first_name AS 'Имя', phone AS 'Телефон' FROM couriers";
            using var adapter = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvCouriers.DataSource = dt;
            if (dgvCouriers.Columns["id"] != null) dgvCouriers.Columns["id"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text)) return;

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                string sql = "INSERT INTO couriers (last_name, first_name, phone) VALUES (@ln, @fn, @ph)";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ln", txtLastName.Text);
                cmd.Parameters.AddWithValue("@fn", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@ph", txtPhone.Text);
                cmd.ExecuteNonQuery();
                LoadCouriers();
                MessageBox.Show("Курьер добавлен!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCouriers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCouriers.CurrentRow.Cells["id"].Value);
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                using var cmd = new MySqlCommand("DELETE FROM couriers WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                LoadCouriers();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormAdminMain().Show();
            this.Hide();
        }
    }
}