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
    public partial class frmCalculadoraSalario : Form
    {
        public frmCalculadoraSalario()
        {
            InitializeComponent();
        }

        private void LimparCampoValorHora()
        {
            txtValorHora.Clear();
            txtValorHora.Focus();
        }
        private void LimparCampoQtdHoras()
        {
            txtQtdHoras.Clear();
            txtQtdHoras.Focus();
        }
        private void LimparCamposDesconto()
        {
            txtDesconto.Clear();
            txtDesconto.Focus();
        }

        private void Verificar()
        {
            if(txtValorHora.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Valor da Hora");
                LimparCampoValorHora();
            }
            else if(txtQtdHoras.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Horas Trabalhadas");
                LimparCampoQtdHoras();
            }
            else if(txtDesconto.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Valor do Desconto");
                LimparCamposDesconto();
            }
            else
            {
                double resultadoSalarioBruto, resultadoSalarioLiquido, valorHora, horasTrabalhadas, percentualDesconto;
        {

                try
                {
                        valorHora = Convert.ToDouble(txtValorHora.Text);
                        horasTrabalhadas = Convert.ToDouble(txtQtdHoras.Text);
                        percentualDesconto = Convert.ToDouble(txtDesconto.Text);

                        Calculo obj = new Calculo();

                        resultadoSalarioBruto = obj.CalcularSalarioBruto(valorHora, horasTrabalhadas);
                        resultadoSalarioLiquido = obj.CalcularSalarioLiquido(resultadoSalarioBruto, percentualDesconto);

                        lblSalarioBruto.Text = resultadoSalarioBruto.ToString("C2");
                        lblSalarioLiquido.Text = resultadoSalarioLiquido.ToString("C2");
                }
                catch
                {
                    MessageBox.Show("Preencher somente com numeros");
                }
            }
            }
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            Verificar();
        }
    }
}
