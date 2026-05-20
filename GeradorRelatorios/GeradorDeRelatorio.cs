using System;
using System.Collections.Generic;
using System.IO;
namespace GeradorRelatorios;
public class Gerador
{
    public void Exportar(List<ItemVenda> itens, IFormatadorRelatorio formatador)
    {   
        DateTime dataAtual = DateTime.Now;
        string conteudo = formatador.Formatar(itens);
        string nomeArquivo = $"relatorio_mercado{dataAtual:yyyyMMdd_HHmmss}.{formatador.TipoArquivo}";
        File.WriteAllText(nomeArquivo, conteudo);
        Console.WriteLine($"Relatório exportado com sucesso: {nomeArquivo}");
    }
}