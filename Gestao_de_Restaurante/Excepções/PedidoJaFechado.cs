using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Excepções
{
    public class PedidoJaFechado
         : Exception
    {
        public PedidoJaFechado(string mensagem): base(mensagem)
        {
        }
    }
}
