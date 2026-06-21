using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using Gestao_de_Restaurante.DAL;

namespace Gestao_de_Restaurante.Repositorios
{
    public class UtilizadorRepositorio
    {
        public bool ValidarLogin(
            string utilizador,
            string senha)
        {
            using var con =
                ConexaoMySQL.ObterLigacao();

            con.Open();

            const string sql =
                @"SELECT COUNT(*)
                  FROM utilizador
                  WHERE NomeUtilizador =
                        @utilizador
                  AND PalavraPasse =
                        @senha;";

            using var cmd =
                new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@utilizador",
                utilizador);

            cmd.Parameters.AddWithValue(
                "@senha",
                senha);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }
    }
}
