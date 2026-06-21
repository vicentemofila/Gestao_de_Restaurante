using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;


namespace Gestao_de_Restaurante.DAL
{
    public static class ConexaoMySQL
    {
        
        private const string StringLigacao =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=restaurante;" +
            "Uid=root;" +
            "Pwd=;";

        
        public static MySqlConnection ObterLigacao()
            => new MySqlConnection(StringLigacao);
    }
}
