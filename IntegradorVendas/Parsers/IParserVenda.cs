namespace IntegradorVendas.Parsers;
using IntegradorVendas.Models;
public interface IParserVenda
{
    VendaConsolidada Parse(string caminhoArquivo);

    string Extensao { get; }
}