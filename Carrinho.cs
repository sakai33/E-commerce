using E_commerce;
using System.Collections.Generic;

namespace MarketplaceDS.Services
{
    public class Carrinho
    {
        private List<Produto> produtos = new List<Produto>();

        public List<Produto> Produtos { get; set; } = new List<Produto>();
        public decimal CalcularSubtotal()
        {
            decimal total = 0;

            foreach (var produto in Produtos)
            {
                total += produto.Preco;
            }

            return total;
        }
    }
}