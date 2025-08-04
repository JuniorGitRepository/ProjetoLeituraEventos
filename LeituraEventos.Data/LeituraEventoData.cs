using LeituraEventos.Data.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.Data;

namespace LeituraEventos.Data
{
  public class LeituraEventoData : ILeituraEventoData
  {
    private readonly string _connectionString;

    public LeituraEventoData(IConfiguration configuration)
    {      
      _connectionString = configuration.GetConnectionString("DefaultConnection")
          ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");
    }

    public List<string> Execute(DateTime dataLeitura)
    {
      var eventos = new List<string>();
      try
      {     
        using var sqlConnection = new SqlConnection(_connectionString);
        using (var sqlCommand = new SqlCommand("SP_LER_EVENTO", sqlConnection))
        {

          sqlCommand.CommandType = CommandType.StoredProcedure;
          sqlCommand.Parameters.Add(new SqlParameter("@DATA", SqlDbType.DateTime)
          {
            Value = dataLeitura
          });
          if (sqlConnection.State == ConnectionState.Closed)
          {
            sqlConnection.Open();
          }

          using var sqlDataReader = sqlCommand.ExecuteReader();
          while (sqlDataReader.Read())
          {
            if (!sqlDataReader.IsDBNull("EVENTO"))
            {
              eventos.Add(sqlDataReader.GetString("EVENTO"))  ;
            }
          }
        }

        if (sqlConnection.State == ConnectionState.Open)
        {
          sqlConnection.Close();
        }
      }
      catch (Exception ex)
      {

        throw new Exception($"Erro ao ler a procedure SP_LER_EVENTOS: {ex.Message}");
      }

      var connectionString = ConfigurationManager.AppSettings["ConnectionString"];

      return eventos;
    }
  }
}
