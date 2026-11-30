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
    public partial class frmCalcularVenda : Form
    {
        public frmCalcularVenda()
        {
            InitializeComponent();
        }

        private double Multiplicar(double n1, double n2)
        {
            double resultado;

            resultado = n1 * n2;

            return resultado;

        }
        

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if(txtPrecoUnitario.Text.Trim() == string.Empty || txtQuantidade.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher os campos corretamente");
                
            }

            else
            {
                double valor, quantidade, resposta;
                try
                {


                    valor = Convert.ToDouble(txtPrecoUnitario.Text);
                    quantidade = Convert.ToDouble(txtQuantidade.Text);

                    resposta = Multiplicar(quantidade, valor);

                    lblResultado.Text = Convert.ToString(resposta);
                }
                catch
                {
                    MessageBox.Show("Preenchr os apenas com numero");
                }
            }
        }
    }
}
