namespace IntegradorVendas.Models;
using System.Collections.Generic;
public class VendaConsolidada
{
    public string IdVenda {get;set;} = string.Empty;
    public string ClienteNome {get;set;} = string.Empty;
    public string Documento {get;set;} = string.Empty;
    public string MetodoPagamento {get;set;} = string.Empty;
    public decimal ValorTotal {get;set;}
    public string CanalVenda {get;set;} = string.Empty;
    public List<ItemConsolidado> Itens {get;set;} = new();
}

public class ItemConsolidado
{
    public string NomeProduto {get;set;} = string.Empty;
    public decimal PrecoUnitario {get;set;}
    public int Quantidade {get;set;}
    public decimal ValorTotalItem => PrecoUnitario * Quantidade;
}