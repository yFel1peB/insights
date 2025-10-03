namespace Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models
{
    public class GeminiPromptRequest
    {
        public string Model { get; set; } = "gemini-2.0-flash";
        public string Prompt { get; set; } = string.Empty;
        public string? Context { get; set; }
    }
}