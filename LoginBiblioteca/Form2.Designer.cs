namespace LoginBiblioteca
{
    partial class Form2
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            dgvLivros = new Sunny.UI.UIDataGridView();
            uiButton2 = new Sunny.UI.UIButton();
            uiButton3 = new Sunny.UI.UIButton();
            uiTextBox1 = new Sunny.UI.UITextBox();
            uiLabel1 = new Sunny.UI.UILabel();
            uiButton4 = new Sunny.UI.UIButton();
            uiButton1 = new Sunny.UI.UIButton();
            ((System.ComponentModel.ISupportInitialize)dgvLivros).BeginInit();
            SuspendLayout();
            // 
            // dgvLivros
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvLivros.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLivros.BackgroundColor = Color.Bisque;
            dgvLivros.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLivros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLivros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLivros.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLivros.EnableHeadersVisualStyles = false;
            dgvLivros.Font = new Font("Microsoft Sans Serif", 12F);
            dgvLivros.GridColor = Color.SaddleBrown;
            dgvLivros.Location = new Point(86, 116);
            dgvLivros.Name = "dgvLivros";
            dgvLivros.RectColor = Color.Black;
            dgvLivros.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvLivros.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvLivros.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F);
            dgvLivros.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvLivros.SelectedIndex = -1;
            dgvLivros.Size = new Size(613, 243);
            dgvLivros.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvLivros.TabIndex = 1;
            dgvLivros.CellContentClick += uiDataGridView1_CellContentClick;
            // 
            // uiButton2
            // 
            uiButton2.FillColor = Color.SaddleBrown;
            uiButton2.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton2.Location = new Point(127, 383);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.RectColor = Color.SaddleBrown;
            uiButton2.Size = new Size(125, 44);
            uiButton2.TabIndex = 2;
            uiButton2.Text = "emprestar";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton2.Click += uiButton2_Click;
            // 
            // uiButton3
            // 
            uiButton3.FillColor = Color.SaddleBrown;
            uiButton3.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton3.Location = new Point(342, 383);
            uiButton3.MinimumSize = new Size(1, 1);
            uiButton3.Name = "uiButton3";
            uiButton3.RectColor = Color.SaddleBrown;
            uiButton3.Size = new Size(125, 44);
            uiButton3.TabIndex = 3;
            uiButton3.Text = "devolver";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton3.Click += uiButton3_Click;
            // 
            // uiTextBox1
            // 
            uiTextBox1.FillColor = Color.Bisque;
            uiTextBox1.Font = new Font("Microsoft Sans Serif", 12F);
            uiTextBox1.Location = new Point(198, 66);
            uiTextBox1.Margin = new Padding(4, 5, 4, 5);
            uiTextBox1.MinimumSize = new Size(1, 16);
            uiTextBox1.Name = "uiTextBox1";
            uiTextBox1.Padding = new Padding(5);
            uiTextBox1.RectColor = Color.Black;
            uiTextBox1.ShowText = false;
            uiTextBox1.Size = new Size(351, 36);
            uiTextBox1.TabIndex = 4;
            uiTextBox1.TextAlignment = ContentAlignment.MiddleLeft;
            uiTextBox1.Watermark = "nome do livro";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(57, 66);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(134, 36);
            uiLabel1.TabIndex = 5;
            uiLabel1.Text = "buscar por";
            // 
            // uiButton4
            // 
            uiButton4.FillColor = Color.SaddleBrown;
            uiButton4.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton4.Location = new Point(553, 383);
            uiButton4.MinimumSize = new Size(1, 1);
            uiButton4.Name = "uiButton4";
            uiButton4.RectColor = Color.SaddleBrown;
            uiButton4.Size = new Size(125, 44);
            uiButton4.TabIndex = 6;
            uiButton4.Text = "cadastrar";
            uiButton4.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton4.Click += uiButton4_Click;
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.SaddleBrown;
            uiButton1.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton1.Location = new Point(574, 66);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.RectColor = Color.SaddleBrown;
            uiButton1.Size = new Size(125, 44);
            uiButton1.TabIndex = 0;
            uiButton1.Text = "Buscar";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            uiButton1.Click += uiButton1_Click;
            // 
            // Form2
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Tan;
            ClientSize = new Size(800, 450);
            Controls.Add(uiButton4);
            Controls.Add(uiLabel1);
            Controls.Add(uiTextBox1);
            Controls.Add(uiButton3);
            Controls.Add(uiButton2);
            Controls.Add(dgvLivros);
            Controls.Add(uiButton1);
            IconImage = Properties.Resources.transferir_removebg_preview;
            Name = "Form2";
            RectColor = Color.Tan;
            Text = "busca";
            TitleColor = Color.SaddleBrown;
            TitleForeColor = Color.Tan;
            ZoomScaleRect = new Rectangle(19, 19, 800, 450);
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLivros).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Sunny.UI.UIDataGridView dgvLivros;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UIButton uiButton3;
        private Sunny.UI.UITextBox uiTextBox1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton uiButton4;
        private Sunny.UI.UIButton uiButton1;
    }
}