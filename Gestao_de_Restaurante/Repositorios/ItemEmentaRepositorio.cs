using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using Gestao_de_Restaurante.DAL;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Repositorios
{
    public class ItemEmentaRepositorio
    {
        public List<ItemEmenta> ListarTodos()
        {
            var lista = new List<ItemEmenta>();

            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT
                    id,
                    nome,
                    categoria,
                    preco,
                    taxaiva,
                    disponivel,
                    ingredientes
                  FROM itemementa
                  ORDER BY nome;";

            using var cmd =
                new MySqlCommand(sql, con);

            using var reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new ItemEmenta(
                    id: reader.GetInt32("id"),

                    nome: reader.GetString("nome"),

                    categoria: reader.GetString("categoria"),

                    preco: reader.GetDecimal("preco"),

                    taxaIVA: reader.GetDecimal("taxaiva"),

                    disponivel: reader.GetBoolean("disponivel"),

                    ingredientes:
                        reader.GetString("ingredientes")
                ));
            }

            return lista;
        }

        public void Inserir(ItemEmenta item)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"INSERT INTO itemementa
                (
                    nome,
                    categoria,
                    preco,
                    taxaiva,
                    disponivel,
                    ingredientes
                )
                VALUES
                (
                    @nome,
                    @categoria,
                    @preco,
                    @taxaiva,
                    @disponivel,
                    @ingredientes
                );";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@nome",
                item.Nome);

            cmd.Parameters.AddWithValue(
                "@categoria",
                item.Categoria);

            cmd.Parameters.AddWithValue(
                "@preco",
                item.Preco);

            cmd.Parameters.AddWithValue(
                "@taxaiva",
                item.TaxaIVA);

            cmd.Parameters.AddWithValue(
                "@disponivel",
                item.Disponivel);

            cmd.Parameters.AddWithValue(
                "@ingredientes",
                item.Ingredientes);

            cmd.ExecuteNonQuery();
        }

  
        public void Actualizar(ItemEmenta item)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"UPDATE itemementa
                  SET nome = @nome,
                      categoria = @categoria,
                      preco = @preco,
                      taxaiva = @taxaiva,
                      disponivel = @disponivel,
                      ingredientes = @ingredientes
                  WHERE id = @id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@id",
                item.Id);

            cmd.Parameters.AddWithValue(
                "@nome",
                item.Nome);

            cmd.Parameters.AddWithValue(
                "@categoria",
                item.Categoria);

            cmd.Parameters.AddWithValue(
                "@preco",
                item.Preco);

            cmd.Parameters.AddWithValue(
                "@taxaiva",
                item.TaxaIVA);

            cmd.Parameters.AddWithValue(
                "@disponivel",
                item.Disponivel);

            cmd.Parameters.AddWithValue(
                "@ingredientes",
                item.Ingredientes);

            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"DELETE FROM itemementa
                  WHERE id = @id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@id",
                id);

            cmd.ExecuteNonQuery();
        }
        public ItemEmenta ObterPorId(int id)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT
            id,
            nome,
            categoria,
            preco,
            taxaiva,
            disponivel,
            ingredientes
          FROM itemementa
          WHERE id = @id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@id",
                id);

            using var reader =
                cmd.ExecuteReader();

            if (reader.Read())
            {
                return new ItemEmenta(
                    id: reader.GetInt32("id"),
                    nome: reader.GetString("nome"),
                    categoria: reader.GetString("categoria"),
                    preco: reader.GetDecimal("preco"),
                    taxaIVA: reader.GetDecimal("taxaiva"),
                    disponivel: reader.GetBoolean("disponivel"),
                    ingredientes: reader.GetString("ingredientes")
                );
            }

            return null;
        }
    }
}
