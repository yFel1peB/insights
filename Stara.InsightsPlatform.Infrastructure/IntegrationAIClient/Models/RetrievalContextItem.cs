using System.Text.Json.Serialization;

namespace Stara.InsightsPlatform.Infrastructure.GeminiAIClient.Models
{
    public class RetrievalContextItem // Classe pra pegar o Json das outras informações importantes que recebemos junto com a resposta
    {
        [JsonPropertyName("fonte")]  // De onde o texto foi tirado
        public string Fonte { get; set; }

        [JsonPropertyName("conteudo")]  // O texto
        public string Conteudo { get; set; }

        [JsonPropertyName("metadados")] // Página, referência, tipo, etc, etc. É uma listona
        public Dictionary<string, object> Metadados {get; set;}
    }
}