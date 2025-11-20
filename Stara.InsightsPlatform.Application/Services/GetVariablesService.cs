using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;
using Stara.InsightsPlatform.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Encodings.Web;
using Stara.InsightsPlatform.Application.Commands.Insights;

namespace Stara.InsightsPlatform.Application.Services
{

    public  class GetVariablesService : IGetVariablesService
    {

    public async Task<ResultViewModel<string>> SaveAsyncVariables( string pergunta, DateTime startDate, DateTime endDate, string maquina, Dictionary<string, object> errors) {

        var filePath = @"C:\temp\log_variables.json";
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        var logEntry = new
        {
            Timestamp = DateTime.UtcNow,
            Errors = errors,
            Maquina = maquina,
            Pergunta = pergunta,
            StartDate = startDate,
            EndDate = endDate
        };

        var json = JsonSerializer.Serialize(
            logEntry,
            new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            }
        );

        var linha = $"---{Environment.NewLine}{json}{Environment.NewLine}";

        await File.AppendAllTextAsync(filePath, linha);

        Console.WriteLine($"variaveis salvas em ${filePath}");

        return ResultViewModel<string>.Sucess($"variaveis salvas em ${filePath}");

    }

    }
}