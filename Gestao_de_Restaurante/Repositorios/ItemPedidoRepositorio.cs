using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using Gestao_de_Restaurante.DAL;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Repositorios
{
    public class ItemPedidoRepositorio
    {
        // ADICIONAR ITEM
        public void Inserir(ItemPedido item)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"INSERT INTO itempedido
                (
                    pedidoid,
                    itemementaid,
                    quantidade,
                    observacoes
                )
                VALUES
                (
                    @pedidoid,
                    @itemementaid,
                    @quantidade,
                    @observacoes
                );";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@pedidoid",
                item.PedidoId);

            cmd.Parameters.AddWithValue(
                "@itemementaid",
                item.ItemEmentaId);

            cmd.Parameters.AddWithValue(
                "@quantidade",
                item.Quantidade);

            cmd.Parameters.AddWithValue(
                "@observacoes",
                item.Observacoes);

            cmd.ExecuteNonQuery();
        }

        // LISTAR ITENS DO PEDIDO
        public List<ItemPedido> ListarPorPedido(
            int pedidoId)
        {
            var lista = new List<ItemPedido>();

            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT
                    ip.id,
                    ip.pedidoid,
                    ip.itemementaid,
                    ie.nome,
                    ie.preco,
                    ie.taxaiva,
                    ip.quantidade,
                    ip.observacoes
                  FROM itempedido ip
                  INNER JOIN itemementa ie
                    ON ip.itemementaid = ie.id
                  WHERE ip.pedidoid = @pedidoid;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@pedidoid",
                pedidoId);

            using var reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new ItemPedido
                {
                    Id =
                        reader.GetInt32("id"),

                    PedidoId =
                        reader.GetInt32("pedidoid"),

                    ItemEmentaId =
                        reader.GetInt32(
                            "itemementaid"),

                    NomeItem =
                        reader.GetString("nome"),

                    Preco =
                        reader.GetDecimal("preco"),
                    TaxaIVA =
                        reader.GetDecimal("taxaiva"),

                    Quantidade =
                        reader.GetInt32(
                            "quantidade"),

                    Observacoes =
                        reader.GetString(
                            "observacoes")
                });
            }

            return lista;
        }
    }
}
