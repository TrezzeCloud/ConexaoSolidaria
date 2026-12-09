namespace ConexaoSolidaria.Donations.Worker;

/// <summary>
/// Host de processamento; o consumo real de eventos será implementado na etapa de mensageria.
/// </summary>
public sealed class DonationWorker(ILogger<DonationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Donations Worker iniciado (sem consumidor de eventos nesta etapa).");
        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Encerramento normal.
        }
    }
}
