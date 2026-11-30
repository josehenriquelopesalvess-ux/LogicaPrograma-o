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
    public partial class frmPrecoEX3Linq : Form
    {
        public frmPrecoEX3Linq()
        {
            InitializeComponent();
        }

        List<decimal> lstNumeros = new List<decimal>();

        private void Adicionar(decimal preco)
        {
            lstNumeros.Add(preco);
        }

        private decimal CalculoTotal(decimal Valor, decimal soma)
        {
            decimal valotTotal;

            valotTotal = Valor + (Valor + soma);

            return valotTotal;
        }
        private void CarregarNumeros()
        {
            listResultado.DataSource = null;
            listResultado.DataSource = lstNumeros;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal preco;

            preco = Convert.ToDecimal(txtPreco.Text);

            Adicionar(preco);
            CarregarNumeros();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            
        }
    }
}
