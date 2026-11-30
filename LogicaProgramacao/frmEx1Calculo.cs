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
    public partial class frmEx1Calculo : Form
    {
        public frmEx1Calculo()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtN1.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencha corretamente o campo N1!");
                txtN1.Focus();
                txtN1.Clear();
            }
            else if (txtN2.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencha o campo N2 Corretamente");
                txtN2.Focus();
                txtN2.Clear();
            }
            else if (txtN3.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencha o campo N3 Corretamente");
                txtN3.Focus();
                txtN3.Clear();
            }
            else if (txtN4.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencha o campo N4 Corretamente");
                txtN4.Focus();
                txtN4.Clear();
            }
            else if (txtN5.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencha o campo N5 Corretamente");
                txtN5.Focus();
                txtN5.Clear();
            }
            else
            {
                double N1, N2, N3, N4, N5, resultado;
                try
                {
                    N1 = Convert.ToDouble(txtN1.Text);
                    N2 = Convert.ToDouble(txtN2.Text);
                    N3 = Convert.ToDouble(txtN3.Text);
                    N4 = Convert.ToDouble(txtN4.Text);
                    N5 = Convert.ToDouble(txtN5.Text);

                    
                    resultado = (N1 + N2 + N3) / (N4 - N5);

                    lblResultadoCalculo.Text = Convert.ToString(resultado);
                }
                catch
                {
                    MessageBox.Show("Digite os numeros corretamente");
                }


                



            }
        }
    }
}


