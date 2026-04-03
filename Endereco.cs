using System;
using System.Collections.Generic;
using System.Text;

namespace E_commerce
{
    internal class Endereco
    {
            public string Cidade { get; set; }
            public string Estado { get; set; }

        public decimal CalcularFrete()
        {
            if (Cidade.ToLower() == "votorantim")
            {
                return 10m;
            }
            else if (Estado.ToUpper() == "SP")
            {
                return 30m;
            }
            else
            {
                return 50m;
            }
        }
    }
    }


