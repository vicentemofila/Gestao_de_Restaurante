using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gestao_de_Restaurante.Repositorios;
using Gestao_de_Restaurante.Modelos;
using Gestao_de_Restaurante.DAL;
using MySqlConnector;

namespace Gestao_de_Restaurante.Forms
{
    public partial class FormRelatorios : Form
    {
        public FormRelatorios()
        {
            InitializeComponent();
        }
        private readonly FacturaRepositorio facturaRepositorio = new FacturaRepositorio();
        public List<RelatorioVenda> ObterRelatorioDiario()
        {
            var lista = new List<RelatorioVenda>();

            using var con = ConexaoMySQL.ObterLigacao();
            con.Open();

            const string sql =
            @"SELECT
        DATE(DataEmissao) AS Data,
        COUNT(*) AS TotalFacturas,
        SUM(Subtotal) AS Subtotal,
        SUM(IVA) AS TotalIVA,
        SUM(Total) AS TotalGeral
      FROM factura
      GROUP BY DATE(DataEmissao)
      ORDER BY Data DESC";

            using var cmd = new MySqlCommand(sql, con);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new RelatorioVenda
                {
                    Data = reader.GetDateTime("Data"),
                    TotalFacturas = reader.GetInt32("TotalFacturas"),
                    Subtotal = reader.GetDecimal("Subtotal"),
                    TotalIVA = reader.GetDecimal("TotalIVA"),
                    TotalGeral = reader.GetDecimal("TotalGeral")
                });
            }

            return lista;
        }
        private void FormRelatorios_Load(object sender, EventArgs e)
        {
            dgvRelatorio.DataSource = facturaRepositorio.ObterRelatorioDiario();

            dgvPratosMaisVendidos.DataSource = facturaRepositorio.ObterPratosMaisVendidos();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dgvRelatorio.DataSource =
                    facturaRepositorio
                        .ObterRelatorioDiario();
                dgvPratosMaisVendidos.DataSource = facturaRepositorio.ObterPratosMaisVendidos();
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
