using System;
using System.Collections.Generic;
using System.Text;

namespace E_commerce
{
        public class ClienteGold : Cliente
        {
        internal Endereco Endereco { get; set; }

        public override decimal CalcularDesconto(decimal subtotal)
            {
                return subtotal * 0.30m;
            }

            public bool FreteGratis()
            {
                return true;
            }
        }
    }

