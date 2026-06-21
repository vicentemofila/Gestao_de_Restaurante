using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public class Reserva
    {
        public int Id { get; set; }

        public int MesaId { get; set; }

        public string NomeCliente { get; set; }

        public string Telefone { get; set; }

        public int NumeroPessoas { get; set; }

        public DateTime DataReserva { get; set; }

        public Reserva()
        {
        }

        public Reserva(
            int id,
            int mesaId,
            string nomeCliente,
            string telefone,
            int numeroPessoas,
            DateTime dataReserva)
        {
            Id = id;
            MesaId = mesaId;
            NomeCliente = nomeCliente;
            Telefone = telefone;
            NumeroPessoas = numeroPessoas;
            DataReserva = dataReserva;
        }
    }
}
