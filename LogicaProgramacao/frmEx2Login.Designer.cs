
namespace LogicaProgramacao
{
    partial class frmEx2Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnLogar = new System.Windows.Forms.Button();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // FORMULÁRIO
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 38);
            this.ClientSize = new System.Drawing.Size(550, 520);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "frmEx2Login";
            this.Text = "Sistema de Login";

            // TÍTULO
            this.label1.AutoSize = false;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 22F,
                System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(75, 55);
            this.label1.Size = new System.Drawing.Size(400, 55);
            this.label1.Text = "Bem-vindo!";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // LABEL LOGIN
            this.label3.AutoSize = false;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Regular);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(190, 200, 215);
            this.label3.Location = new System.Drawing.Point(100, 145);
            this.label3.Size = new System.Drawing.Size(350, 25);
            this.label3.Text = "Digite sua senha";

            // CAMPO LOGIN
            this.txtNome.BackColor = System.Drawing.Color.FromArgb(35, 44, 62);
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtNome.ForeColor = System.Drawing.Color.White;
            this.txtNome.Location = new System.Drawing.Point(100, 115);
            this.txtNome.Size = new System.Drawing.Size(350, 31);
            this.txtNome.TabIndex = 1;

            // CAMPO SENHA
            this.txtSenha.BackColor = System.Drawing.Color.FromArgb(35, 44, 62);
            this.txtSenha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSenha.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtSenha.ForeColor = System.Drawing.Color.White;
            this.txtSenha.Location = new System.Drawing.Point(100, 175);
            this.txtSenha.Size = new System.Drawing.Size(350, 31);
            this.txtSenha.PasswordChar = '*';
            this.txtSenha.TabIndex = 2;

            // BOTÃO ENTRAR
            this.btnLogar.BackColor = System.Drawing.Color.FromArgb(55, 110, 230);
            this.btnLogar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogar.FlatAppearance.BorderSize = 0;
            this.btnLogar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogar.Font = new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.btnLogar.ForeColor = System.Drawing.Color.White;
            this.btnLogar.Location = new System.Drawing.Point(100, 240);
            this.btnLogar.Size = new System.Drawing.Size(350, 48);
            this.btnLogar.Text = "ENTRAR";
            this.btnLogar.UseVisualStyleBackColor = false;
            this.btnLogar.TabIndex = 3;
            this.btnLogar.Click += new System.EventHandler(this.btnLogar_Click);

            // RESULTADO
            this.lblResultado.AutoSize = false;
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold);
            this.lblResultado.ForeColor = System.Drawing.Color.White;
            this.lblResultado.Location = new System.Drawing.Point(75, 320);
            this.lblResultado.Size = new System.Drawing.Size(400, 40);
            this.lblResultado.Text = "";
            this.lblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ADICIONAR CONTROLES
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(this.btnLogar);
            this.Controls.Add(this.lblResultado);

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogar;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label label3;
    }
}
