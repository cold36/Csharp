using System;

namespace LojaJogos;

public abstract class Produto
{
    public int Id {get; private set;}
    public string Nome {get; private set;}
    public decimal Preco {get; private set;}
    public double Avaliacao {get; private set;}

    public Produto(int id, string nome, decimal preco, double avaliacao)
    {
        Id = id;
        Nome = nome;
        Preco = preco;
        Avaliacao = avaliacao;
    }

    public virtual void ExibirDetalhes()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Preço: R${Preco}");
        Console.WriteLine($"Avaliação: {Avaliacao} estrelas");
    }

}

public class JogoBase : Produto
{
    public string Genero {get; private set;}
    public long TamanhoEmMB {get; private set;}

    public JogoBase(int id, string nome, decimal preco, double avaliacao, string genero, long tamanhoEmMB) : base(id, nome, preco, avaliacao)
    {
        Genero = genero;
        TamanhoEmMB = tamanhoEmMB;
    }

    public override void ExibirDetalhes()
    {
        base.ExibirDetalhes();
        Console.WriteLine($"Gênero: {Genero}");
        Console.WriteLine($"Tamanho: {TamanhoEmMB} MB");
    }

}

public class Expansao : Produto
{
    public int IDVinculado {get; private set;}
    public string ConteudoAdicional {get; private set;}

    public Expansao(int id, string nome, decimal preco, double avaliacao, int idVinculado, string conteudoAdicional) : base(id, nome, preco, avaliacao)
    {
        IDVinculado = idVinculado;
        ConteudoAdicional = conteudoAdicional;
    }
}

public class TrilhaSonora : Produto
{
    public int IDVinculado {get; private set;}
    public string Compositor {get; private set;}
    public int DuracaoEmMinutos {get; private set;}
    public int QuantidadeFaixas {get; private set;}

    public TrilhaSonora(int id, string nome, decimal preco, double avaliacao, int idVinculado, string compositor, int duracaoEmMinutos, int quantidadeFaixas) : base(id, nome, preco, avaliacao)
    {
        IDVinculado = idVinculado;
        Compositor = compositor;
        DuracaoEmMinutos = duracaoEmMinutos;
        QuantidadeFaixas = quantidadeFaixas;
    }
}