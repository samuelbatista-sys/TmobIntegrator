using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TmobIntegrator.Domain.Interfaces;

public class Worker : BackgroundService
{
    private readonly IEtlService _etl;
    private readonly ILogger<Worker> _logger;

    public Worker(IEtlService etl, ILogger<Worker> logger)
    {
        _etl = etl;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Iniciando ETL TmobIntegrator...");
        await _etl.RunAsync();
        _logger.LogInformation("ETL finalizada.");
    }
}
