using System;
using System.Collections.Generic;
using System.Linq;
namespace LojaJogos;

public class Usuario
{
    public int Id {get; private set;}
    public string NomeUsuario {get; private set;}
    public decimal Saldo {get; private set;}
    public List<Produto> Biblioteca {get; private set;}
    public Dictionary<int, double> HorasJogadas {get; private set;}

    public Usuario(int id, string nomeUsuario, decimal saldo)
    {
        Id = id;
        NomeUsuario = nomeUsuario;
        Saldo = saldo;
        Biblioteca = new List<Produto>();
        HorasJogadas = new Dictionary<int, double>();
    }

    public bool ComprarProduto(Produto produto)
    {
        if (Saldo < produto.Preco)
        {
            Console.WriteLine($"Saldo insuficiente para comprar '{produto.Nome}'. Preço: R${produto.Preco}, Saldo atual: R${Saldo}");
            return false;
        }

        if(Biblioteca.Any(p => p.Id == produto.Id))
        {
            Console.WriteLine($"Produto '{produto.Nome}' já está na biblioteca do usuário '{NomeUsuario}'.");
            return false;
        }
        if(produto is Expansao expansao && !Biblioteca.Any(p => p.Id == expansao.IDVinculado))
        {
            Console.WriteLine($"Para comprar a expansão '{produto.Nome}', é necessário possuir o jogo base vinculado (ID: {expansao.IDVinculado}).");
            return false;
        }

        if(produto is TrilhaSonora trilha && !Biblioteca.Any(p => p.Id == trilha.IDVinculado))
        {
            Console.WriteLine($"Para comprar a trilha sonora '{produto.Nome}', é necessário possuir o jogo base vinculado (ID: {trilha.IDVinculado}).");
            return false;
        }

        Saldo -= produto.Preco;
        Biblioteca.Add(produto);
        Console.WriteLine($"Produto '{produto.Nome}' comprado com sucesso por R${produto.Preco}. Saldo restante: R${Saldo}");
        return true;
        
    }
}