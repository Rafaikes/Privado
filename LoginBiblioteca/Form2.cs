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
    public partial class Form2 : UIForm
    {
        int Id = 0;
        public Form2(string idUsuario)
        {
            InitializeComponent();
            Id= int.Parse(idUsuario);
            dgvLivros.DataSource = LivroCRUD.CarregarLivros("");
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void uiButton1_Click(object sender, EventArgs e) { string filtro = uiTextBox1.Text; dgvLivros.DataSource = LivroCRUD.CarregarLivros(filtro); }

        private void uiDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void uiButton2_Click(object sender, EventArgs e)
        {

            var idLivro = (int)dgvLivros.CurrentRow.Cells["idLivro"].Value;
            if(EmprestimoCRUD.CadastrarEmprestimo(Id, idLivro, null, "EMPRESTADO"))
            {
                MessageBox.Show("Emprestimo Realizado");
                dgvLivros.DataSource = LivroCRUD.CarregarLivros("");
            }
            else
            {
                MessageBox.Show("Livro já emprestado");
            }
            
           
        }


        private void uiButton3_Click(object sender, EventArgs e)

        {


            var IdLivro = (int)dgvLivros.CurrentRow.Cells["IdLivro"].Value;

            EmprestimoCRUD.DevolverLivro(Id, IdLivro, null, "DEVOLVIDO");

            MessageBox.Show("Livro Devolvido");

            dgvLivros.DataSource = LivroCRUD.CarregarLivros("");

        }



        private void uiButton4_Click(object sender, EventArgs e)
        {
            this.Hide();

        
            Form1 principal = new Form1();
            principal.ShowDialog();

            this.Close();
        }
    }
}
