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
    public partial class frmUrna : Form
    {
        public frmUrna()
        {
            InitializeComponent();
        }

        const int numeroBob = 25;
        const int numeroLula = 40;

        int totalBob = 0;
        int totalLula = 0;

        private void LimparCampo()
        {
            txtVoto.Clear();
            txtVoto.Focus();
        }
        


        private void VerificarVoto(int voto)
        {
            if(voto == numeroBob)
            {
                totalBob = totalBob + 1;

                lblBob.Text = Convert.ToString(totalBob);
            }
            else if(voto == numeroLula)
            {
                totalLula = totalLula + 1;

                lblLula.Text = Convert.ToString(totalLula);

            }
            else
            {
                MessageBox.Show("Numero INEXISTENTE");
            }
            LimparCampo();
        }

        private void btnVotar_Click(object sender, EventArgs e)
        {
            if (txtVoto.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o CAMPO");
                txtVoto.Clear();
                txtVoto.Focus();

            }
            else 
            {
                int voto;

                try
                {
                    voto = Convert.ToInt32(txtVoto.Text);
                    VerificarVoto(voto);
                }
                catch
                {
                    MessageBox.Show("Digite SOMENTE numero");
                }
            }

            
        }
    }
}
