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
    public partial class frmConversao : Form
    {
        public frmConversao()
        {
            InitializeComponent();
        }

        private double Conversao(double N1, double N2)
        {
            double resultado;

            resultado = N1 * N2;

            return resultado;
        }
        private void btnConverter_Click(object sender, EventArgs e)
        {
            if(txtCotacao.Text.Trim() == string.Empty || txtValordolar.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher os CAMPOS Corretamente");
            }
            else
            {
                double valor, Cotacao, conversao;
                try
                {
                    valor = Convert.ToDouble(txtValordolar.Text);
                    Cotacao = Convert.ToDouble(txtCotacao.Text);

                    conversao = Conversao(valor, Cotacao);

                    lblResultado.Text = Convert.ToString(conversao);
                }
                catch
                {
                    MessageBox.Show("Preencher os campos somente com NUMEROS");
                }
            }
        }
    }
}
