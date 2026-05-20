var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
string arquivo = "linhas.json";

app.MapGet("/linhas", () => {
    var linhas = GerenciadorArquivos.LerArquivo(arquivo);
    return Results.Ok(linhas);
});

app.MapPost("/linhas",(Linha novaLinha) =>{
    
});

app.MapGet("/", () => "Hello World!");

app.Run();
