namespace Gerenciador_de_usuário
{
    partial class frmSplash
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
            components = new System.ComponentModel.Container();
            lblSplash = new Label();
            lblUsuario = new Label();
            label1 = new Label();
            tmrSplash = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblSplash
            // 
            lblSplash.AutoSize = true;
            lblSplash.Font = new Font("Calibri", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSplash.ForeColor = SystemColors.Control;
            lblSplash.Location = new Point(42, 202);
            lblSplash.Name = "lblSplash";
            lblSplash.Size = new Size(210, 45);
            lblSplash.TabIndex = 0;
            lblSplash.Text = "Gerenciador";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Calibri", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = SystemColors.Control;
            lblUsuario.Location = new Point(98, 247);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(154, 45);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuários";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(57, 409);
            label1.Name = "label1";
            label1.Size = new Size(131, 14);
            label1.TabIndex = 2;
            label1.Text = "Desenvolvedora Gabsy";
            // 
            // tmrSplash
            // 
            tmrSplash.Enabled = true;
            tmrSplash.Interval = 2000;
            tmrSplash.Tick += tmrSplash_Tick;
            // 
            // frmSplash
            // 
            AutoScaleDimensions = new SizeF(6F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(255, 432);
            Controls.Add(label1);
            Controls.Add(lblUsuario);
            Controls.Add(lblSplash);
            Font = new Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmSplash";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSplash";
            Load += frmSplash_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSplash;
        private Label lblUsuario;
        private Label label1;
        private System.Windows.Forms.Timer tmrSplash;
    }
}