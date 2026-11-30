using LogicaProgramacao.classe;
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
            else
            {
                double area, perimetro, resultadoArea, resultadoPerimetro;
                try
                {
                    area = Convert.ToDouble(txtArea.Text);
                    perimetro = Convert.ToDouble(txtPerimetro.Text);

                    Calculo obj = new Calculo();

                    resultadoArea = obj.Area(area, perimetro);
                    resultadoPerimetro = obj.perimetro(area, perimetro);

                    lblArea.Text = resultadoArea.ToString("C2");
                    lblPerimetro.Text = resultadoPerimetro.ToString("C2");
                }
                catch
                {
                    MessageBox.Show("Preencher somente com numeros");
                }
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            VerificarCampos();
        }
    }
}
