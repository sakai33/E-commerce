using System;
using System.Collections.Generic;
using System.Text;

namespace E_commerce
{
    public class Cliente
    {
        public string Nome { get; set; }
        private Endereco Endereco { get; set; }

        public virtual decimal CalcularDesconto(decimal subtotal)
        {
            return 0;
        }
    }
}