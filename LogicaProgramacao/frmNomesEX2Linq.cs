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
    public partial class frmNomesEX2Linq : Form
    {
        public frmNomesEX2Linq()
        {
            InitializeComponent();
        }

        List<string> lstNome = new List<string>();

        private void FiltrarNome(string nomedigitado)
        {
            listResultado.DataSource = null;

            listResultado.DataSource = (from nome in lstNome where nome == nomedigitado select nome).ToList();
        }
        private void LimparCampo()
        {
            txtNome.Clear();
            txtNome.Focus();
        }

        private void CarregarNomes()
        {
            listResultado.DataSource = null;
            listResultado.DataSource = lstNome;
        }
        private void AdicionarNomes(string nome)
        {
            lstNome.Add(nome);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(txtNome.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo Nome");
            }
            else
            {
                try
                {
                    string nome;

                    nome = txtNome.Text;

                    AdicionarNomes(nome);
                    CarregarNomes();
                    LimparCampo();
                }
                catch
                {
                    MessageBox.Show("Preencher somente com letras");
                }
            }
            
        }

        private void btnFiltrarNome_Click(object sender, EventArgs e)
        {
            string nomedigitado;

            nomedigitado = txtNome.Text;

            FiltrarNome(nomedigitado);
        }
    }
}
