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
    public partial class frmEx1Contagem : Form
    {
        private double limite;

        public frmEx1Contagem()
        {
            InitializeComponent();
        }

        private void Contagem(double recebido, double limite)
        {
            for (double I = 0; I < limite; I++)
            {
                double resultado;

                resultado = recebido++ + limite;

                lbxResultado.Items.Add(resultado);
            }
        }


        private void btnVerificar_Click(object sender, EventArgs e)
        {

            double recebido;

            recebido = Convert.ToDouble(txtEntrada.Text);

            Contagem(recebido, limite);

        }
    }
}
