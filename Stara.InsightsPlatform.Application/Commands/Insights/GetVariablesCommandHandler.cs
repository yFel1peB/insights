using MediatR;
using System.Text.Encodings.Web;
using System.Text.Json;
using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Commands.Insights
{
    public class GetVariablesCommandHandler : IRequestHandler<GetVariablesCommand, ResultViewModel>
    {
        public async Task<ResultViewModel> Handle(GetVariablesCommand request, CancellationToken cancellationToken)
        {
            // Caminho do arquivo de logs
            var filePath = @"C:\temp\log_variables.json";
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            // Objeto que será serializado em JSON
            var logEntry = new
            {
                Timestamp = DateTime.UtcNow,
                Errors = request.Errors,
                Maquina = request.Maquina,
                Pergunta = request.Pergunta
            };

            // Serialização formatada (bonitinha, com acentuação preservada)
            var json = JsonSerializer.Serialize(
                logEntry,
                new JsonSerializerOptions
                {
                    WriteIndented = true, // deixa com quebras e indentação
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // evita \u00XX em caracteres acentuados
                }
            );

            // Adiciona separador visual entre logs (igual formato Python)
            var linha = $"---{Environment.NewLine}{json}{Environment.NewLine}";

            // Escreve de forma assíncrona com suporte a cancelamento
            await File.AppendAllTextAsync(filePath, linha, cancellationToken);

            Console.WriteLine($"[GetVariablesCommandHandler] Log salvo em: {filePath}");

            // Retorna o resultado da operação
            return ResultViewModel<string>.Sucess($"Variáveis salvas em {filePath}");
        }
    }
}
