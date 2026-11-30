using LogicaProgramacao.classe;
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
    public partial class frmCalculadoraDesconto : Form
    {
        public frmCalculadoraDesconto()
        {
            InitializeComponent();
        }
        private void LimparCampoDescomto()
        {
            txtDesconto.Clear();
            txtDesconto.Focus();
        }
        private void LimparCamposPreco()
        {
            txtPreco.Clear();
            txtPreco.Focus();
        }
        private void Verificar()
        {
            if(txtDesconto.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Desconto");
                LimparCampoDescomto();
            }
            else if(txtPreco.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Preço");
                LimparCamposPreco();
            }
            else
            {
                double resultadoPercentual, resultadoPreco ,preco, percentual;

                try
                {
                    preco = Convert.ToDouble(txtPreco.Text);
                    percentual = Convert.ToDouble(txtDesconto.Text);

                    Calculo obj = new Calculo();

                    resultadoPreco = obj.PrecoFinal(preco, percentual);
                    resultadoPercentual = obj.ValorDesconto(preco, percentual);


                    lblPrecoFinal.Text = resultadoPreco.ToString("C2");
                    lblValorDesconto.Text = resultadoPercentual.ToString("C2");
                }
                catch
                {
                    MessageBox.Show("Preencher somente com numeros");
                }
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            Verificar();
        }
    }
}
