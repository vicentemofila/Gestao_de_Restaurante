using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using Gestao_de_Restaurante.DAL;
using Gestao_de_Restaurante.Modelos;

namespace Gestao_de_Restaurante.Repositorios
{
    public class ReservaRepositorio
    {
        public void Inserir(Reserva reserva)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"INSERT INTO reserva
                (
                    MesaId,
                    NomeCliente,
                    Telefone,
                    NumeroPessoas,
                    DataReserva
                )
                VALUES
                (
                    @MesaId,
                    @NomeCliente,
                    @Telefone,
                    @NumeroPessoas,
                    @DataReserva
                );";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@MesaId",
                reserva.MesaId);

            cmd.Parameters.AddWithValue(
                "@NomeCliente",
                reserva.NomeCliente);

            cmd.Parameters.AddWithValue(
                "@Telefone",
                reserva.Telefone);

            cmd.Parameters.AddWithValue(
                "@NumeroPessoas",
                reserva.NumeroPessoas);

            cmd.Parameters.AddWithValue(
                "@DataReserva",
                reserva.DataReserva);

            cmd.ExecuteNonQuery();
        }

        public List<Reserva> ListarTodos()
        {
            var lista = new List<Reserva>();

            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT *
                  FROM reserva
                  ORDER BY DataReserva;";

            using var cmd =
                new MySqlCommand(sql, con);

            using var reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Reserva(
                    reader.GetInt32("Id"),
                    reader.GetInt32("MesaId"),
                    reader.GetString("NomeCliente"),
                    reader.GetString("Telefone"),
                    reader.GetInt32("NumeroPessoas"),
                    reader.GetDateTime("DataReserva")
                ));
            }

            return lista;
        }
        public bool ExisteReserva(int mesaId, DateTime dataReserva)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT COUNT(*)
          FROM reserva
          WHERE MesaId = @MesaId
          AND DATE(DataReserva) =
              DATE(@DataReserva);";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@MesaId",
                mesaId);

            cmd.Parameters.AddWithValue(
                "@DataReserva",
                dataReserva);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }
        public void Eliminar(int id)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"DELETE FROM reserva
          WHERE Id = @Id;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@Id",
                id);

            cmd.ExecuteNonQuery();
        }
    }
}
