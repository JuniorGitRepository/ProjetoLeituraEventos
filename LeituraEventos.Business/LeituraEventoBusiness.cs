using LeituraEventos.Business.Interfaces;
using LeituraEventos.Data.Interfaces;
using Microsoft.Extensions.Configuration;

namespace LeituraEventos.Business
{
  public class LeituraEventoBusiness : ILeituraEventoBusiness
  {
    private readonly ILeituraEventoData _leituraEventoData;

    private readonly IConfiguration _configuration;

    public LeituraEventoBusiness(ILeituraEventoData leituraEventoData, IConfiguration configuration)
    {
      _leituraEventoData = leituraEventoData;
      _configuration = configuration;
    }
    public void Execute()
    {
      var caminhoArquivo = _configuration["CaminhoArquivo"]; 
			var data = DateTime.Now.AddMinutes(-5);
      List<string> eventos = _leituraEventoData.Execute(data);
      if (eventos.Count != 0)
      {
        File.WriteAllLines(caminhoArquivo+$"_{Guid.NewGuid()}.txt", [.. eventos]);
      }
			
    }
  }
}
