using LoginBiblioteca.BD;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LoginBiblioteca
{
    public partial class FormCadastro : UIForm2
    {
        public FormCadastro()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || txtCPF.Text == "" || txtSenha.Text == "")
            {
                MessageBox.Show("Nome, CPF e Senha são obrigatórios!");
                return;
            }

            Conexao.Conectar();

            string sql = "INSERT INTO Usuario (Nome, CPF, Email, Telefone, Senha) VALUES (@nome, @cpf, @email, @tel, @senha)";
            Conexao.cmd = new SqlCommand(sql, Conexao.Conn);
            Conexao.cmd.Parameters.AddWithValue("@nome", txtNome.Text);
            Conexao.cmd.Parameters.AddWithValue("@cpf", txtCPF.Text);
            Conexao.cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            Conexao.cmd.Parameters.AddWithValue("@tel", txtTelefone.Text);
            Conexao.cmd.Parameters.AddWithValue("@senha", txtSenha.Text);

            Conexao.cmd.ExecuteNonQuery();
            Conexao.Desconectar();

            MessageBox.Show("Conta criada com sucesso! Faça login.");
            this.Close();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }
    }
}
