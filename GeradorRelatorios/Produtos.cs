using System;
using System.Collections.Generic;
using System.Linq;
namespace GeradorRelatorios;
public class ItemVenda
{
    public string NomeProduto { get; set; }
    public string Categoria { get; protected set; } = string.Empty;
    public DateTime DataValidade { get; private set; }
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }

    public ItemVenda(string nome, DateTime validade, decimal preco, int estoque)
    {
        NomeProduto = nome;
        DataValidade = validade;
        Preco = preco;
        QuantidadeEstoque = estoque;
    }
}

public class Doces : ItemVenda
{
    public Doces(string nome, DateTime validade, decimal preco, int estoque) : base(nome, validade, preco, estoque)
    {
        Categoria = "Doces";
    }
}

public class Bebidas : ItemVenda
{
    public Bebidas(string nome, DateTime validade, decimal preco, int estoque) : base(nome, validade, preco, estoque)
    {
        Categoria = "Bebidas";
    }
}

public class Carne : ItemVenda
{
    public Carne(string nome, DateTime validade, decimal preco, int estoque) : base(nome, validade, preco, estoque)
    {
        Categoria = "Carne";
    }
}