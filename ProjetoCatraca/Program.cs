using System;
using System.Collections.Generic; // Obrigatório para usar List
using System.Linq;                // Obrigatório para os superpoderes do LINQ

using SistemaCatraca;

Console.WriteLine("=== SISTEMA DE CONTROLE DE FROTA (COM LINQ) ===");

// 1. Criando a Lista Dinâmica (O T pode ser a classe Mãe, assim ela aceita qualquer filho!)
List<Transporte> frota = new List<Transporte>();

// 2. Adicionando veículos à frota
frota.Add(new Metro("Linha 1 - Azul", 500, 101));
frota.Add(new Metro("Linha 3 - Vermelha", 800, 102));
frota.Add(new Onibus("Cidade Tiradentes - Term. Pq. Dom Pedro II", 121, 201));
frota.Add(new Onibus("Term. Santo Amaro - Bandeira", 90, 202));

List<Bilhete> bilhetes = new List<Bilhete>();
bilhetes.Add(new BilheteUnicoEstudante(10.00m, 12345));
bilhetes.Add(new BilheteUnicoComum(20.00m, 67890));
bilhetes.Add(new BilheteUnicoEstudante(5.00m, 54321));
bilhetes.Add(new BilheteUnicoComum(15.00m, 98765));
bilhetes.Add(new BilheteUnicoIdoso(0m, 11223));

// Simulando um embarque rápido no ônibus da Tiradentes (índice 2)
frota[0].embarcar(bilhetes[0]); // Estudante
frota[1].embarcar(bilhetes[1]); // Comum
frota[2].embarcar(bilhetes[2]); // Estudante
System.Console.WriteLine("\nTentando passar o bilhete para um amigo(a)");
frota[2].embarcar(bilhetes[2]);
frota[3].embarcar(bilhetes[3]); // Comum

Console.WriteLine("\n Passando o bilhete de idoso(a)");
frota[3].embarcar(bilhetes[4]); // Idoso

Console.WriteLine("\n--- RELATÓRIOS DA FROTA (USANDO LINQ) ---\n");

int totalOnibus = frota.OfType<Onibus>().Count();
Console.WriteLine($"Total de linhas de ônibus operando: {totalOnibus}");

int totalEstudantes = bilhetes.OfType<BilheteUnicoEstudante>().Count();
Console.WriteLine($"Total de bilhetes de estudante emitidos: {totalEstudantes}");

var veiculosComEspaco = frota.Where(v => (v.CapacidadeMaxima - v.PassageirosAtuais) >= 100).ToList();

var bilhetesComSaldoBaixo = bilhetes.Where(b => b.Saldo < 5.00m).ToList();

Console.WriteLine("\nVeículos prontos para receber multidões:");
foreach (var veiculo in veiculosComEspaco)
{
    Console.WriteLine($"- {veiculo.NomeLinha} (Vagas: {veiculo.CapacidadeMaxima - veiculo.PassageirosAtuais})");
}

var veiculoMaisLotado = frota.OrderByDescending(v => (double)v.PassageirosAtuais / v.CapacidadeMaxima).First();

Console.WriteLine($"\nVeículo com maior taxa de ocupação agora: {veiculoMaisLotado.NomeLinha}");

//ver quantos estudantes com bilhete unico com group by
var estudantesPorTipo = bilhetes.OfType<BilheteUnicoEstudante>()
    .GroupBy(b => b.Tipo)
    .Select(g => new { Tipo = g.Key, Quantidade = g.Count() })
    .ToList();
Console.WriteLine("\nQuantidade de bilhetes de estudante por tipo:");
foreach (var grupo in estudantesPorTipo)
{
    Console.WriteLine($"- {grupo.Tipo}: {grupo.Quantidade}");
}
