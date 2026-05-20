using System.IO;
using System.Text.Json;
public class GerenciadorArquivos
{
    public static List<Linha> LerArquivo(string caminho)
    {   string arquivo;
        if (File.Exists(caminho))
        {
            arquivo = File.ReadAllText(caminho);
            return JsonSerializer.Deserialize<List<Linha>>(arquivo);
        }
        return new List<Linha>();
    }
    public static void SalvarArquivo(List<Linha> linhas, string caminho)
    {
        var opcoes = new JsonSerializerOptions { WriteIndented = true};

        var texto = JsonSerializer.Serialize(linhas,options: opcoes);

        File.WriteAllText(caminho,texto);    
    }
}