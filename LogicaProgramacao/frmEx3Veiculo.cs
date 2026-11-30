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
    public partial class frmEx3Veiculo : Form
    {
        public frmEx3Veiculo()
        {
            InitializeComponent();
        }

        private enum TipoVeiculo
        {
            carro,
            moto
        }

        private void LimparCampos()
        {
            txtHoras.Clear();
            txtHoras.Focus();
        }

        private double CalcularHoras(double horas, TipoVeiculo tipoVeiculo)
        {
            int carro = 10;
            int moto = 5;

            if (tipoVeiculo == TipoVeiculo.carro)
            {
                return horas * carro;
            }
            else if (tipoVeiculo == TipoVeiculo.moto)
            {
                return horas * moto;
            }
            else
            {
                return 0;
            }
        }
           

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            try
            {
                double resultado, horas;

                TipoVeiculo tipoSelecionado;

                horas = Convert.ToDouble(txtHoras.Text);

                tipoSelecionado = (TipoVeiculo) cobVeiculos.SelectedIndex;

                resultado = CalcularHoras(horas, tipoSelecionado);

                lblResultado.Text = resultado.ToString("C2");

                LimparCampos();
            }
            catch
            {
                MessageBox.Show("Preencher corretamente o campo");
            }
           
        }
    }
}
