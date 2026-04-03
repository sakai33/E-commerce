using E_commerce;

namespace MarketplaceDS.Services
{
    public class Gerenciador
    {
        public Cliente Cliente { get; set; }
        public Carrinho Carrinho { get; set; }

        public void FinalizarCompra()
        {
            decimal subtotal = Carrinho.CalcularSubtotal();
            decimal desconto = Cliente.CalcularDesconto(subtotal);
            decimal frete = Cliente.Endereco.CalcularFrete();

            if (Cliente is ClienteGold)
                frete = 0;

            decimal total = subtotal - desconto + frete;

            Console.WriteLine($"Subtotal: R$ {subtotal}");
            Console.WriteLine($"Desconto: R$ {desconto}");
            Console.WriteLine($"Frete: R$ {frete}");
            Console.WriteLine($"Total: R$ {total}");
            Console.WriteLine("-------------------------");
        }
    }
}