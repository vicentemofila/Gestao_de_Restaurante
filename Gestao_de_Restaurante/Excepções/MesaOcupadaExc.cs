using System;
using System.Collections.Generic;
using System.Text;

namespace Gestao_de_Restaurante.Excepções
{
    public class MesaOcupadaExc : Exception
    {
        public MesaOcupadaExc(string mensagem)
            : base(mensagem)
        {
        }
    }
}
