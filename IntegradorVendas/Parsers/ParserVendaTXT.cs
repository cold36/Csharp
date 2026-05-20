namespace IntegradorVendas.Parsers;
using IntegradorVendas.Models;
using System.IO;
using System.Linq;
using System.Globalization;

public class ParserVendaTXT : IParserVenda
{
    public string Extensao => ".txt";

    public VendaConsolidada Parse(string caminhoArquivo)
    {
        var arquivo = File.ReadAllLines(caminhoArquivo);
        // Fatiamos cada linha do arquivo separadamente
        string[] dadosVenda = arquivo[0].Split('|');
        string[] dadosItem = arquivo[1].Split('|');
        string[] dadosPagamento = arquivo[2].Split('|');

        VendaConsolidada venda = new VendaConsolidada
        {
            IdVenda = dadosVenda[1],
            ClienteNome = dadosVenda[2],
            Documento = dadosVenda[3],
            MetodoPagamento = dadosPagamento[1],
            CanalVenda = "Parceiro",
            
            Itens = new List<ItemConsolidado> 
            {
                new ItemConsolidado
                {
                    NomeProduto = dadosItem[1],
                    PrecoUnitario = decimal.Parse(dadosItem[2], CultureInfo.InvariantCulture), 
                    Quantidade = int.Parse(dadosItem[3])
                }
            }
        };

        venda.ValorTotal = venda.Itens.Sum(i => i.ValorTotalItem);

        return venda;
    }
}