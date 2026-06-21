using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public class Factura : IFacturavel
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }

        public DateTime DataEmissao { get; set; }

        public List<ItemPedido> Itens { get; set; }

        public Factura()
        {
            Itens = new List<ItemPedido>();
        }

        public decimal CalcularSubtotal()
        {
            return Itens.Sum(i => i.Preco * i.Quantidade);
        }

        public decimal CalcularIVA()
        {
            decimal iva = 0;

            foreach (var item in Itens)
            {
                iva += item.Preco *
                       item.Quantidade *
                       (item.TaxaIVA / 100);
            }

            return iva;
        }

        public decimal CalcularTotal()
        {
            return CalcularSubtotal() + CalcularIVA();
        }
    }
}
