using System;
using System.Collections.Generic;
using System.Linq;
using GeradorRelatorios;

// 1. Criando o estoque do mercado
List<ItemVenda> estoque = new List<ItemVenda>
{
    new Doces("Chocolate", new DateTime(2026, 12, 10), 5.50m, 100),
    new Carne("Alcatra", new DateTime(2026, 05, 20), 45.00m, 15),
    new Bebidas("Refrigerante", new DateTime(2027, 01, 01), 8.00m, 200),
    new Carne("Patinho", new DateTime(2026, 05, 18), 32.00m, 5) // Estoque baixo
};

Gerador gerador = new Gerador();

// --- RELATÓRIO 1: TUDO EM TXT ---
Console.WriteLine("Gerando relatório completo...");
IFormatadorRelatorio txt = new FormatadorTXT();
gerador.Exportar(estoque, txt);

// --- RELATÓRIO 2: SÓ CARNES EM JSON (FILTRO LINQ) ---
Console.WriteLine("\nGerando relatório de carnes...");
IFormatadorRelatorio json = new FormatadorJSON();

var soCarnes = estoque.Where(i => i.Categoria == "Carne").ToList();
gerador.Exportar(soCarnes, json);

Console.WriteLine("\nVerifique sua pasta! Os arquivos devem estar lá.");