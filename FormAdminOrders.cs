using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormAdminOrders : Form
    {
        public FormAdminOrders()
        {
            InitializeComponent();
            this.Load += FormAdminOrders_Load;
            btnAssign.Click += btnAssign_Click;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            btnBack.Click += btnBack_Click;

            // Заполняем статусы
            cmbStatus.Items.AddRange(new string[] { "new", "cooking", "delivering", "delivered", "cancelled" });
        }

        private void FormAdminOrders_Load(object sender, EventArgs e)
        {
            LoadOrders();
            LoadCouriers();
        }

        private void LoadOrders()
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                string sql = @"
                    SELECT o.id, o.order_number AS 'Номер', 
                           CONCAT(u.last_name, ' ', u.first_name) AS 'Клиент',
                           o.status AS 'Статус',
                           CONCAT(c.last_name, ' ', c.first_name) AS 'Курьер',
                           IFNULL((SELECT SUM(quantity * price) FROM order_items WHERE order_id = o.id), 0) AS 'Сумма'
                    FROM orders o
                    JOIN users u ON o.client_id = u.id
                    LEFT JOIN couriers c ON o.courier_id = c.id
                    ORDER BY o.created_at DESC";
                using var adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvOrders.DataSource = dt;
                if (dgvOrders.Columns["id"] != null) dgvOrders.Columns["id"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadCouriers()
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                string sql = "SELECT id, CONCAT(last_name, ' ', first_name) AS Name FROM couriers";
                using var adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbCouriers.DataSource = dt;
                cmbCouriers.DisplayMember = "Name";
                cmbCouriers.ValueMember = "id";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null || cmbCouriers.SelectedValue == null) return;

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["id"].Value);
            int courierId = Convert.ToInt32(cmbCouriers.SelectedValue);

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                // Назначаем курьера и ставим статус "в доставке"
                string sql = "UPDATE orders SET courier_id = @cid, status = 'delivering' WHERE id = @oid";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cid", courierId);
                cmd.Parameters.AddWithValue("@oid", orderId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Курьер назначен!");
                LoadOrders(); // Обновить таблицу
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null || cmbStatus.SelectedItem == null) return;

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["id"].Value);
            string status = cmbStatus.SelectedItem.ToString();

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                string sql = "UPDATE orders SET status = @status WHERE id = @oid";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@oid", orderId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Статус обновлен!");
                LoadOrders();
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