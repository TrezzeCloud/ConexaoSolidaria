var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    Service = "ConexaoSolidaria.Api",
    Message = "Fundação técnica do Hackathon — endpoints de negócio ainda não implementados"
}));
app.MapHealthChecks("/health");

app.Run();

// Permite futuramente utilizar WebApplicationFactory nos testes de integração.
public partial class Program { }
