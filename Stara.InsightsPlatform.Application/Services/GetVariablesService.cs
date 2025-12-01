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

    public async Task<ResultViewModel<string>> SaveAsyncVariables(string pergunta, string maquina, Dictionary<string, object> errors, string endDate, string startDate)
    {
        var filePath = @"C:\temp\log_variables.json";
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        if (pergunta.Length >= 50)
        {
             return ResultViewModel<string>.Error( "Pergunta deve ter menos de 50 caracteres.", 400);
        }

        var time = DateTime.Now.ToString("HH:mm:ss");

        //ler parametros no arquivo logs
        var payload = new
        {
            StartDate = startDate,
            EndDate = endDate,
            Errors = errors,
            Time = time
            
        };

        var json = JsonSerializer.Serialize(
            payload,
            new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            }
        );

        var linha = $"---{Environment.NewLine}{json}{Environment.NewLine}";

        await File.WriteAllTextAsync(filePath, linha);

        Console.WriteLine($"Errors salvos em {filePath}");

        return ResultViewModel<string>.Sucess(json, "Errors salvos com sucesso");
    }

    }
}