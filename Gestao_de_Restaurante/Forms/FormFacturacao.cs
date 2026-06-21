using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gestao_de_Restaurante.Repositorios;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormFacturacao : Form
    {
        public FormFacturacao()
        {
            InitializeComponent();
        }
        private readonly PedidoRepositorio pedidoRepositorio = new PedidoRepositorio();

        private readonly ItemPedidoRepositorio itemPedidoRepositorio = new ItemPedidoRepositorio();

        private readonly FacturaRepositorio facturaRepositorio = new FacturaRepositorio();

        private Factura factura = new Factura();

        private void button1_Click(object sender, EventArgs e)
        {
            int pedidoId =
        Convert.ToInt32(
            cbPedido.SelectedValue);

            factura = new Factura();

            factura.PedidoId =
                pedidoId;

            factura.DataEmissao =
                DateTime.Now;

            factura.Itens =
                itemPedidoRepositorio
                    .ListarPorPedido(
                        pedidoId);

            dgvItens.DataSource =
                factura.Itens;

            lblSubtotal.Text =
                $"Subtotal: {factura.CalcularSubtotal():N2}";

            lblIVA.Text =
                $"IVA: {factura.CalcularIVA():N2}";

            lblTotal.Text =
                $"Total: {factura.CalcularTotal():N2}";
        }

        private void FormFacturacao_Load(object sender, EventArgs e)
        {
            cbPedido.DataSource = pedidoRepositorio.ListarTodos();

            cbPedido.DisplayMember = "Id";

            cbPedido.ValueMember = "Id";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                facturaRepositorio
                    .Inserir(factura);

                var pedido =
                    pedidoRepositorio
                        .ObterPorId(
                            factura.PedidoId);

                pedido.Estado =
                    EstadoPedido.Facturado;

                pedidoRepositorio
                    .Actualizar(pedido);

                var mesaRepositorio =
                    new MesaRepositorio();

                mesaRepositorio
                    .ActualizarEstado(
                        pedido.MesaId,
                        EstadoMesa.Livre);
                var frm = new FormVisualizarFactura(factura);

                frm.ShowDialog();

                MessageBox.Show(
                    "Factura emitida com sucesso.");

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        private void dgvItens_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
