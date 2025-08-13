namespace Gerenciador_de_usuário
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {

            txtPesquisa.Visible = txtPesquisa.Visible ? false : true;
       
            /*if (txtPesquisa.Visible)
            {
                txtPesquisa.Visible = false;
            }
            else
            {
                txtPesquisa.Visible = true;
            }*/
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            //Fechar formulário
            this.Close();
        }
    }
}
