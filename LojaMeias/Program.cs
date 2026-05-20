using System;
using LojaMeias;
Console.WriteLine("=== INICIANDO O SISTEMA DA LOJA DE MEIAS ===\n");

// 1. Criando o nosso galpão de estoque
Estoque meuEstoque = new Estoque();

// 2. Criando o cadastro de algumas meias na memória
Meia meiaNike = new Meia("NK-BR-39", "Nike", "39-43", 49.90m, "Esportiva", "Branca", "Algodão");
Meia meiaAdidas = new Meia("AD-PT-35", "Adidas", "35-38", 35.50m, "Casual", "Preta", "Sintético");
Meia meiaLupo = new Meia("LP-AZ-40", "Lupo", "40-44", 25.00m, "Social", "Azul", "Lã");

// 3. Chegou o caminhão da fábrica! Vamos adicionar ao estoque
Console.WriteLine("--- ADICIONANDO AO ESTOQUE ---");
meuEstoque.AdcionarEstoque(meiaNike, 50); // Adicionando 50 pares da Nike
meuEstoque.AdcionarEstoque(meiaAdidas, 10); // Adicionando 10 pares da Adidas
// Nota: Não vamos adicionar a Lupo de propósito para testar o erro
Console.WriteLine("Estoque abastecido com sucesso!\n");


// 4. Simulando o cliente comprando
Console.WriteLine("--- TESTE 1: VENDA BEM SUCEDIDA ---");
// Cliente quer comprar 5 pares da Nike (Temos 50)
meuEstoque.RemoverEstoque(meiaNike, 5); 


Console.WriteLine("\n--- TESTE 2: ESTOQUE INSUFICIENTE ---");
// Cliente quer comprar 15 pares da Adidas (Temos só 10)
meuEstoque.RemoverEstoque(meiaAdidas, 15);


Console.WriteLine("\n--- TESTE 3: MEIA INEXISTENTE ---");
// Cliente tenta comprar a Lupo, mas ela não está no galpão
meuEstoque.RemoverEstoque(meiaLupo, 2);

Console.WriteLine("\n=== FIM DO TESTE ===");