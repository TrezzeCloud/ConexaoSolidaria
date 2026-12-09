using ConexaoSolidaria.Donations.Worker;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddHostedService<DonationWorker>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    Service = "ConexaoSolidaria.Donations.Worker",
    Message = "Fundação técnica — consumo de RabbitMQ será implementado na etapa de mensageria"
}));
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
