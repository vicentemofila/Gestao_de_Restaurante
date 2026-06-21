using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Printing;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormVisualizarFactura : Form
    {
        private Factura factura;


        public FormVisualizarFactura(Factura factura)
        {
            InitializeComponent();

            this.factura = factura;

        }

        private void MostrarFactura()
        {
            StringBuilder sb =
                new StringBuilder();

            sb.AppendLine(
                "================================");

            sb.AppendLine(
                "      FACTURA RESTAURANTE");

            sb.AppendLine(
                "================================");

            sb.AppendLine(
                $"Data: {factura.DataEmissao:dd/MM/yyyy HH:mm}");

            sb.AppendLine(
                $"Pedido Nº: {factura.PedidoId}");

            sb.AppendLine("");

            sb.AppendLine(
                "Itens:");

            sb.AppendLine(
                "--------------------------------");

            foreach (var item in factura.Itens)
            {
                sb.AppendLine(
                    $"{item.NomeItem}");

                sb.AppendLine(
                    $"{item.Quantidade} x {item.Preco:N2} = {item.Subtotal:N2}");

                sb.AppendLine("");
            }

            sb.AppendLine(
                "--------------------------------");

            sb.AppendLine(
                $"Subtotal: {factura.CalcularSubtotal():N2}");

            sb.AppendLine(
                $"IVA: {factura.CalcularIVA():N2}");

            sb.AppendLine(
                $"TOTAL: {factura.CalcularTotal():N2}");

            sb.AppendLine(
                "================================");

            rtbFactura.Text =
                sb.ToString();
        }
        private void FormVisualizarFactura_Load(object sender, EventArgs e)
        {
            MostrarFactura();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;

            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString(rtbFactura.Text, new Font("Consolas", 10), Brushes.Black, 20, 20);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();

        }
    }
}
