using LeituraEventos.Business.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

public class LeituraEventosService : BackgroundService
{
  private readonly ILeituraEventoBusiness _leituraEventoBusiness;
  private readonly IConfiguration _configuration;
  private readonly ILogger<LeituraEventosService> _logger;

  public LeituraEventosService(
      ILeituraEventoBusiness leituraEventoBusiness,
      IConfiguration configuration,
      ILogger<LeituraEventosService> logger)
  {
    _leituraEventoBusiness = leituraEventoBusiness;
    _configuration = configuration;
    _logger = logger;
  }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    int intervalo = _configuration.GetValue<int>("IntervaloMinutos");
    TimeSpan delay = TimeSpan.FromMinutes(intervalo);

    while (!stoppingToken.IsCancellationRequested)
    {
      try
      {
        _logger.LogInformation("Executando leitura de eventos às {time}", DateTime.Now);
        _leituraEventoBusiness.Execute();
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Erro ao executar leitura de eventos.");
      }

      await Task.Delay(delay, stoppingToken);
    }
  }
}
