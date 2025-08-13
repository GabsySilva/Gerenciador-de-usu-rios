namespace Gerenciador_de_usuário
{
    partial class FrmPrincipal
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
            lblGerenciador = new Label();
            panel1 = new Panel();
            label1 = new Label();
            btnSair = new Button();
            btnPesquisar = new Button();
            txtPesquisa = new TextBox();
            btnRefresh = new Button();
            btnExcluir = new Button();
            btnAtualizar = new Button();
            btnCadastrar = new Button();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblGerenciador
            // 
            lblGerenciador.BackColor = SystemColors.Desktop;
            lblGerenciador.Dock = DockStyle.Top;
            lblGerenciador.Font = new Font("Calibri", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGerenciador.ForeColor = SystemColors.ControlLightLight;
            lblGerenciador.Location = new Point(0, 0);
            lblGerenciador.Name = "lblGerenciador";
            lblGerenciador.Size = new Size(871, 80);
            lblGerenciador.TabIndex = 0;
            lblGerenciador.Text = "Gerenciador de Usários";
            lblGerenciador.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Desktop;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnSair);
            panel1.Controls.Add(btnPesquisar);
            panel1.Controls.Add(txtPesquisa);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(btnExcluir);
            panel1.Controls.Add(btnAtualizar);
            panel1.Controls.Add(btnCadastrar);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(149, 395);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 349);
            label1.Name = "label1";
            label1.Size = new Size(126, 15);
            label1.TabIndex = 6;
            label1.Text = "Desenvolvedora Gabsy";
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.Transparent;
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSair.ForeColor = SystemColors.Control;
            btnSair.Location = new Point(3, 272);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(143, 31);
            btnSair.TabIndex = 5;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // btnPesquisar
            // 
            btnPesquisar.BackColor = Color.Transparent;
            btnPesquisar.FlatAppearance.BorderSize = 0;
            btnPesquisar.FlatStyle = FlatStyle.Flat;
            btnPesquisar.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPesquisar.ForeColor = SystemColors.Control;
            btnPesquisar.Location = new Point(3, 179);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(143, 31);
            btnPesquisar.TabIndex = 4;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = false;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // txtPesquisa
            // 
            txtPesquisa.BackColor = SystemColors.ControlLightLight;
            txtPesquisa.BorderStyle = BorderStyle.None;
            txtPesquisa.Location = new Point(11, 226);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.Size = new Size(125, 16);
            txtPesquisa.TabIndex = 3;
            txtPesquisa.Visible = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = SystemColors.Control;
            btnRefresh.Location = new Point(0, 123);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(143, 31);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Transparent;
            btnExcluir.FlatAppearance.BorderSize = 0;
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExcluir.ForeColor = SystemColors.Control;
            btnExcluir.Location = new Point(0, 86);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(143, 31);
            btnExcluir.TabIndex = 2;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.Transparent;
            btnAtualizar.FlatAppearance.BorderSize = 0;
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAtualizar.ForeColor = SystemColors.Control;
            btnAtualizar.Location = new Point(3, 49);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(143, 31);
            btnAtualizar.TabIndex = 2;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.Transparent;
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadastrar.ForeColor = SystemColors.Control;
            btnCadastrar.Location = new Point(3, 12);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(143, 31);
            btnCadastrar.TabIndex = 0;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(149, 80);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(722, 395);
            dataGridView1.TabIndex = 2;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(871, 475);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(lblGerenciador);
            ForeColor = SystemColors.Control;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerenciador de Usuários";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblGerenciador;
        private Panel panel1;
        private Button btnCadastrar;
        private Button btnSair;
        private Button btnPesquisar;
        private TextBox txtPesquisa;
        private Button btnRefresh;
        private Button btnExcluir;
        private Button btnAtualizar;
        private Label label1;
        private DataGridView dataGridView1;
    }
}
