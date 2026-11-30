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
    public partial class frmEx3FreteGratis : Form
    {
        public frmEx3FreteGratis()
        {
            InitializeComponent();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if(txtValor.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Valor da compra");
                txtValor.Focus();
                txtValor.Clear();
            }
            else if(txtQuantidade.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher a Quantidade de itens");
                txtQuantidade.Focus();
                txtQuantidade.Clear();
            }
            else
            {
               try
               {
                    decimal valorcompra, qtdItens;

                    valorcompra = Convert.ToDecimal(txtValor.Text);
                    qtdItens = Convert.ToDecimal(txtQuantidade.Text);


                 
                    if (valorcompra >= 200 || qtdItens >= 10)
                    {
                        lblResultado.Text = "Frete GRATIS";
                        lblResultado.ForeColor = Color.Green;
                    }

                    else
                    {
                        lblResultado.Text = "Frete não incluso";
                        lblResultado.ForeColor = Color.Red;
                    }
               }

                
                catch
                {
                    MessageBox.Show("Preencher as Campos corretamente");
                }
            }
            
        }
    }
}
