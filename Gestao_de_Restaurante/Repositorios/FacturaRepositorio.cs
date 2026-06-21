using Gestao_de_Restaurante.DAL;
using Gestao_de_Restaurante.Modelos;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Gestao_de_Restaurante.Repositorios
{
    public class FacturaRepositorio
    {
        public void Inserir(
            Factura factura)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"INSERT INTO factura
                (
                    PedidoId,
                    DataEmissao,
                    Subtotal,
                    IVA,
                    Total
                )
                VALUES
                (
                    @PedidoId,
                    @DataEmissao,
                    @Subtotal,
                    @IVA,
                    @Total
                );";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@PedidoId",
                factura.PedidoId);

            cmd.Parameters.AddWithValue(
                "@DataEmissao",
                factura.DataEmissao);

            cmd.Parameters.AddWithValue(
                "@Subtotal",
                factura.CalcularSubtotal());

            cmd.Parameters.AddWithValue(
                "@IVA",
                factura.CalcularIVA());

            cmd.Parameters.AddWithValue(
                "@Total",
                factura.CalcularTotal());

            cmd.ExecuteNonQuery();
        }
        public List<RelatorioVenda> ObterRelatorioDiario()
        {
            var lista = new List<RelatorioVenda>();

            using var con =
                ConexaoMySQL.ObterLigacao();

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
          ORDER BY Data DESC;";

            using var cmd =
                new MySqlCommand(sql, con);

            using var reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new RelatorioVenda
                {
                    Data =
                        reader.GetDateTime("Data"),

                    TotalFacturas =
                        reader.GetInt32(
                            "TotalFacturas"),

                    Subtotal =
                        reader.GetDecimal(
                            "Subtotal"),

                    TotalIVA =
                        reader.GetDecimal(
                            "TotalIVA"),

                    TotalGeral =
                        reader.GetDecimal(
                            "TotalGeral")
                });
            }

            return lista;
        }
        public DataTable ObterPratosMaisVendidos()
        {
            var tabela = new DataTable();

            using var con = ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
            @"SELECT
        ie.Nome,
        SUM(ip.Quantidade) AS TotalVendido
      FROM itempedido ip
      INNER JOIN itemementa ie
        ON ie.Id = ip.ItemEmentaId
      GROUP BY ie.Nome
      ORDER BY TotalVendido DESC;";

            using var da =
                new MySqlDataAdapter(sql, con);

            da.Fill(tabela);

            return tabela;
        }
    }
}
