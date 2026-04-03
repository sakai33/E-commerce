using E_commerce;
using MarketplaceDS.Services;
using System;

namespace MarketplaceDS
{
    class Program
    {
        static void Main(string[] args)
        {
            // CENÁRIO A
            Console.WriteLine("CENÁRIO A");

            Cliente clienteA = new ClienteBronze
            {
                Nome = "Bronze",
                Endereco = new Endereco
                {
                    Cidade = "Votorantim",
                    Estado = "SP"
                }
            };

            Carrinho carrinhoA = new Carrinho();
            carrinhoA.Produtos.Add(new Produto("Produto 1", 100));
            carrinhoA.Produtos.Add(new Produto("Produto 2", 50));
            carrinhoA.Produtos.Add(new Produto("Produto 3", 30));

            Gerenciador gerA = new Gerenciador
            {
                Cliente = clienteA,
                Carrinho = carrinhoA
            };

            gerA.FinalizarCompra();

            // CENÁRIO B
            Console.WriteLine("CENÁRIO B");

            Cliente clienteB = new ClienteGold
            {
                Nome = "Gold",
                Endereco = new Endereco
                {
                    Cidade = "Fortaleza",
                    Estado = "CE"
                }
            };

            Carrinho carrinhoB = new Carrinho();

            for (int i = 1; i <= 8; i++)
            {
                carrinhoB.Produtos.Add(new Produto("Produto " + i, 20));
            }

            Gerenciador gerB = new Gerenciador
            {
                Cliente = clienteB,
                Carrinho = carrinhoB
            };

            gerB.FinalizarCompra();
        }
    }
}