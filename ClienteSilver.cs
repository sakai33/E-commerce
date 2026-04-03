using System;
using System.Collections.Generic;
using System.Text;

namespace E_commerce
{
   
        public class ClienteSilver : Cliente
        {
            public override decimal CalcularDesconto(decimal subtotal)
            {
                return subtotal * 0.30m;
            }
        }
    }

