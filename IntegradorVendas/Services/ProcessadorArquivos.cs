namespace IntegradorVendas.Services;
using IntegradorVendas.Parsers;
using IntegradorVendas.Models;
using System.IO;
using System.Collections.Generic;
using System.Linq;
public class ProcessadorArquivos
{
    private readonly  List<IParserVenda> parsers;

    public ProcessadorArquivos(List<IParserVenda> parsers)
    {
        this.parsers = parsers;
    }

    public void ProcessarPasta(string caminhoPasta)
    {   
        string[] arquivos = Directory.GetFiles(caminhoPasta);
        Console.WriteLine($"Arquivos encontrados: {arquivos.Length}");
        foreach (string arquivo in arquivos)
        {
            string extensao = Path.GetExtension(arquivo);
            IParserVenda? parserCorreto = parsers.FirstOrDefault(p => p.Extensao == extensao);
            if (parserCorreto != null)
            {
                VendaConsolidada venda = parserCorreto.Parse(arquivo);
                Console.WriteLine($"Venda processada: {venda}");
            }
            else
            {
                    Console.WriteLine($"Nenhum parser encontrado para o arquivo: {arquivo}");
            }
        }
    }
}