using System;
using System.Collections.Generic;
using System.Text;

namespace E_commerce
{
    public class Produto
    {   
            public string Nome { get; set; }
            public decimal Preco { get; set; }

            public Produto(string nome, decimal preco)
            {
                Nome = nome;
                Preco = preco;
            }
        }
    }


