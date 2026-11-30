namespace LogicaProgramacao
{
    partial class frmLinqEX1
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
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.listNumeros = new System.Windows.Forms.ListBox();
            this.btnFiltrarPares = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRemoverFiltro = new System.Windows.Forms.Button();
            this.btnFiltrarImpares = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(300, 140);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(231, 35);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Adicionar";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtNumero
            // 
            this.txtNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumero.Location = new System.Drawing.Point(300, 88);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(231, 30);
            this.txtNumero.TabIndex = 1;
            // 
            // listNumeros
            // 
            this.listNumeros.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listNumeros.FormattingEnabled = true;
            this.listNumeros.ItemHeight = 25;
            this.listNumeros.Location = new System.Drawing.Point(208, 293);
            this.listNumeros.Name = "listNumeros";
            this.listNumeros.Size = new System.Drawing.Size(306, 129);
            this.listNumeros.TabIndex = 2;
            // 
            // btnFiltrarPares
            // 
            this.btnFiltrarPares.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltrarPares.Location = new System.Drawing.Point(187, 227);
            this.btnFiltrarPares.Name = "btnFiltrarPares";
            this.btnFiltrarPares.Size = new System.Drawing.Size(168, 42);
            this.btnFiltrarPares.TabIndex = 3;
            this.btnFiltrarPares.Text = "Filtrar Pares";
            this.btnFiltrarPares.UseVisualStyleBackColor = true;
            this.btnFiltrarPares.Click += new System.EventHandler(this.btnFiltrarPares_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(316, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Digite algums numeros";
            // 
            // btnRemoverFiltro
            // 
            this.btnRemoverFiltro.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoverFiltro.Location = new System.Drawing.Point(579, 184);
            this.btnRemoverFiltro.Name = "btnRemoverFiltro";
            this.btnRemoverFiltro.Size = new System.Drawing.Size(165, 58);
            this.btnRemoverFiltro.TabIndex = 5;
            this.btnRemoverFiltro.Text = "Remover Filtro";
            this.btnRemoverFiltro.UseVisualStyleBackColor = true;
            this.btnRemoverFiltro.Click += new System.EventHandler(this.btnRemoverFiltro_Click);
            // 
            // btnFiltrarImpares
            // 
            this.btnFiltrarImpares.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltrarImpares.Location = new System.Drawing.Point(383, 227);
            this.btnFiltrarImpares.Name = "btnFiltrarImpares";
            this.btnFiltrarImpares.Size = new System.Drawing.Size(167, 42);
            this.btnFiltrarImpares.TabIndex = 6;
            this.btnFiltrarImpares.Text = "Filtrar Impares";
            this.btnFiltrarImpares.UseVisualStyleBackColor = true;
            this.btnFiltrarImpares.Click += new System.EventHandler(this.btnFiltrarImpares_Click);
            // 
            // frmLinqEX1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnFiltrarImpares);
            this.Controls.Add(this.btnRemoverFiltro);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnFiltrarPares);
            this.Controls.Add(this.listNumeros);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmLinqEX1";
            this.Text = "frmLinqEX1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.ListBox listNumeros;
        private System.Windows.Forms.Button btnFiltrarPares;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRemoverFiltro;
        private System.Windows.Forms.Button btnFiltrarImpares;
    }
}