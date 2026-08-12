namespace LoginBiblioteca
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnEntrar = new Sunny.UI.UIButton();
            timer1 = new System.Windows.Forms.Timer(components);
            btnCadastrar = new Sunny.UI.UIButton();
            txtSenha = new Sunny.UI.UITextBox();
            txtUsuario = new Sunny.UI.UITextBox();
            SuspendLayout();
            // 
            // btnEntrar
            // 
            btnEntrar.FillColor = Color.SaddleBrown;
            btnEntrar.Font = new Font("Microsoft Sans Serif", 12F);
            btnEntrar.Location = new Point(325, 255);
            btnEntrar.MinimumSize = new Size(1, 1);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.RectColor = Color.SaddleBrown;
            btnEntrar.Size = new Size(148, 38);
            btnEntrar.TabIndex = 2;
            btnEntrar.Text = "Logar";
            btnEntrar.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnEntrar.Click += uiButton1_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.FillColor = Color.SaddleBrown;
            btnCadastrar.Font = new Font("Microsoft Sans Serif", 12F);
            btnCadastrar.Location = new Point(342, 319);
            btnCadastrar.MinimumSize = new Size(1, 1);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.RectColor = Color.SaddleBrown;
            btnCadastrar.Size = new Size(90, 40);
            btnCadastrar.TabIndex = 3;
            btnCadastrar.Text = "cadastrar";
            btnCadastrar.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnCadastrar.Click += uiButton2_Click;
            // 
            // txtSenha
            // 
            txtSenha.FillColor = Color.Bisque;
            txtSenha.Font = new Font("Microsoft Sans Serif", 12F);
            txtSenha.Location = new Point(305, 204);
            txtSenha.Margin = new Padding(4, 5, 4, 5);
            txtSenha.MinimumSize = new Size(1, 16);
            txtSenha.Name = "txtSenha";
            txtSenha.Padding = new Padding(5);
            txtSenha.PasswordChar = '*';
            txtSenha.RectColor = Color.Black;
            txtSenha.ShowText = false;
            txtSenha.Size = new Size(168, 32);
            txtSenha.TabIndex = 1;
            txtSenha.TextAlignment = ContentAlignment.MiddleLeft;
            txtSenha.Watermark = "senha";
            // 
            // txtUsuario
            // 
            txtUsuario.FillColor = Color.Bisque;
            txtUsuario.Font = new Font("Microsoft Sans Serif", 12F);
            txtUsuario.Location = new Point(305, 140);
            txtUsuario.Margin = new Padding(4, 5, 4, 5);
            txtUsuario.MinimumSize = new Size(1, 16);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Padding = new Padding(5);
            txtUsuario.RectColor = Color.Black;
            txtUsuario.RectDisableColor = Color.SaddleBrown;
            txtUsuario.ScrollBarBackColor = Color.Chocolate;
            txtUsuario.ScrollBarColor = Color.Chocolate;
            txtUsuario.ScrollBarStyleInherited = false;
            txtUsuario.ShowText = false;
            txtUsuario.Size = new Size(168, 31);
            txtUsuario.TabIndex = 0;
            txtUsuario.TextAlignment = ContentAlignment.MiddleLeft;
            txtUsuario.Watermark = "nome";
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // FormLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Tan;
            ClientSize = new Size(800, 450);
            ControlBoxCloseFillHoverColor = Color.Tan;
            Controls.Add(txtUsuario);
            Controls.Add(txtSenha);
            Controls.Add(btnCadastrar);
            Controls.Add(btnEntrar);
            IconImage = Properties.Resources.transferir_removebg_preview;
            Name = "FormLogin";
            RectColor = Color.SaddleBrown;
            Text = "login biblioteca";
            TitleColor = Color.SaddleBrown;
            TitleForeColor = Color.Wheat;
            ZoomScaleRect = new Rectangle(15, 15, 800, 450);
            Load += FormLogin_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIButton btnEntrar;
        private System.Windows.Forms.Timer timer1;
        private Sunny.UI.UIButton btnCadastrar;
        private Sunny.UI.UITextBox txtSenha;
        private Sunny.UI.UITextBox txtUsuario;
    }
}
