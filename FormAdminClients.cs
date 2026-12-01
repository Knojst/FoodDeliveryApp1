using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormAdminClients : Form
    {
        public FormAdminClients()
        {
            InitializeComponent();
            this.Load += FormAdminClients_Load;
            btnBlock.Click += btnBlock_Click;
            btnBack.Click += btnBack_Click;
        }

        private void FormAdminClients_Load(object sender, EventArgs e) => LoadClients();

        private void LoadClients()
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT id, last_name AS 'Фамилия', first_name AS 'Имя', login AS 'Логин', 
                           email AS 'Email', is_blocked AS 'Заблокирован' 
                           FROM users WHERE role = 'client'";
            using var adapter = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvClients.DataSource = dt;
            if (dgvClients.Columns["id"] != null) dgvClients.Columns["id"].Visible = false;
        }

        private void btnBlock_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvClients.CurrentRow.Cells["id"].Value);
            bool isBlocked = Convert.ToBoolean(dgvClients.CurrentRow.Cells["Заблокирован"].Value);

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                string sql = "UPDATE users SET is_blocked = @b WHERE id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@b", !isBlocked);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                LoadClients();
                MessageBox.Show(isBlocked ? "Клиент разблокирован" : "Клиент заблокирован");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormAdminMain().Show();
            this.Hide();
        }
    }
}