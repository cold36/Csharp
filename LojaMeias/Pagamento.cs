public class Pagamento
{
    public bool Cobrar(decimal valorTotal)
    {
        Console.WriteLine($"Aguardando pagamento...");
        Console.WriteLine($"Total: {valorTotal}");


        Console.ReadKey();
        return true;
    }
}