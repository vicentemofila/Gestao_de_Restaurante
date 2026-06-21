using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Modelos
{
    public interface IFacturavel
    {
        decimal CalcularSubtotal();
        decimal CalcularIVA();
        decimal CalcularTotal();
    }
}
