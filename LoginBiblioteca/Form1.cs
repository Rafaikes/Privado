using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.BD;

namespace LoginBiblioteca
{
    public partial class Form1 : UIForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            LivroCRUD.Cadastrar(uiTextBox1.Text, int.Parse(uiTextBox2.Text), uiTextBox3.Text, uiTextBox4.Text);
            MessageBox.Show("Livro cadastrado com sucesso!");

            this.Hide();


            Form2 telaLivros = new Form2("");
            telaLivros.ShowDialog();

            this.Close();
        }
    }
}
