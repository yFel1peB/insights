using MediatR;
using System.Text.Unicode;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetVariablesCommandHandler : IRequestHandler<GetVariablesCommand, ResultViewModel>
    {


     public async Task<ResultViewModel> Handle(GetVariablesCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var filePath = @"C:\temp\log_variables.json";
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);


                var logEntry = new
                {
                    Timestamp = DateTime.UtcNow,
                    Variables = request.Variables
                };






                var json = JsonSerializer.Serialize(logEntry, new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping});
                
                // arquivo existente
                await File.AppendAllTextAsync(filePath, json + Environment.NewLine + "---" + Environment.NewLine, cancellationToken);

                Console.WriteLine($"Variáveis salvas em {filePath}");

                return ResultViewModel<string>.Sucess($"Variáveis salvas em {filePath}");
            }
            catch (Exception ex)
            {
                return ResultViewModel.Error($"Erro ao salvar variáveis: {ex.Message}", 500);
            }
         
        }
 
        
    }
}