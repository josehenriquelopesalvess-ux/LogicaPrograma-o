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
    public partial class frmEx2Calculo : Form
    {
        public frmEx2Calculo()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
      
        {
            if (txtPreco.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Preço");
                txtPreco.Clear();
                txtPreco.Focus();
            }
            else if (txtQtde.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Qtd");
                txtQtde.Clear();
                txtQtde.Focus();
            }
            else
            {
                decimal preco, qtd, resultado;

                try
                {
                    preco = Convert.ToDecimal(txtPreco.Text);
                    qtd = Convert.ToDecimal(txtQtde.Text);

                    resultado = preco * qtd;
                    lblResultado.Text = Convert.ToString(resultado);
                }
                catch
                {
                    MessageBox.Show("Digitar somente Numeros");
                }
            }
        }
    }
}
