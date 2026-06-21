using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public class Mesa
    {
        public int Id { get; set; }

        public int Numero { get; set; }

        public int Capacidade { get; set; }

        public string Estado { get; set; }

        public Mesa()
        {
        }

        public Mesa(
            int id,
            int numero,
            int capacidade,
            string estado)
        {
            Id = id;
            Numero = numero;
            Capacidade = capacidade;
            Estado = estado;
        }
    }
}
