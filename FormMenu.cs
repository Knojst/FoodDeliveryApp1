using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FoodDeliveryApp.Helpers;

namespace FoodDeliveryApp
{
    public partial class FormMenu : Form
    {
        DataTable cartTable;

        public FormMenu()
        {
            InitializeComponent();

            // --- ПРИВЯЗКА СОБЫТИЙ ВРУЧНУЮ ---
            this.Load += FormMenu_Load;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            btnAdd.Click += btnAdd_Click;
            btnCheckout.Click += btnCheckout_Click;
            btnBack.Click += btnBack_Click;
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("dish_id", typeof(int));
            cartTable.Columns.Add("Название", typeof(string));
            cartTable.Columns.Add("Кол-во", typeof(int));
            cartTable.Columns.Add("Цена", typeof(decimal));
            dgvCart.DataSource = cartTable;

            LoadCategories();
            LoadDishes();
        }

        private void LoadCategories()
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                string sql = "SELECT id, name FROM categories";
                using var adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                DataRow row = dt.NewRow();
                row["id"] = 0;
                row["name"] = "Все категории";
                dt.Rows.InsertAt(row, 0);

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "name";
                cmbCategory.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
            }
        }

        private void LoadDishes()
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                string sql = @"SELECT d.id, c.name AS Категория, d.name AS Блюдо, d.price AS Цена 
                               FROM dishes d 
                               JOIN categories c ON d.category_id = c.id 
                               WHERE d.is_available = 1";

                int catId = cmbCategory.SelectedValue != null ? Convert.ToInt32(cmbCategory.SelectedValue) : 0;
                if (catId > 0)
                {
                    sql += " AND d.category_id = @catId";
                }

                using var cmd = new MySqlCommand(sql, conn);
                if (catId > 0) cmd.Parameters.AddWithValue("@catId", catId);

                using var adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvDishes.DataSource = dt;

                if (dgvDishes.Columns["id"] != null)
                    dgvDishes.Columns["id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки блюд: " + ex.Message);
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedValue != null)
                LoadDishes();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvDishes.CurrentRow == null) return;

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }

            int dishId = Convert.ToInt32(dgvDishes.CurrentRow.Cells["id"].Value);
            string name = dgvDishes.CurrentRow.Cells["Блюдо"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvDishes.CurrentRow.Cells["Цена"].Value);

            foreach (DataRow row in cartTable.Rows)
            {
                if ((int)row["dish_id"] == dishId)
                {
                    row["Кол-во"] = (int)row["Кол-во"] + qty;
                    return;
                }
            }

            cartTable.Rows.Add(dishId, name, qty, price);
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                // 1. Адрес
                string sqlAddr = "SELECT id FROM addresses WHERE client_id = @cid AND is_default = 1 LIMIT 1";
                using var cmdAddr = new MySqlCommand(sqlAddr, conn);
                cmdAddr.Parameters.AddWithValue("@cid", CurrentUser.Id);
                object addrIdObj = cmdAddr.ExecuteScalar();

                if (addrIdObj == null)
                {
                    MessageBox.Show("У вас нет адреса доставки. Добавьте его в профиле.");
                    return;
                }
                int addressId = Convert.ToInt32(addrIdObj);

                // 2. Номер заказа
                string sqlCount = "SELECT COUNT(*) FROM orders";
                using var cmdCount = new MySqlCommand(sqlCount, conn);
                int count = Convert.ToInt32(cmdCount.ExecuteScalar()) + 1;
                string orderNumber = $"ORD-2025-{count:D4}";

                // 3. Заказ
                string sqlOrder = @"INSERT INTO orders (order_number, client_id, address_id, status) 
                                    VALUES (@num, @cid, @addr, 'new');
                                    SELECT LAST_INSERT_ID();";
                using var cmdOrder = new MySqlCommand(sqlOrder, conn);
                cmdOrder.Parameters.AddWithValue("@num", orderNumber);
                cmdOrder.Parameters.AddWithValue("@cid", CurrentUser.Id);
                cmdOrder.Parameters.AddWithValue("@addr", addressId);
                int orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());

                // 4. Состав
                string sqlItem = @"INSERT INTO order_items (order_id, dish_id, quantity, price) 
                                   VALUES (@oid, @did, @qty, @price)";
                foreach (DataRow row in cartTable.Rows)
                {
                    using var cmdItem = new MySqlCommand(sqlItem, conn);
                    cmdItem.Parameters.AddWithValue("@oid", orderId);
                    cmdItem.Parameters.AddWithValue("@did", row["dish_id"]);
                    cmdItem.Parameters.AddWithValue("@qty", row["Кол-во"]);
                    cmdItem.Parameters.AddWithValue("@price", row["Цена"]);
                    cmdItem.ExecuteNonQuery();
                }

                MessageBox.Show($"Заказ {orderNumber} успешно оформлен!", "Успех");
                cartTable.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormClientMain().Show();
            this.Hide();
        }
    }
}