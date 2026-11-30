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
    public partial class frmEx3PainelSalarios : Form
    {
        public frmEx3PainelSalarios()
        {
            InitializeComponent();
        }


        private void LimparCampos()
        {
            txtVerificar.Focus();
            txtVerificar.Clear();
        }


        const int maior = 1500;
        const int igual = 1500;
        const int menor = 1500;

        int totalMenor = 0;
        int totalIgual = 0;
        int totalMaior = 0;

        private void verificarVoto(int voto)
        {
            if(voto > maior)
            {
                totalMaior = totalMaior + 1;
                lblMaior.Text = Convert.ToString(totalMaior);
            }
            else if(voto == igual)
            {
                totalIgual = totalIgual + 1;
                lblIgual.Text = Convert.ToString(totalIgual);
            }
            else if(voto < menor)
            {
                totalMenor = totalMenor +1;
                lblMenor.Text = Convert.ToString(totalMenor);
            }
            LimparCampos();
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if(txtVerificar.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Digitar CORRETAMENTE");
                txtVerificar.Focus();
                txtVerificar.Clear();
            }
            else
            {
                int voto;
                try
                {
                    voto = Convert.ToInt32(txtVerificar.Text);
                    verificarVoto(voto);

                }
                catch
                {
                    MessageBox.Show("Digitar Somente NUMEROS");
                }
            }
        }
    }
}
