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
    public partial class frmDadosUsuario : Form
    {
        public frmDadosUsuario()
        {
            InitializeComponent();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if(txtNome.Text.Trim() == "")
            {
                MessageBox.Show("Preencher o campo NOME");
                txtNome.Focus();
                txtNome.Clear();
            }
            else if (txtRua.Text.Trim() == string.Empty)
            {
                MessageBox.Show("preencher o campo RUA");
                txtRua.Focus();
                txtRua.Clear();
            }

            else if(txtBairro.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo BAIRRO");
                txtBairro.Focus();
                txtBairro.Clear();
            }
            else
            {
                String nome;
                string rua;
                string bairro;

                nome = txtNome.Text;
                bairro = txtBairro.Text;
                rua = txtRua.Text;

                MessageBox.Show("\nNome digitado: " + nome + "\nSeu bairro: " + bairro + "\nSua rua: " + rua);
            }
        }
    }
}
