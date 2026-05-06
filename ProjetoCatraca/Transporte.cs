namespace SistemaCatraca;
public abstract class Transporte
{
    public string NomeLinha {get; protected set;}
    public int CapacidadeMaxima {get; protected set;}
    public int PassageirosAtuais {get; private set;}
    public int NumeroVeiculo {get; protected set;}

    public Transporte(string nomeLinha, int capacidadeMaxima, int numeroVeiculo)
    {
        NomeLinha = nomeLinha;
        CapacidadeMaxima = capacidadeMaxima;
        PassageirosAtuais = 0;
        NumeroVeiculo = numeroVeiculo;
    }

    public void embarcar(Bilhete bilhete)
    {
        if (PassageirosAtuais + 1 <= CapacidadeMaxima)
        {
            if(bilhete.PassarBilhete(this.NumeroVeiculo))
            {
                PassageirosAtuais += 1;
                Console.WriteLine($"Passageiro embarcou na linha {NomeLinha} usando o cartão {bilhete.NumeroCartao}. Total atual: {PassageirosAtuais}");
            }
        }
        else
        {
            Console.WriteLine($"Não é possivel embarcar. Capacidade máxima excedida.");
        }
    }

    public void desembarcar(int quantidade)
    {
        if (PassageirosAtuais - quantidade >= 0)
        {
            PassageirosAtuais -= quantidade;
            Console.WriteLine($"{quantidade} passageiros desembarcaram na linha {NomeLinha}. Total atual: {PassageirosAtuais}");
        }
        else
        {
            Console.WriteLine($"Não é possível desembarcar {quantidade} passageiros na linha {NomeLinha}. Passageiros atuais insuficientes.");
        }
    }

    public virtual void AnunciarChegada()
    {
        Console.WriteLine($"O transporte da linha {NomeLinha} chegou ao destino com {CapacidadeMaxima - PassageirosAtuais} vagas disponíveis.");
    }
}
public class Metro : Transporte
{
    public Metro(string nomeLinha, int capacidadeMaxima, int numeroVeiculo) : base(nomeLinha, capacidadeMaxima, numeroVeiculo)
    {
    }

    public override void AnunciarChegada()
    {
        Console.WriteLine($"[SOM DE SINO] O metrô da linha {NomeLinha} chegou ao destino. Passageiros a bordo: {PassageirosAtuais}");
    }
}

public class Onibus : Transporte
{
    public Onibus(string nomeLinha, int capacidadeMaxima, int numeroVeiculo) : base(nomeLinha, capacidadeMaxima, numeroVeiculo)
    {
    }

    public override void AnunciarChegada()
    {
        Console.WriteLine($"[SOM DE BUZINA] O ônibus da linha {NomeLinha} chegou ao destino. Passageiros a bordo: {PassageirosAtuais}");
    }
}