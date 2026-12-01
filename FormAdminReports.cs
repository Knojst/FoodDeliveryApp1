using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormAdminReports : Form
    {
        public FormAdminReports()
        {
            InitializeComponent();
            this.Load += FormAdminReports_Load;
            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;
        }

        private void FormAdminReports_Load(object sender, EventArgs e) => LoadReport();

        private void LoadReport()
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                // Отчет: сколько раз заказывали каждое блюдо и на какую сумму
                string sql = @"
                    SELECT d.name AS 'Блюдо', 
                           SUM(oi.quantity) AS 'Всего заказано (шт)',
                           SUM(oi.quantity * oi.price) AS 'Общая выручка (руб)'
                    FROM order_items oi
                    JOIN dishes d ON oi.dish_id = d.id
                    JOIN orders o ON oi.order_id = o.id
                    WHERE o.status != 'cancelled'
                    GROUP BY d.id, d.name
                    ORDER BY SUM(oi.quantity) DESC";
                using var adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvReports.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadReport();

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormAdminMain().Show();
            this.Hide();
        }
    }
}