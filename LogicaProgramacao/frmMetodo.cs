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
    public partial class frmMetodo : Form
    {
        public frmMetodo()
        {
            InitializeComponent();
        }

        private void btnSomar_Click(object sender, EventArgs e)
        {
            bool flagRetorno = ValidarCampos();

            if(!flagRetorno)
            {
                MessageBox.Show("Preencher TODOS OS CAMPOS");
            }

            else
            {
                double numero1, numero2, resultado;

                numero1 = Convert.ToDouble(txtN1Somar.Text);
                numero2 = Convert.ToDouble(txtN2Somar.Text);

                resultado = CalcularSoma(numero1, numero2);
                txtResultadoSomar.Text = Convert.ToString(resultado);
            }
        }

        private double CalcularSoma(double n1, double n2)
        {
            double resultado;

            resultado = n1 + n2;

            return resultado;
        }

        private bool ValidarCampos()
        {
            bool flag = true;
            if(txtN1Somar.Text.Trim() == string.Empty || txtN2Somar.Text.Trim() == string.Empty)
            {
                flag = false;
            }

            return flag;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            txtN1Somar.Clear();
            txtN2Somar.Clear();
            txtResultadoSomar.Clear();

        }



    }
}
