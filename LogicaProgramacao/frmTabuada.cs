using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogicaProgramacao
{
    public partial class frmTabuada : Form
    {
        public frmTabuada()
        {
            InitializeComponent();
        }

        private void LimparCampos()
        {
            txtAte.Focus();
            txtAte.Clear();
            txtTabuada.Focus();
            txtTabuada.Clear();
        }

        private void CalcularTabuada(int tabuada, int limite )
        {
            for (int I = 1; I <= limite; I++)
            {
                int resultado;

                resultado = tabuada * I;

                string final = $"{tabuada} x {I} = {resultado}";

                lstResultado.Items.Add(final);

            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int tabuada;
            int limite;

           
            tabuada = Convert.ToInt32(txtTabuada.Text);
            limite = Convert.ToInt32(txtAte.Text);


            CalcularTabuada(tabuada, limite);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

    }
}
