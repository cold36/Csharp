using System;
using System.Collections.Generic;
using System.Linq;

using LojaJogos;


List<Produto> vitrine = new List<Produto>
{
    new JogoBase(1, "Milk inside a bag of milk inside a bag of milk", 9.90m, 4.5, "Visual Novel", 15000),
    new JogoBase(2, "Milk outside a bag of milk outside a bag of milk", 19.90m, 4.0, "Visual Novel", 20000),
    new TrilhaSonora(3, "Milk inside a bag of milk inside a bag of milk OST", 4.90m, 4.8, 1, "Trilha sonora do jogo 'Milk inside a bag of milk inside a bag of milk'",10000,25),
    new TrilhaSonora(4, "Milk outside a bag of milk outside a bag of milk OST", 4.90m, 4.8, 2, "Trilha sonora do jogo 'Milk outside a bag of milk outside a bag of milk'",10000,25),
    new JogoBase(5, "Grand theft auto IV", 79.90m, 4.7, "Ação/Aventura", 35000),
    new Expansao(6, "The lost and damned", 29.90m, 4.3, 5, "Expansão do jogo 'Grand theft auto IV' que adiciona uma nova história focada na gangue dos motociclistas Lost MC."),
    new Expansao(7, "The ballad of gay tony", 29.90m, 4.4, 5, "Expansão do jogo 'Grand theft auto IV' que adiciona uma nova história focada no personagem Tony Prince, um empresário do ramo de casas noturnas em Liberty City."),
};

List<Usuario> usuarios = new List<Usuario>
{
    new Usuario(1, "Alice", 100.00m),
    new Usuario(2, "Bob", 500.00m),
    new Usuario(3, "Charlie", 150.00m)
};

//testes
usuarios[0].ComprarProduto(vitrine[0]); // Compra do jogo "Milk inside a bag of milk inside a bag of milk"
usuarios[0].ComprarProduto(vitrine[2]); // Compra da trilha sonora do jogo "Milk inside a bag of milk inside a bag of milk"
usuarios[1].ComprarProduto(vitrine[5]); // Tentativa de compra da expansão "The lost and damned" sem possuir o jogo base
usuarios[1].ComprarProduto(vitrine[4]); // Compra do jogo "Grand theft auto IV"
usuarios[1].ComprarProduto(vitrine[5]); // Compra da expansão "The lost and damned" após possuir o jogo base
usuarios[1].ComprarProduto(vitrine[6]); // Compra da expansão "The ballad of gay tony" após possuir o jogo base
usuarios[2].ComprarProduto(vitrine[1]); // Compra do jogo "Milk outside a bag of milk outside a bag of milk"
usuarios[2].ComprarProduto(vitrine[3]); // Compra da trilha sonora do jogo "Milk outside a bag of milk outside a bag of milk"

foreach (var usuario in usuarios)
{
    Console.WriteLine($"\nBiblioteca do usuário '{usuario.NomeUsuario}':");
    foreach (var produto in usuario.Biblioteca)
    {
        Console.WriteLine($"- {produto.Nome} (R${produto.Preco})");
    }
    //mostrando a soma de valor da biblioteca do usuário
    Console.WriteLine($"  Valor total: R${usuario.Biblioteca.Sum(p => p.Preco)}");
}

foreach (var produto in vitrine)
{
    Console.WriteLine($"\nDetalhes do produto '{produto.Nome}':");
    produto.ExibirDetalhes();
}

//mostrando a soma total de dinheiro gasto por cada usuário
foreach (var usuario in usuarios)
{
    decimal totalGasto = usuario.Biblioteca.Sum(p => p.Preco);
    Console.WriteLine($"\nTotal gasto pelo usuário '{usuario.NomeUsuario}': R${totalGasto}");
}

//mostrando o valor em produtos na loja
decimal valorTotalVitrine = vitrine.Sum(p => p.Preco);
Console.WriteLine($"\nValor total dos produtos na vitrine: R${valorTotalVitrine}");