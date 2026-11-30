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
    public partial class frmEx1PainelAlturas : Form
    {
        public frmEx1PainelAlturas()
        {
            InitializeComponent();
        }

        private void LimparCampos()
        {
            txtAltura.Focus();
            txtAltura.Clear();
        }
        

        int totalBaixo = 0;
        int totalMedio = 0;
        int totalAlto = 0;

        private void verificarVoto(int altura)
        {
            if(altura <= 1.60m)
            {
                totalBaixo = totalBaixo + 1;
                lblBaixa.Text = Convert.ToString(totalBaixo);
            }
            else if(altura > 1.60m && altura < 1.79m)
            {
                totalMedio = totalMedio + 1;
                lblMedia.Text = Convert.ToString(totalMedio);
            }
            else if(altura >= 1.80m && altura <= 2.50m)
            {
                totalAlto = totalAlto + 1;
                lblAlta.Text = Convert.ToString(totalAlto);
            }
            else
            {
                MessageBox.Show("Digite CORRETAMENTE");
            }
            LimparCampos();
        }


        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (txtAltura.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Digite corretamente nos campos");
                txtAltura.Focus();
                txtAltura.Clear();
            }
            else
            {
                int voto;

                try
                {
                    voto = Convert.ToInt32(txtAltura.Text);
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
