using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gestao_de_Restaurante.Modelos;
using Gestao_de_Restaurante.Repositorios;
using Gestao_de_Restaurante.Excepções;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormPedidos : Form
    {
        private readonly PedidoRepositorio pedidoRepositorio = new PedidoRepositorio();
        private int pedidoId = 0;
        public FormPedidos()
        {
            InitializeComponent();
        }
        private readonly ItemPedidoRepositorio itemPedidoRepositorio = new ItemPedidoRepositorio();

        private void CarregarItensPedido()
        {
            dgvItens.DataSource = itemPedidoRepositorio.ListarPorPedido(pedidoId);
        }
        private void CarregarPedidos()
        {
            dgvPedidos.DataSource = pedidoRepositorio.ListarTodos();
        }

        private void btnAbrirPedido_Click(object sender, EventArgs e)
        {
            try
            {
                var pedido = new Pedido
                {
                    MesaId =
                        Convert.ToInt32(
                            cbMesa.SelectedValue),

                    DataPedido =
                        DateTime.Now,

                    Estado =
                        EstadoPedido.Pendente
                };
                var mesaRepositorio = new MesaRepositorio();
                var mesa = mesaRepositorio.ListarTodos().FirstOrDefault(m => m.Id == Convert.ToInt32(cbMesa.SelectedValue));

                if (mesa != null &&
                    mesa.Estado == "Ocupada")
                {
                    throw new MesaOcupadaExc(
                        "Esta mesa já está ocupada.");
                }

                pedidoRepositorio.Inserir(pedido);

                MessageBox.Show(
                    "Pedido aberto!");

                CarregarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (pedidoId == 0)
                {
                    MessageBox.Show("Seleccione um pedido.");
                    return;
                }

                if (cbItem.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione um item da ementa.");
                    return;
                }
                var itemEmentaRepositorio = new ItemEmentaRepositorio();

                var itemEmenta =
                    itemEmentaRepositorio.ObterPorId(
                        Convert.ToInt32(
                            cbItem.SelectedValue));

                if (!itemEmenta.Disponivel)
                {
                    throw new ItemIndisponivel(
                        "Item indisponível.");
                }
                var pedidoRepositorio = new PedidoRepositorio();

                var pedido =
                    pedidoRepositorio.ObterPorId(
                        pedidoId);

                if (pedido != null &&
                    pedido.Estado ==
                    EstadoPedido.Facturado)
                {
                    throw new PedidoJaFechado(
                        "Pedido já foi facturado.");
                }

                var item = new ItemPedido
                {
                    PedidoId = pedidoId,
                    ItemEmentaId = Convert.ToInt32(cbItem.SelectedValue),
                    Quantidade = Convert.ToInt32(nudQuantidade.Value),
                    Observacoes = txtObservacoes.Text
                };


                itemPedidoRepositorio.Inserir(item);


                MessageBox.Show("Item adicionado!");
                CarregarItensPedido();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            var mesaRepositorio = new MesaRepositorio();

            mesaRepositorio.ActualizarEstado(
                Convert.ToInt32(cbMesa.SelectedValue),
                EstadoMesa.Ocupada);
        }

        private void dgvPedidos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var linha =
                    dgvPedidos.Rows[e.RowIndex];

                pedidoId =
                    Convert.ToInt32(
                        linha.Cells["Id"].Value);

                CarregarItensPedido();
            }
        }
        private void CarregarMesas()
        {
            var mesaRepositorio =
                new MesaRepositorio();

            cbMesa.DataSource =
                mesaRepositorio.ListarTodos();

            cbMesa.DisplayMember =
                "Numero";

            cbMesa.ValueMember =
                "Id";
        }
        private void CarregarItensEmenta()
        {
            var repo = new ItemEmentaRepositorio();

            cbItem.DataSource = repo.ListarTodos();
            cbItem.DisplayMember = "Nome";
            cbItem.ValueMember = "Id";
            cbItem.SelectedIndex = -1;
        }

        private void FormPedidos_Load(object sender, EventArgs e)
        {
            CarregarMesas();
            CarregarPedidos();
            CarregarItensEmenta();
            cbEstado.DataSource = Enum.GetValues(typeof(EstadoPedido));
        }

        private void btnEmitirFactura_Click(object sender, EventArgs e)
        {
            try
            {
                if (pedidoId == 0)
                {
                    MessageBox.Show(
                        "Seleccione um pedido.");

                    return;
                }

                var itens =
                    itemPedidoRepositorio
                        .ListarPorPedido(
                            pedidoId);

                var factura =
                    new Factura
                    {
                        PedidoId = pedidoId,

                        DataEmissao =
                            DateTime.Now,

                        Itens = itens
                    };

                var facturaRepositorio =
                    new FacturaRepositorio();

                facturaRepositorio
                    .Inserir(factura);

                pedidoRepositorio
                    .ActualizarEstado(
                        pedidoId,
                        EstadoPedido.Facturado);

                MessageBox.Show(
                    $"Subtotal: {factura.CalcularSubtotal():C}\n" +
                    $"IVA: {factura.CalcularIVA():C}\n" +
                    $"Total: {factura.CalcularTotal():C}");

                CarregarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            var pedido =
                pedidoRepositorio.ObterPorId(
                    pedidoId);

            var mesaRepositorio =
                new MesaRepositorio();

            mesaRepositorio.ActualizarEstado(
                pedido.MesaId,
                EstadoMesa.Livre);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (pedidoId == 0)
                {
                    MessageBox.Show(
                        "Seleccione um pedido.");

                    return;
                }

                var estado =
                    Enum.Parse<EstadoPedido>(
                        cbEstado.Text);

                pedidoRepositorio
                    .ActualizarEstado(
                        pedidoId,
                        estado);

                MessageBox.Show(
                    "Estado actualizado.");

                CarregarPedidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
