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
    public partial class frmExemploOperador : Form
    {
        public frmExemploOperador()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if(txtNumero.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o número querido usuário");
                txtNumero.Focus();
                txtNumero.Show();
            }
            else
            {
                decimal meio = 100;
                decimal numero;

                try
                {
                    numero = Convert.ToDecimal(txtNumero.Text);

                    //Verifica se o número e MAIOR, MENOR ou IGUAL que MEIO

                    if (numero > meio)
                    {
                        MessageBox.Show("O Número " + numero + " é MAIOR que " + meio);
                    }
                    else if (numero < meio)
                    {
                        MessageBox.Show("O Número " + numero + " é MENOR que " + meio);
                    }
                    else if (numero == meio)
                    {
                        MessageBox.Show("O Número " + numero + " é IGUAL a " + meio);
                    }

                }
                catch
                {
                    MessageBox.Show("Digitar somente números");
                }
            }

        }
    }
}
