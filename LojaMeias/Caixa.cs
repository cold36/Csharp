public class Caixa
{
    // O Caixa recebe a maquininha, o carrinho do cliente e o galpão da loja!
    public bool FazerCheckout(Pagamento maquininha, Carrinho carrinho, Estoque estoque)
    {
        // 1. O Caixa pergunta o preço total ao carrinho
        decimal total = carrinho.CalcularTotal();

        // 2. O Caixa passa o valor na maquininha
        bool pagamentoAprovado = maquininha.Cobrar(total);

        // 3. A sua lógica perfeita entra aqui!
        if (pagamentoAprovado)
        {
            Console.WriteLine("Pagamento confirmado! Separando os produtos...");
            
            foreach(Meia meia in carrinho.Itens)
            {
                estoque.RemoverItem(meia,1);
            }
            return true;
        }
        else
        {
            Console.WriteLine("Pagamento recusado. Compra cancelada.");
            return false;
        }
    }
}