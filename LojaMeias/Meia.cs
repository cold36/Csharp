using System;
using System.Collections.Generic;
namespace LojaMeias;
public class Meia
{
    public string Sku {get; private set;}
    public string Marca{get; init;}
    public string Tamanho{get; init;}
    public decimal Preco{get; protected set;}
    public string TipoMeia{get; init;}
    public string Cor{get; init;}
    public string Material{get; init;}

    public Meia(string sku,string marca, string tamanho, decimal preco, string tipoMeia, string cor, string material)
    {
        Sku = sku;
        Marca = marca;
        Tamanho = tamanho;
        Preco = preco;
        TipoMeia = tipoMeia;
        Cor = cor;
        Material = material;
    }

}