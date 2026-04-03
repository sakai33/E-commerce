using System;
using System.Collections.Generic;
using System.Text;

namespace E_commerce
{
        public class ClienteBronze : Cliente
        {
        internal Endereco Endereco { get; set; }

        public override decimal CalcularDesconto(decimal subtotal)
            {
                return subtotal * 0.10m;
            }
        }
    }

