using LoginBiblioteca.BD;
using Sunny.UI;
using System.Data.SqlClient;

namespace LoginBiblioteca
{
    public partial class FormLogin : UIForm
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "" || txtSenha.Text == "")
            {
                MessageBox.Show("Preencha usuário e senha!");
                return;
            }

            Conexao.Conectar();

            string sql = "SELECT idusuario, Nome FROM Usuario WHERE Nome = @usuario AND Senha = @senha";
            Conexao.cmd = new SqlCommand(sql, Conexao.Conn);
            Conexao.cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);
            Conexao.cmd.Parameters.AddWithValue("@senha", txtSenha.Text);

            SqlDataReader leitor = Conexao.cmd.ExecuteReader();

            if (leitor.Read())
            {
                string nomeUsuario = leitor["Nome"].ToString();
                string idusuario= leitor["idusuario"].ToString();
                Conexao.Desconectar();

                this.Hide(); 

                Form2 principal = new Form2(idusuario);
                principal.ShowDialog(); 

                this.Close(); 
            }
            else
            {
                Conexao.Desconectar();
                MessageBox.Show("Usuário ou senha incorretos!");
            }
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            FormCadastro cadastro = new FormCadastro();
            cadastro.ShowDialog();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
