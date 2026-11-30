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
    public partial class frmCalculadoraRetangulo : Form
    {
        public frmCalculadoraRetangulo()
        {
            InitializeComponent();
        }
        private void LimparCamposArea()
        {
            txtArea.Clear();
            txtArea.Focus();
        }
        private void LimparCamposPerimetro()
        {
            txtPerimetro.Clear();
            txtPerimetro.Focus();
        }
        private void VerificarCampos()
        {
            if (txtArea.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo AREA");
                LimparCamposArea();
            }
            else if (txtPerimetro.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Perimetro");
                LimparCamposPerimetro();
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            VerificarCampos();
        }
    }
}
