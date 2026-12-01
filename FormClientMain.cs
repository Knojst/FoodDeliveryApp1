namespace FoodDeliveryApp
{
    public partial class FormClientMain : Form
    {
        public FormClientMain()
        {
            InitializeComponent();
        }

        private void FormClientMain_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Добро пожаловать, {CurrentUser.FullName}!";
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            var form = new FormMenu();
            form.Show();
            this.Hide();
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            var form = new FormClientOrders();
            form.Show();
            this.Hide();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            var form = new FormClientProfile();
            form.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var form = new FormWelcome();
            form.Show();
            this.Hide();
        }
    }
}