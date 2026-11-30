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
    public partial class frmLacoExemplo : Form
    {
        public frmLacoExemplo()
        {
            InitializeComponent();
        }

        private void Mostrar(string nome, int qtd)
        {

            for (int I = 0;I < qtd  ; I++ )
            {

                lstResultado.Items.Add(nome);
            }
        }


        private void btnVer_Click(object sender, EventArgs e)
        {
            string nome;
            int qtd;

            nome = txtNome.Text;
            qtd = Convert.ToInt32(txtQtde.Text);

            Mostrar(nome, qtd);

        }
    }
}
