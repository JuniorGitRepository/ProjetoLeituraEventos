using LeituraEventos.Business;
using LeituraEventos.Business.Interfaces;
using LeituraEventos.Data;
using LeituraEventos.Data.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
      config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
      // Configurações
      IConfiguration configuration = context.Configuration;
      services.AddSingleton<IConfiguration>(configuration);

      // Injeção de dependências
      services.AddSingleton<IConfiguration>(configuration);
      services.AddScoped<ILeituraEventoData, LeituraEventoData>();
      services.AddScoped<ILeituraEventoBusiness, LeituraEventoBusiness>();

      // Hosted Service
      services.AddHostedService<LeituraEventosService>();
    })
    .Build();

await host.RunAsync();
