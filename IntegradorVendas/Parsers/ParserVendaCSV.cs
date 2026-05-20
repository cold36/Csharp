namespace IntegradorVendas.Parsers;
using IntegradorVendas.Models;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Globalization; 

public class ParserVendaCSV : IParserVenda
{
    public string Extensao => ".csv"; 

    public VendaConsolidada Parse(string caminhoArquivo)
    {
        var arquivo = File.ReadAllLines(caminhoArquivo);
        string[] colunas = arquivo[1].Split(',');

        VendaConsolidada venda = new VendaConsolidada
        {
            IdVenda = colunas[0],
            ClienteNome = colunas[1],
            Documento = colunas[2],
            MetodoPagamento = colunas[6],
            CanalVenda = "App",
            
            Itens = new List<ItemConsolidado> 
            {
                new ItemConsolidado
                {
                    NomeProduto = colunas[3],
                    PrecoUnitario = decimal.Parse(colunas[4], CultureInfo.InvariantCulture), 
                    Quantidade = int.Parse(colunas[5])
                }
            }
        };

        venda.ValorTotal = venda.Itens.Sum(i => i.ValorTotalItem);

        return venda;
    }
}