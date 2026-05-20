namespace IntegradorVendas.Models;
using System.Collections.Generic;

using System.Text.Json.Serialization;

public class ItemVendaJSON
{
    [JsonPropertyName("produto")]
    public string Produto { get; set; } = string.Empty;

    [JsonPropertyName("preco_unitario")]
    public decimal PrecoUnitario { get; set; }

    [JsonPropertyName("quantidade")]
    public int Quantidade { get; set; }
}