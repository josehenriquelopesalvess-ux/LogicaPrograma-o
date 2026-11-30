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
    public partial class frmEx3Combustivel : Form
    {
        public frmEx3Combustivel()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtConsumo.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Consumo");
                txtConsumo.Focus();
                txtConsumo.Clear();
            }
            else if (txtDistancia.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Distancia");
                txtDistancia.Focus();
                txtDistancia.Clear();
            }
            else
                try
                {
                    decimal consumo, distancia, resultado;

                    consumo = Convert.ToDecimal(txtConsumo.Text);
                    distancia = Convert.ToDecimal(txtDistancia.Text);

                    resultado = distancia / consumo;

                    lblResultado.Text = Convert.ToString(resultado);
                }
                catch
                {
                    MessageBox.Show("Digitar apenas números");
                }
        }

    }
}
