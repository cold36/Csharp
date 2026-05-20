public class Carrinho
{
    private List<Meia> _itensNoCarrinho = new List<Meia>();

    public void AdicionarItem(Meia meia, int quantidade = 1)
    {   
        for(int i = 0; i < quantidade; i++)
        {
            _itensNoCarrinho.Add(meia);
        }
        Console.WriteLine($"Item {meia.Sku} adcionado ao carrinho.");
    } 

    public void RemoverItem(Meia meia)
    {
        // O RemoveAll lê-se assim: "Remova todo 'item' onde o Sku do 'item' for igual ao Sku da 'meia' que recebi"
        int quantidadeRemovida = _itensNoCarrinho.RemoveAll(item => item.Sku == meia.Sku);

        if (quantidadeRemovida > 0)
        {
            Console.WriteLine($"{quantidadeRemovida} par(es) da meia {meia.Sku} removido(s) do carrinho.");
        }
        else
        {
            Console.WriteLine($"A meia {meia.Sku} não estava no carrinho para ser removida.");
        }
    }

    public decimal CalcularTotal()
    {   
        decimal total = 0;
        foreach(Meia meia in _itensNoCarrinho)
        {
            total += meia.Preco;
        }
        return total;
    }
    
    public IReadOnlyList<Meia> Itens => _itensNoCarrinho.AsReadOnly();

}