using System;
using System.Text.Json;
namespace GeradorRelatorios;
public interface IFormatadorRelatorio
{
    string Formatar(List<ItemVenda> itens);

    string TipoArquivo { get; }
}

public class FormatadorTXT : IFormatadorRelatorio
{
    public string TipoArquivo => "txt";
    public string Formatar(List<ItemVenda> itens)
    {   
        string conteudo = "";
        conteudo += "RELATORIO MERCADO\n";
        conteudo += "=================\n";
        foreach (var item in itens)
        {
            conteudo += $"{item.Categoria}| {item.NomeProduto} | {item.QuantidadeEstoque} unidades | valor em estoque: R$ {item.Preco * item.QuantidadeEstoque:F2}\n";
        }
        conteudo += $"Valor total do estoque: R$ {itens.Sum(i => i.Preco * i.QuantidadeEstoque):F2}\n";
        return conteudo;
    }
}

public class FormatadorJSON : IFormatadorRelatorio
{
    public string TipoArquivo => "json";
    public string Formatar(List<ItemVenda> itens)
    {
        var opcoes = new JsonSerializerOptions { WriteIndented = true };
        var dadosRelatorio = new
        {
            DataGeracao = DateTime.Now,
            TotalGeralEstoque = itens.Sum(i => i.Preco * i.QuantidadeEstoque),
            Produto = itens
        };
        return JsonSerializer.Serialize(dadosRelatorio, opcoes);
    }
}
