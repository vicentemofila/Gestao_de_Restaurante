using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public class ItemEmenta
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public string Categoria { get; set; }

        public decimal Preco { get; set; }

        public decimal TaxaIVA { get; set; }

        public bool Disponivel { get; set; }

        public string Ingredientes { get; set; }

        public ItemEmenta()
        {
        }

        public ItemEmenta(
            int id,
            string nome,
            string categoria,
            decimal preco,
            decimal taxaIVA,
            bool disponivel,
            string ingredientes)
        {
            Id = id;
            Nome = nome;
            Categoria = categoria;
            Preco = preco;
            TaxaIVA = taxaIVA;
            Disponivel = disponivel;
            Ingredientes = ingredientes;
        }
    }
}
