using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Excepções
{
    public class ItemIndisponivel
        : Exception
    {
        public ItemIndisponivel(string mensagem): base(mensagem)
        {
        }
    }
  
}
