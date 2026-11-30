using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogicaProgramacao
{
    public partial class frmEx2Login : Form
    {
        public frmEx2Login()
        {
            InitializeComponent();
        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Login Corretamente");
                txtNome.Focus();
                txtNome.Clear();
            }
            else if(txtSenha.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Senha corretamente");
                txtSenha.Focus();
                txtSenha.Clear();
            }
            else
            {
                try
                {
                    string loginCorreto = "admin";
                    string senhaCorreta = "1234";

                    string loginDigitado = txtNome.Text.Trim();
                    string senhaDigitado = txtSenha.Text.Trim();
                    

                    if(loginDigitado == loginCorreto && senhaDigitado == senhaCorreta)
                    {
                        lblResultado.Text = "Acesso LIBERADO ✅";
                        lblResultado.ForeColor = Color.Green;
                    }
                    
                    else
                    {
                        lblResultado.Text = "Acesso NEGADO ❌";
                        lblResultado.ForeColor = Color.Red;
                    }
                }
                catch
                {
                    MessageBox.Show("Digitar seu Login CORRETAMENTE");
                }
            }


        
                

        }
    }
}
