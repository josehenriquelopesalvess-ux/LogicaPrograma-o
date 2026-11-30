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
    public partial class frmCalculoPorcentagem : Form
    {
        public frmCalculoPorcentagem()
        {
            InitializeComponent();
        }



        private void btnCalcular_Click(object sender, EventArgs e)
        {

            if(txtPorcentagem.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Salario");
                txtSalario.Clear();
                txtSalario.Focus();
            }
            else if(txtPorcentagem.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Porcentagem");
                txtPorcentagem.Clear();
                txtPorcentagem.Focus();
            }
            else if (!rbAumento.Checked && !rbDesconto.Checked)
            {
                MessageBox.Show("Preencher alguma opção");
            }
         
            else
            {
                double salario, porcentagem, resultado = 0;
                try
                {
                    salario = Convert.ToDouble(txtSalario.Text);
                    porcentagem = Convert.ToDouble(txtPorcentagem.Text);

                    Calculo obj = new Calculo();

                    if(rbAumento.Checked)
                    {
                        resultado = obj.Aumento(salario, porcentagem);
                    }
                    else if (rbDesconto.Checked)
                    {
                        resultado = obj.Desconto(salario, porcentagem);
                    }
                    lblResultado.Text = resultado.ToString("C2");

                }
                catch
                {
                    MessageBox.Show("Preencher somente com numeros");
                }

                
            }
        }
    }
}
