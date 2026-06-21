using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public class Pedido
    {
        public int Id { get; set; }

        public int MesaId { get; set; }

        public DateTime DataPedido { get; set; }

        public EstadoPedido Estado { get; set; }

        public Pedido()
        {
        }

        public Pedido(
            int id,
            int mesaId,
            DateTime dataPedido,
            EstadoPedido estado)
        {
            Id = id;
            MesaId = mesaId;
            DataPedido = dataPedido;
            Estado = estado;
        }
    }
}
