namespace IntegradorVendas.Models;
using System.Text.Json.Serialization;
using System.Collections.Generic;

public class VendaJSON
{
    [JsonPropertyName("id_transacao")]
    public string IdTransacao { get; set; } = string.Empty;

    [JsonPropertyName("cliente_nome")]
    public string ClienteNome { get; set; } = string.Empty;

    [JsonPropertyName("documento")]
    public string Documento { get; set; } = string.Empty;

    [JsonPropertyName("itens")]
    public List<ItemVendaJSON> Itens { get; set; } = new();

    [JsonPropertyName("metodo_pagamento")]
    public string MetodoPagamento { get; set; } = string.Empty;
}
    