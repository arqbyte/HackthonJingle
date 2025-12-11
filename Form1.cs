namespace test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            server serverForm = new server();
            serverForm.Owner = this;        // Important: makes Form1 the owner
            serverForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            client clientForm = new client();
            clientForm.Owner = this;
            clientForm.Show();
            this.Hide();
        }
    }
}
