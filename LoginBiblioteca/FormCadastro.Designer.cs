namespace LoginBiblioteca
{
    partial class FormCadastro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNome = new Sunny.UI.UITextBox();
            txtEmail = new Sunny.UI.UITextBox();
            txtTelefone = new Sunny.UI.UITextBox();
            txtSenha = new Sunny.UI.UITextBox();
            txtCPF = new Sunny.UI.UITextBox();
            btnSalvar = new Sunny.UI.UIButton();
            btnVoltar = new Sunny.UI.UIButton();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.FillColor = Color.Bisque;
            txtNome.Font = new Font("Microsoft Sans Serif", 12F);
            txtNome.Location = new Point(53, 93);
            txtNome.Margin = new Padding(4, 5, 4, 5);
            txtNome.MinimumSize = new Size(1, 16);
            txtNome.Name = "txtNome";
            txtNome.Padding = new Padding(5);
            txtNome.RectColor = Color.Black;
            txtNome.ShowText = false;
            txtNome.Size = new Size(150, 35);
            txtNome.TabIndex = 0;
            txtNome.TextAlignment = ContentAlignment.MiddleLeft;
            txtNome.Watermark = "nome";
            // 
            // txtEmail
            // 
            txtEmail.FillColor = Color.Bisque;
            txtEmail.Font = new Font("Microsoft Sans Serif", 12F);
            txtEmail.Location = new Point(53, 171);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.MinimumSize = new Size(1, 16);
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(5);
            txtEmail.RectColor = Color.Black;
            txtEmail.ShowText = false;
            txtEmail.Size = new Size(150, 36);
            txtEmail.TabIndex = 3;
            txtEmail.TextAlignment = ContentAlignment.MiddleLeft;
            txtEmail.Watermark = "email";
            // 
            // txtTelefone
            // 
            txtTelefone.FillColor = Color.Bisque;
            txtTelefone.Font = new Font("Microsoft Sans Serif", 12F);
            txtTelefone.Location = new Point(53, 211);
            txtTelefone.Margin = new Padding(4, 5, 4, 5);
            txtTelefone.MaxLength = 20;
            txtTelefone.MinimumSize = new Size(1, 16);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Padding = new Padding(5);
            txtTelefone.RectColor = Color.Black;
            txtTelefone.ShowText = false;
            txtTelefone.Size = new Size(150, 34);
            txtTelefone.TabIndex = 3;
            txtTelefone.TextAlignment = ContentAlignment.MiddleLeft;
            txtTelefone.Watermark = "telefone";
            // 
            // txtSenha
            // 
            txtSenha.FillColor = Color.Bisque;
            txtSenha.Font = new Font("Microsoft Sans Serif", 12F);
            txtSenha.Location = new Point(53, 250);
            txtSenha.Margin = new Padding(4, 5, 4, 5);
            txtSenha.MinimumSize = new Size(1, 16);
            txtSenha.Name = "txtSenha";
            txtSenha.Padding = new Padding(5);
            txtSenha.RectColor = Color.Black;
            txtSenha.ShowText = false;
            txtSenha.Size = new Size(150, 34);
            txtSenha.TabIndex = 3;
            txtSenha.TextAlignment = ContentAlignment.MiddleLeft;
            txtSenha.Watermark = "senha";
            // 
            // txtCPF
            // 
            txtCPF.FillColor = Color.Bisque;
            txtCPF.Font = new Font("Microsoft Sans Serif", 12F);
            txtCPF.Location = new Point(53, 132);
            txtCPF.Margin = new Padding(4, 5, 4, 5);
            txtCPF.MaxLength = 11;
            txtCPF.MinimumSize = new Size(1, 16);
            txtCPF.Name = "txtCPF";
            txtCPF.Padding = new Padding(5);
            txtCPF.RectColor = Color.Black;
            txtCPF.ShowText = false;
            txtCPF.Size = new Size(150, 36);
            txtCPF.TabIndex = 3;
            txtCPF.TextAlignment = ContentAlignment.MiddleLeft;
            txtCPF.Watermark = "CPF";
            // 
            // btnSalvar
            // 
            btnSalvar.FillColor = Color.SaddleBrown;
            btnSalvar.Font = new Font("Microsoft Sans Serif", 12F);
            btnSalvar.Location = new Point(65, 311);
            btnSalvar.MinimumSize = new Size(1, 1);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.RectColor = Color.Tan;
            btnSalvar.Size = new Size(100, 35);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "salvar";
            btnSalvar.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.FillColor = Color.SaddleBrown;
            btnVoltar.Font = new Font("Microsoft Sans Serif", 12F);
            btnVoltar.Location = new Point(65, 375);
            btnVoltar.MinimumSize = new Size(1, 1);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.RectColor = Color.Tan;
            btnVoltar.Size = new Size(100, 35);
            btnVoltar.TabIndex = 5;
            btnVoltar.Text = "voltar";
            btnVoltar.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnVoltar.Click += btnVoltar_Click;
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.DoWork += backgroundWorker1_DoWork;
            // 
            // FormCadastro
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Tan;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltar);
            Controls.Add(btnSalvar);
            Controls.Add(txtCPF);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefone);
            Controls.Add(txtSenha);
            Controls.Add(txtNome);
            IconImage = Properties.Resources.transferir_removebg_preview1;
            Name = "FormCadastro";
            RectColor = Color.SaddleBrown;
            Text = "cadastrar conta";
            TitleColor = Color.SaddleBrown;
            TitleForeColor = Color.Wheat;
            ZoomScaleRect = new Rectangle(15, 15, 800, 450);
    
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UITextBox txtNome;
        private Sunny.UI.UITextBox txtEmail;
        private Sunny.UI.UITextBox txtTelefone;
        private Sunny.UI.UITextBox txtSenha;
        private Sunny.UI.UITextBox txtCPF;
        private Sunny.UI.UIButton btnSalvar;
        private Sunny.UI.UIButton btnVoltar;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}