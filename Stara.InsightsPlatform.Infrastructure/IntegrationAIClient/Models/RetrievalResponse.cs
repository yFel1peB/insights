using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Stara.InsightsPlatform.Infrastructure.GeminiAIClient.Models;

namespace Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models
{
    public class RetrievalResponse
    {
    
        [JsonPropertyName("contexto_recuperado")]
        public List<RetrievalContextItem> ContextoRecuperado {get; set; }
    }
}