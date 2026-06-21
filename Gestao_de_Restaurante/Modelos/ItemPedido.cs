using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public class ItemPedido
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }

        public int ItemEmentaId { get; set; }

        public string NomeItem { get; set; }

        public decimal Preco { get; set; }

        public int Quantidade { get; set; }

        public string Observacoes { get; set; }
        public decimal TaxaIVA { get; set; }


        public decimal Subtotal
        {
            get
            {
                return Preco * Quantidade;
            }
        }

        public ItemPedido()
        {
        }
    }
}
