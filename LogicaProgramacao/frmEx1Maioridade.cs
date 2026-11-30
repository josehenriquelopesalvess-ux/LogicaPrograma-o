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
    public partial class frmEx1Maioridade : Form
    {
        public frmEx1Maioridade()
        {
            InitializeComponent();
        }

        private void brnMostrar_Click(object sender, EventArgs e)
        {
            if (txtIdade.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo de forma Correta");
                txtIdade.Focus();
                txtIdade.Clear();
            }
            else
            {
                decimal menor, maior, idade;
                string classificacao ="";

                idade = Convert.ToDecimal(txtIdade.Text);
                try
                {
                    if (idade < 0 || idade > 100 )
                    {
                        MessageBox.Show("Preencha a sua idade corretamente");
                    }

                   if( idade >= 18 && idade < 100)
                    {
                        classificacao = "Maior de idade";
                        lblClassificacao.ForeColor = Color.Green;
                    }
                   else if( idade >= 0 && idade <= 17)
                    {
                        classificacao = "Menor de idade";
                        lblClassificacao.ForeColor = Color.Red;
                    }

                    lblResultado.Text = Convert.ToString(idade);
                    lblClassificacao.Text = (classificacao);
                }

                catch
                {
                        MessageBox.Show("Preencher a idade de forma correta");
                }

            }
                

                
        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }
    }
}
