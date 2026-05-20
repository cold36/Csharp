using System;
using System.Collections.Generic;
using System.IO;
using IntegradorVendas.Models; 
using IntegradorVendas.Parsers;
using IntegradorVendas.Services;

class Program
{
    static void Main(string[] args)
    {
        // 1. Criamos a pasta de entrada se ela não existir
        string caminhoPasta = "vendas_recebidas";
        if (!Directory.Exists(caminhoPasta))
        {
            Directory.CreateDirectory(caminhoPasta);
        }

        // 2. Preparamos a lista de tradutores (Injeção de Dependência)
        var tradutores = new List<IParserVenda>
        {
            new ParserVendaJSON(),
            new ParserVendaCSV(),
            new ParserVendaTXT()
        };

        // 3. Instanciamos o motor passando as ferramentas
        var processador = new ProcessadorArquivos(tradutores);

        Console.WriteLine("==========================================");
        Console.WriteLine("   INICIANDO PROCESSAMENTO DE VENDAS      ");
        Console.WriteLine("==========================================");

        // 4. Executamos o processamento
        processador.ProcessarPasta(caminhoPasta);

        Console.WriteLine("\n==========================================");
        Console.WriteLine("       PROCESSAMENTO CONCLUÍDO            ");
        Console.WriteLine("==========================================");
        
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}