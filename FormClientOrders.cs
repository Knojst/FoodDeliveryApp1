using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormClientOrders : Form
    {
        public FormClientOrders()
        {
            InitializeComponent();

            this.Load += FormClientOrders_Load;
            btnBack.Click += btnBack_Click;
        }

        private void FormClientOrders_Load(object sender, EventArgs e)
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT o.order_number AS 'Номер заказа', 
                           o.created_at AS 'Дата', 
                           o.status AS 'Статус',
                           CONCAT(c.last_name, ' ', c.first_name) AS 'Курьер',
                           IFNULL((SELECT SUM(quantity * price) FROM order_items WHERE order_id = o.id), 0) AS 'Сумма'
                    FROM orders o
                    LEFT JOIN couriers c ON o.courier_id = c.id
                    WHERE o.client_id = @cid
                    ORDER BY o.created_at DESC";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cid", CurrentUser.Id);

                using var adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvOrders.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormClientMain().Show();
            this.Hide();
        }
    }
}