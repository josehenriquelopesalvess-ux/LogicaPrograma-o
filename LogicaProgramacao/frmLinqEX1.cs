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
    public partial class frmLinqEX1 : Form
    {
        public frmLinqEX1()
        {
            InitializeComponent();
        }

        List<int> lstnumeros = new List<int>();

        private void FiltrarPares()
        {
            var resultado = lstnumeros.Where(numero => numero % 2 == 0);
            listNumeros.DataSource = null;
            listNumeros.DataSource = resultado.ToList();
        }

        private void FiltrarImpares()
        {
            var resultado = lstnumeros.Where(numero => numero % 2 != 0);
            listNumeros.DataSource = null;
            listNumeros.DataSource = resultado.ToList();
        }
        private void Adicionar(int numero)
        {
            lstnumeros.Add(numero);
        }
        private void CarregarNumeros()
        {
            listNumeros.DataSource = null;
            listNumeros.DataSource = lstnumeros;  
        }
        private void LimparCampo()
        {
            txtNumero.Clear();
            txtNumero.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(txtNumero.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Preencher o campo");
            }
            else
            {
                try
                {
                    int Numero;

                    Numero = Convert.ToInt32(txtNumero.Text);

                    Adicionar(Numero);
                    CarregarNumeros();
                    LimparCampo();

                }
                catch
                {
                    MessageBox.Show("Preencher somente numero");
                }
            }
        }

        private void btnFiltrarPares_Click(object sender, EventArgs e)
        {
            FiltrarPares();
        }

        private void btnRemoverFiltro_Click(object sender, EventArgs e)
        {
            CarregarNumeros();
        }

        private void btnFiltrarImpares_Click(object sender, EventArgs e)
        {
            FiltrarImpares();
        }
    }
}
