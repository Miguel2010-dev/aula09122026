namespace MecanicaSistema_MIG
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }



        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (txtNome.Text == "Jorje" && txtSenha.Text == "144")
            {
                TelaInicial inicial = new TelaInicial();
                this.Hide();

                inicial.ShowDialog();


            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}