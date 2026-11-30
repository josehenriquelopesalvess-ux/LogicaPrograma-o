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
    public partial class frmEX2cliente : Form
    {
        private object cbTipoCliente;

        public frmEX2cliente()
        {
            InitializeComponent();
        }

        private enum TipoCliente
        {
            Comum,
            VIP
        }

        private double CalcularDesconto(double valor, TipoCliente tipoCliente)
        {
            double resultado = 0;

            if (tipoCliente == TipoCliente.Comum)
            {
                resultado = valor - (valor * 5) / 100;
            }
            else if (tipoCliente == TipoCliente.VIP)
            {
                resultado = valor - (valor * 15) / 100;
            }
            return resultado;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double valor, resultado;

            TipoCliente tipoSelecionado;

            valor = Convert.ToDouble(txtValor.Text);
            tipoSelecionado = (TipoCliente) cbCliente.SelectedIndex;

            resultado = CalcularDesconto(valor, tipoSelecionado);

            lblResultado.Text = resultado.ToString("C2");
        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }
    }
}