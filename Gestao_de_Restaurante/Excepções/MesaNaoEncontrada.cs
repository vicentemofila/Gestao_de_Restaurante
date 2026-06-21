using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Excepções
{
    internal class MesaNaoEncontrada: Exception
    {
        public MesaNaoEncontrada(
            string mensagem)
            : base(mensagem)
        {
        }
    }
}
