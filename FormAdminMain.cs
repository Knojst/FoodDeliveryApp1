namespace FoodDeliveryApp
{
    public partial class FormAdminMain : Form
    {
        public FormAdminMain()
        {
            InitializeComponent();
        }

        private void FormAdminMain_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Администратор: {CurrentUser.FullName}";
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            new FormAdminOrders().Show();
            this.Hide();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            new FormAdminMenu().Show();
            this.Hide();
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            new FormAdminClients().Show();
            this.Hide();
        }

        private void btnCouriers_Click(object sender, EventArgs e)
        {
            new FormAdminCouriers().Show();
            this.Hide();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new FormAdminReports().Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new FormWelcome().Show();
            this.Hide();
        }
    }
}