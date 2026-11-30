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
    public partial class frmCalculo : Form
    {
        public frmCalculo()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSomar_Click(object sender, EventArgs e)
        {
            if(txtN1Somar.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Numero 1 da soma");
                txtN1Somar.Focus();
                txtN1Somar.Clear();
            }

            else if(txtN2Somar.Text.Trim() == string.Empty)

            {
                MessageBox.Show("preencher o campo Numero 2 da soma");
                txtN2Somar.Focus();
                txtN2Somar.Clear();

            }

            else 
            {
                double numero1, numero2, resultado;
                try
                {
                    numero1 = Convert.ToDouble(txtN1Somar.Text);
                    numero2 = Convert.ToDouble(txtN2Somar.Text);

                    resultado = numero1 + numero2;

                    txtResultadoSomar.Text = Convert.ToString(resultado);
                }
                catch
                {
                    MessageBox.Show("Digitar os Numeros corretamente");
                }
            }
        }

        private void btmSubtrair_Click(object sender, EventArgs e)
        {
            if (txtN1Subtracao.Text.Trim() == string.Empty) 
            {
                MessageBox.Show("Preencher o campo Numero 1 Corretamente");
                txtN1Subtracao.Focus();
                txtN1Subtracao.Clear();
            }

            else if (txtN2Subtracao.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Numero 2 Corretamente");
                txtN2Subtracao.Focus();
                txtN2Subtracao.Clear();
            }
            else
            {
                double numero1, numero2, resultado;
                try
                {
                    numero1 = Convert.ToDouble(txtN1Subtracao.Text);
                    numero2 = Convert.ToDouble(txtN2Subtracao.Text);

                    resultado = numero1 - numero2;

                    txtResultadoSubtrair.Text = Convert.ToString(resultado);
                }
                catch 
                {
                    MessageBox.Show("Digitar o Numero corretamente");
                }
            }
        }

        private void btm_Click(object sender, EventArgs e)
        {
            if (txtN1Dividir.Text.Trim() == string.Empty)
            {
                MessageBox.Show("preencher o campo Numero 1 Corretamente");
                txtN1Dividir.Focus();
                txtN1Dividir.Clear();
            }
            else if (txtN2Dividir.Text.Trim() == string.Empty)
            {
                MessageBox.Show("preencher o campo Numero 2 Corretamente");
                txtN2Dividir.Focus();
                txtN2Dividir.Clear();
            }
            else
            {
                double numero1, numero2, resultado;
                try
                {
                    numero1 = Convert.ToDouble(txtN1Dividir.Text);
                    numero2 = Convert.ToDouble(txtN2Dividir.Text);

                    resultado = numero1 / numero2;

                    txtResultadoDividir.Text = Convert.ToString(resultado);
                }
                catch
                {
                    MessageBox.Show("digitar o Numero corretamente");
                }
            }
        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (txtN1Multiplicar.Text.Trim() == string.Empty) 
            {
                MessageBox.Show("Preencher o Numero 1 Corretamente");
                txtN1Multiplicar.Focus();
                txtN1Multiplicar.Clear();
            }
            else if (txtN2Multiplicar.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o Numero 2 Corretamente");
                txtN2Multiplicar.Focus();
                txtN2Multiplicar.Clear();
            }
            else
            {
                double numero1, numero2, resultado;
                try
                {
                    numero1 = Convert.ToDouble(txtN1Multiplicar.Text);
                    numero2 = Convert.ToDouble(txtN2Multiplicar.Text);

                    resultado = numero1 * numero2;

                    txtResultadoMultiplicar.Text = Convert.ToString(resultado);
                }
                catch
                {
                    MessageBox.Show("Digitar o Numero Corretamente");
                }
            }
        }
    }
}
