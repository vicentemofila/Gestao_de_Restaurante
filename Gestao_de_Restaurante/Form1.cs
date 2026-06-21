using MySqlConnector;
using Gestao_de_Restaurante.DAL;
using Gestao_de_Restaurante.Forms;

namespace Gestao_de_Restaurante
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void reservasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new FormFacturacao().ShowDialog();
        }

        private void mesasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new FormMesas().ShowDialog();
        }

        private void ementaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new FormEmenta().ShowDialog();
        }

        private void pedidosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormPedidos().ShowDialog();
        }

        private void reservasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormReservas().ShowDialog();
        }

        private void vendasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormRelatorios().ShowDialog();
        }

        private void plantaDasMesasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormMesasVisual().ShowDialog();
        }
    }
}
