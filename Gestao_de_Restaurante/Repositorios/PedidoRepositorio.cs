using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using Gestao_de_Restaurante.DAL;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Repositorios
{
    public class PedidoRepositorio
    {
        // ABRIR PEDIDO
        public void Inserir(Pedido pedido)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"INSERT INTO pedido
                (
                    mesaid,
                    datapedido,
                    estado
                )
                VALUES
                (
                    @mesaid,
                    @datapedido,
                    @estado
                );";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@mesaid",
                pedido.MesaId);

            cmd.Parameters.AddWithValue(
                "@datapedido",
                pedido.DataPedido);

            cmd.Parameters.AddWithValue(
                "@estado",
                pedido.Estado.ToString());

            cmd.ExecuteNonQuery();
        }

        // LISTAR PEDIDOS
        public List<Pedido> ListarTodos()
        {
            var lista = new List<Pedido>();

            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT
                    id,
                    mesaid,
                    datapedido,
                    estado
                  FROM pedido
                  ORDER BY datapedido DESC;";

            using var cmd =
                new MySqlCommand(sql, con);

            using var reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Pedido(
                    id: reader.GetInt32("id"),

                    mesaId:
                        reader.GetInt32("mesaid"),

                    dataPedido:
                        reader.GetDateTime(
                            "datapedido"),

                    estado:
                        Enum.Parse<EstadoPedido>(
                            reader.GetString(
                                "estado"))
                ));
            }

            return lista;
        }

        // ALTERAR ESTADO
        public void ActualizarEstado(
            int pedidoId,
            EstadoPedido estado)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"UPDATE pedido
                  SET estado = @estado
                  WHERE id = @id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@id",
                pedidoId);

            cmd.Parameters.AddWithValue(
                "@estado",
                estado.ToString());

            cmd.ExecuteNonQuery();
        }
        public Pedido ObterPorId(int id)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT
            id,
            mesaid,
            datapedido,
            estado
          FROM pedido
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
                return new Pedido(
                    id: reader.GetInt32("id"),
                    mesaId: reader.GetInt32("mesaid"),
                    dataPedido: reader.GetDateTime("datapedido"),
                    estado: Enum.Parse<EstadoPedido>(
                        reader.GetString("estado"))
                );
            }

            return null;
        }
        public void Actualizar(Pedido pedido)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"UPDATE pedido
          SET estado = @estado
          WHERE id = @id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@estado",
                pedido.Estado.ToString());

            cmd.Parameters.AddWithValue(
                "@id",
                pedido.Id);

            cmd.ExecuteNonQuery();
        }

    }
}
