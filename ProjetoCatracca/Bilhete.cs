using System;
namespace SistemaCatraca;
public abstract class Bilhete
{
    public string Tipo{get; private set;}
    public decimal Saldo{get; protected set;}
    public decimal ValorPassagem {get; private set;}
    public int NumeroCartao {get; private set;}
    public Dictionary<int, DateTime> Integracao {get; protected set;}


    public Bilhete(string tipo, decimal valorPassagem, decimal saldo, int numeroCartao)
    {
        Tipo = tipo;
        ValorPassagem = valorPassagem;
        Saldo = saldo;
        NumeroCartao = numeroCartao;
        Integracao = new Dictionary<int, DateTime>();
    }

    public virtual void Recarregar(decimal valor)
    {
        Saldo += valor;
        Console.WriteLine($"Cartão {NumeroCartao} recarregado com R${valor}. Saldo atual: R${Saldo}");
    }
     
    public virtual bool PassarBilhete(int numeroVeiculo)
    {
        if (Saldo >= ValorPassagem)
        {
            Saldo -= ValorPassagem;
            Integracao[numeroVeiculo] = DateTime.Now;
            Console.WriteLine($"Cartão {NumeroCartao} passou na catraca. Saldo restante: R${Saldo}");
            return true;
        }
        else
        {
            Console.WriteLine($"Saldo insuficiente no cartão {NumeroCartao}. Por favor, recarregue para passar na catraca.");
            return false;
        }
    }
}

public class BilheteUnicoEstudante : Bilhete
{
    public BilheteUnicoEstudante(decimal saldo, int numeroCartao) : base("Estudante", 2.50m, saldo, numeroCartao)
    {
    }
    
    public override bool PassarBilhete(int numeroVeiculo)
    {   
        if(!Integracao.ContainsKey(numeroVeiculo))
        {
            return base.PassarBilhete(numeroVeiculo);
        }

        TimeSpan tempoPassado = DateTime.Now - Integracao[numeroVeiculo];
        if(!Integracao.ContainsKey(numeroVeiculo) || tempoPassado.TotalMinutes > 120)
        {
            return base.PassarBilhete(numeroVeiculo);
        }
        else if (tempoPassado.TotalMinutes <= 10)
        {
            Console.WriteLine("Espere para passar o bilhete novamente.");
            return false;
        }
        else
        {
            Console.WriteLine($"Saldo atual {Saldo}");
            return true;
        }
    }

}

public class BilheteUnicoComum : Bilhete
{
    public BilheteUnicoComum(decimal saldo, int numeroCartao) : base("Comum", 4.50m, saldo, numeroCartao)
    {
    }

    public override bool PassarBilhete(int numeroVeiculo)
    {   
        if(!Integracao.ContainsKey(numeroVeiculo))
        {
            return base.PassarBilhete(numeroVeiculo);
        }

        TimeSpan tempoPassado = DateTime.Now - Integracao[numeroVeiculo];
        if(!Integracao.ContainsKey(numeroVeiculo) || tempoPassado.TotalMinutes > 180)
        {
            return base.PassarBilhete(numeroVeiculo);
        }
        else
        {
            Console.WriteLine($"Saldo atual {Saldo}");
            return true;
        }
    }

}

public class BilheteUnicoIdoso : Bilhete
{
    public BilheteUnicoIdoso(decimal saldo, int numeroCartao) : base("Idoso", 0, saldo, numeroCartao)
    {
    }

    public override void Recarregar(decimal valor)
    {
        Console.WriteLine($"Cartão {NumeroCartao} do tipo Idoso não pode ser recarregado.");
    }
}