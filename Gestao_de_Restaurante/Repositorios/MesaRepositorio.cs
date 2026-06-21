using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using Gestao_de_Restaurante.DAL;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Repositorios
{
    public  class MesaRepositorio
    {
        public List<Mesa> ListarTodos()
        {
            var lista = new List<Mesa>();

    
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT
                    id,
                    numero,
                    capacidade,
                    estado
                  FROM mesa
                  ORDER BY numero;";

            using var cmd =
                new MySqlCommand(sql, con);

            using var reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Mesa(
                    id: reader.GetInt32("id"),
                    numero: reader.GetInt32("numero"),
                    capacidade: reader.GetInt32("capacidade"),
                    estado: reader.GetString("estado")
                ));
            }

            return lista;
        }
        public void Inserir(Mesa mesa)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"INSERT INTO mesa
        (numero, capacidade, estado)
        VALUES
        (@numero, @capacidade, @estado);";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@numero",
                mesa.Numero);

            cmd.Parameters.AddWithValue(
                "@capacidade",
                mesa.Capacidade);

            cmd.Parameters.AddWithValue(
                "@estado",
                mesa.Estado);

            cmd.ExecuteNonQuery();
        }
        public void Actualizar(Mesa mesa)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"UPDATE mesa
          SET numero = @numero,
              capacidade = @capacidade,
              estado = @estado
          WHERE id = @id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@id",
                mesa.Id);

            cmd.Parameters.AddWithValue(
                "@numero",
                mesa.Numero);

            cmd.Parameters.AddWithValue(
                "@capacidade",
                mesa.Capacidade);

            cmd.Parameters.AddWithValue(
                "@estado",
                mesa.Estado);

            cmd.ExecuteNonQuery();
        }
        public void Eliminar(int id)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"DELETE FROM mesa
          WHERE id = @id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@id",
                id);

            cmd.ExecuteNonQuery();
        }
        public void ActualizarEstado(int mesaId, EstadoMesa estado)
        { 
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"UPDATE mesa
          SET Estado = @Estado
          WHERE Id = @Id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@Estado",
                estado.ToString());

            cmd.Parameters.AddWithValue(
                "@Id",
                mesaId);

            cmd.ExecuteNonQuery();
        }
    }
}
