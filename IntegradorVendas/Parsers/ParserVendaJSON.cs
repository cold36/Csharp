namespace IntegradorVendas.Parsers;
using IntegradorVendas.Models;
using System;
using System.Text.Json;
using System.IO;
using System.Linq; // Necessário para converter a lista de itens com LINQ
public class ParserVendaJSON : IParserVenda
{
    // Implementação da propriedade da interface
    public string Extensao => ".json";

    public VendaConsolidada Parse(string caminhoArquivo)
    {
        // 1. Lê o arquivo físico
        string conteudoOriginal = File.ReadAllText(caminhoArquivo);
        
        // 2. Desserializa para o nosso modelo espelho do JSON
        VendaJSON? dadosJson = JsonSerializer.Deserialize<VendaJSON>(conteudoOriginal);

        // Validação de segurança: se o arquivo estiver vazio ou corrompido, gera uma exceção explicativa
        if (dadosJson == null)
        {
            throw new Exception($"Não foi possível processar o arquivo JSON: {caminhoArquivo}");
        }

        // 3. Mapeia (traduz) os dados específicos para o modelo unificado da empresa (VendaConsolidada)
        VendaConsolidada vendaUnificada = new VendaConsolidada
        {
            IdVenda = dadosJson.IdTransacao,
            ClienteNome = dadosJson.ClienteNome,
            Documento = dadosJson.Documento,
            MetodoPagamento = dadosJson.MetodoPagamento,
            CanalVenda = "Site", // Definimos a origem de forma fixa para identificar este canal
            
            // Usamos LINQ (.Select) para converter a lista de itens do formato JSON para o formato Consolidado
            Itens = dadosJson.Itens.Select(item => new ItemConsolidado
            {
                NomeProduto = item.Produto,
                PrecoUnitario = item.PrecoUnitario,
                Quantidade = item.Quantidade
            }).ToList()
        };

        // 4. Calcula o Valor Total Geral somando o valor de cada item da lista consolidada
        vendaUnificada.ValorTotal = vendaUnificada.Itens.Sum(item => item.ValorTotalItem);

        return vendaUnificada;
    }
}