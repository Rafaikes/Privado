namespace LoginBiblioteca
{
    partial class Form1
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
            uiTextBox1 = new Sunny.UI.UITextBox();
            uiTextBox2 = new Sunny.UI.UITextBox();
            uiTextBox3 = new Sunny.UI.UITextBox();
            uiTextBox4 = new Sunny.UI.UITextBox();
            uiButton1 = new Sunny.UI.UIButton();
            SuspendLayout();
            // 
            // uiTextBox1
            // 
            uiTextBox1.FillColor = Color.Bisque;
            uiTextBox1.Font = new Font("Microsoft Sans Serif", 12F);
            uiTextBox1.Location = new Point(29, 70);
            uiTextBox1.Margin = new Padding(4, 5, 4, 5);
            uiTextBox1.MinimumSize = new Size(1, 16);
            uiTextBox1.Name = "uiTextBox1";
            uiTextBox1.Padding = new Padding(5);
            uiTextBox1.RectColor = Color.Black;
            uiTextBox1.ShowText = false;
            uiTextBox1.Size = new Size(571, 36);
            uiTextBox1.TabIndex = 0;
            uiTextBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox1.Watermark = "Titulo";
            // 
            // uiTextBox2
            // 
            uiTextBox2.FillColor = Color.Bisque;
            uiTextBox2.Font = new Font("Microsoft Sans Serif", 12F);
            uiTextBox2.Location = new Point(29, 116);
            uiTextBox2.Margin = new Padding(4, 5, 4, 5);
            uiTextBox2.MinimumSize = new Size(1, 16);
            uiTextBox2.Name = "uiTextBox2";
            uiTextBox2.Padding = new Padding(5);
            uiTextBox2.RectColor = Color.Black;
            uiTextBox2.ShowText = false;
            uiTextBox2.Size = new Size(571, 36);
            uiTextBox2.TabIndex = 1;
            uiTextBox2.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox2.Watermark = "Ano de publicação";
            // 
            // uiTextBox3
            // 
            uiTextBox3.FillColor = Color.Bisque;
            uiTextBox3.Font = new Font("Microsoft Sans Serif", 12F);
            uiTextBox3.Location = new Point(29, 162);
            uiTextBox3.Margin = new Padding(4, 5, 4, 5);
            uiTextBox3.MinimumSize = new Size(1, 16);
            uiTextBox3.Name = "uiTextBox3";
            uiTextBox3.Padding = new Padding(5);
            uiTextBox3.RectColor = Color.Black;
            uiTextBox3.ShowText = false;
            uiTextBox3.Size = new Size(571, 36);
            uiTextBox3.TabIndex = 2;
            uiTextBox3.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox3.Watermark = "Categoria";
            // 
            // uiTextBox4
            // 
            uiTextBox4.FillColor = Color.Bisque;
            uiTextBox4.Font = new Font("Microsoft Sans Serif", 12F);
            uiTextBox4.Location = new Point(29, 208);
            uiTextBox4.Margin = new Padding(4, 5, 4, 5);
            uiTextBox4.MinimumSize = new Size(1, 16);
            uiTextBox4.Name = "uiTextBox4";
            uiTextBox4.Padding = new Padding(5);
            uiTextBox4.RectColor = Color.Black;
            uiTextBox4.ShowText = false;
            uiTextBox4.Size = new Size(571, 36);
            uiTextBox4.TabIndex = 3;
            uiTextBox4.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox4.Watermark = "Autor";
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.SaddleBrown;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(29, 332);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.SaddleBrown;
            uiButton1.Size = new Size(125, 44);
            uiButton1.TabIndex = 4;
            uiButton1.Text = "cadastrar";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Tan;
            ClientSize = new Size(800, 450);
            ControlBoxFillHoverColor = Color.Tan;
            Controls.Add(uiButton1);
            Controls.Add(uiTextBox4);
            Controls.Add(uiTextBox3);
            Controls.Add(uiTextBox2);
            Controls.Add(uiTextBox1);
            ForeColor = Color.Bisque;
            IconImage = Properties.Resources.transferir_removebg_preview;
            Name = "Form1";
            RectColor = Color.Tan;
            Text = "Cadastrar novo livro";
            TitleColor = Color.SaddleBrown;
            ZoomScaleRect = new Rectangle(19, 19, 800, 450);
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UITextBox uiTextBox1;
        private Sunny.UI.UITextBox uiTextBox2;
        private Sunny.UI.UITextBox uiTextBox3;
        private Sunny.UI.UITextBox uiTextBox4;
        private Sunny.UI.UIButton uiButton1;
    }
}