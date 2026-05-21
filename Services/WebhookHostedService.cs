using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using webhookBug.Models;
using webhookBug.Queue;

namespace webhookBug.Services;

public class WebhookHostedService : BackgroundService
{
    private readonly MessageQueue _queue;
    private readonly ILogger<WebhookHostedService> _logger;

    public WebhookHostedService(MessageQueue queue, ILogger<WebhookHostedService> logger)
    {
        _queue = queue;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("WebhookHostedService iniciado");

        while (!stoppingToken.IsCancellationRequested)
        {
            var batch = _queue.DequeueBatch(50);

            if (batch.Any())
            {
                _logger.LogInformation("Procesando {Count} contratos", batch.Count);

                await Task.WhenAll(
                    EnviarAlErp(batch),
                    EnviarAlCrm(batch)
                );

                _logger.LogInformation("Lote procesado. Pendientes: {Count}", _queue.Count);
            }
            else
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
    }

    private async Task EnviarAlErp(List<JsonModelo> batch)
    {
        // Aquí iría la lógica real de envío a la base de datos o servicio ERP. Por ahora, solo simulamos con un delay.
        //await context.ContractRecords.AddRangeAsync(batch);
        //await context.SaveChangesAsync();
        await Task.Delay(100);
        foreach (var c in batch)
            _logger.LogInformation("ERP: {Vin} | {Placa} | {Orden}", c.Vin, c.Placa, c.Orden);
    }

    private async Task EnviarAlCrm(List<JsonModelo> batch)
    {
        await Task.Delay(100);
        foreach (var c in batch)
            _logger.LogInformation("CRM: {Nombre} {Apellidos} | {Correo}", c.Nombre, c.Apellidos, c.Correo);
    }
}