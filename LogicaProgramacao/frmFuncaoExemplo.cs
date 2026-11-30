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
    public partial class frmFuncaoExemplo : Form
    {
        public frmFuncaoExemplo()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private double Somar(double n1, double n2, double n3, double n4, double n5)
        {
            double resultado;
            resultado = n1 + n2 + n3 + n4 + n5;

            return resultado;
        }

            

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtN1.Text.Trim() == string.Empty ||
                txtN2.Text.Trim() == string.Empty ||
                txtN3.Text.Trim() == string.Empty ||
                txtN4.Text.Trim() == string.Empty ||
                txtN5.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher todos os campos");
                
            }
            else
            {
                double numero1, numero2, numero3, numero4, numero5, resposta;

                try
                {
                    numero1 = Convert.ToDouble(txtN1.Text);
                    numero2 = Convert.ToDouble(txtN2.Text);
                    numero3 = Convert.ToDouble(txtN3.Text);
                    numero4 = Convert.ToDouble(txtN4.Text);
                    numero5 = Convert.ToDouble(txtN5.Text);

                    resposta = Somar(numero1, numero2, numero3, numero4, numero5);

                    lblResultado.Text = Convert.ToString(resposta);
                }
                catch
                {
                    MessageBox.Show("Preencher o campo somente com NUMEROS");
                }
            }
        }

    }
}
