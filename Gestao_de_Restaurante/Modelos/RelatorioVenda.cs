using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public class RelatorioVenda
    {
        public DateTime Data { get; set; }

        public int TotalFacturas { get; set; }

        public decimal Subtotal { get; set; }

        public decimal TotalIVA { get; set; }

        public decimal TotalGeral { get; set; }
    }
}
