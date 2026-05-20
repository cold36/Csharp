using System;
using System.Collections.Generic;
namespace LojaMeias;
public class Estoque
{
    private Dictionary<string,int> _produtos = new Dictionary<string, int>();

    public void AdcionarEstoque(Meia meia, int quantidade)
    {
        if (_produtos.ContainsKey(meia.Sku))
        {
            _produtos[meia.Sku] += quantidade;
        }
        else
        {
            _produtos.Add(meia.Sku, quantidade);
        }
    }

    public bool RemoverEstoque(Meia meia, int quantidade)
    {
        if (!_produtos.ContainsKey(meia.Sku))
        {
            Console.WriteLine($"Meia {meia.Sku} não está disponivel");
            return false;
        }

        if(_produtos[meia.Sku] < quantidade)
        {
            Console.WriteLine($"Meia {meia.Sku} com estoque insuficiente");
            return false;
        }

        _produtos[meia.Sku] -= quantidade;
        Console.WriteLine($"{quantidade} Meia(s) {meia.Sku} retiradas do estoque");
        return true;
    }
}