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

        var payload = new
        {
            StartDate = startDate,
            EndDate = endDate,
            Errors = errors
           
            
        };

        // { changed code } — salvar apenas os errors no arquivo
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