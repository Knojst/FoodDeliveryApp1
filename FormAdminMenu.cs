using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormAdminMenu : Form
    {
        public FormAdminMenu()
        {
            InitializeComponent();
            this.Load += FormAdminMenu_Load;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnBack.Click += btnBack_Click;
        }

        private void FormAdminMenu_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadDishes();
        }

        private void LoadCategories()
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            using var adapter = new MySqlDataAdapter("SELECT id, name FROM categories", conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            cmbCategory.DataSource = dt;
            cmbCategory.DisplayMember = "name";
            cmbCategory.ValueMember = "id";
        }

        private void LoadDishes()
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT d.id, c.name AS 'Категория', d.name AS 'Блюдо', d.price AS 'Цена', d.is_available AS 'В наличии' 
                           FROM dishes d JOIN categories c ON d.category_id = c.id";
            using var adapter = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvDishes.DataSource = dt;
            if (dgvDishes.Columns["id"] != null) dgvDishes.Columns["id"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbCategory.SelectedValue == null) return;
            if (!decimal.TryParse(txtPrice.Text, out decimal price)) { MessageBox.Show("Неверная цена"); return; }

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                string sql = "INSERT INTO dishes (category_id, name, price) VALUES (@cat, @name, @price)";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.ExecuteNonQuery();
                LoadDishes();
                MessageBox.Show("Блюдо добавлено");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDishes.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvDishes.CurrentRow.Cells["id"].Value);

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                using var cmd = new MySqlCommand("DELETE FROM dishes WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                LoadDishes();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления (возможно, блюдо уже заказано): " + ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormAdminMain().Show();
            this.Hide();
        }
    }
}