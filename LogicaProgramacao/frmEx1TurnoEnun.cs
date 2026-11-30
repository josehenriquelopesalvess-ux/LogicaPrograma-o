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
    public partial class frmEx1TurnoEnun : Form
    {
        public frmEx1TurnoEnun()
        {
            InitializeComponent();
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtNome.Focus();
        }

        private int VerificarTurno(string nome, TipoTurno tipoTurno)
        {
            if(tipoTurno == TipoTurno.Manha)
            {
                MessageBox.Show ($"Bom Dia, {nome}. Sua aula começa às 9h.");
            }
            else if (tipoTurno == TipoTurno.Tarde)
            {
                MessageBox.Show ($"Boa Tarde, {nome} Sua aula começa às 14h.");
            }
            else if (tipoTurno == TipoTurno.Noite)
            {
                MessageBox.Show ($"Boa Noite, {nome} Sua aula começa às 20h");
            }
            return  0;
        }

        private enum TipoTurno
        {
            Manha,
            Tarde,
            Noite
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            string nome;
            int resultado;

            TipoTurno tiposelecionado;

            nome = txtNome.Text;
            tiposelecionado = (TipoTurno) CbTurno.SelectedIndex;

            resultado = VerificarTurno(nome, tiposelecionado);

            lblResultado.Text = resultado.ToString();
        }
    }
}
