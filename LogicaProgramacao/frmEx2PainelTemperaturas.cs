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
    public partial class frmEx2PainelTemperaturas : Form
    {
        public frmEx2PainelTemperaturas()
        {
            InitializeComponent();
        }

        private void LimparCampos()
        {
            txtVerificar.Focus();
            txtVerificar.Clear();
        }

        int totalFrio = 0;
        int totalAgradavel = 0;
        int totalQuente = 0;

        private void verificarVoto(int voto)
        {
            if (voto < 18)
            {
                totalFrio = totalFrio + 1;
                lblFrio.Text = Convert.ToString(totalFrio);
            }
            else if (voto >= 18 && voto <= 28)
            {
                totalAgradavel = totalAgradavel + 1;
                lblAgradavel.Text = Convert.ToString(totalAgradavel);
            }
            else if(voto > 28)
            {
                totalQuente = totalQuente + 1;
                lblQuente.Text = Convert.ToString(totalQuente);
            }
            else
            {
                MessageBox.Show("Digite CORRETAMENTE");
            }
            LimparCampos();
        }
        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if(txtVerificar.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencha o CAMPO");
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
                    MessageBox.Show("Digite apenas NUMERO");

                }
            }

        }
    }
}
