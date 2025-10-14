using Stara.InsightsPlatform.Application.Interfaces;
using Stara.InsightsPlatform.Application.Models.Result;
using Stara.InsightsPlatform.Infrastructure.Cache.Interfaces;
using Stara.InsightsPlatform.Infrastructure.IntegrationAIClient.Models;

namespace Stara.InsightsPlatform.Application.Services
{
    public class InsightsCuttingService : IInsightsCuttingService
    {
        readonly IInsightsCacheRedis _insightsCacheRedis;

        readonly IIntegrationAIService _integrationAIService;
        public InsightsCuttingService(IInsightsCacheRedis insightsCacheRedis, IIntegrationAIService integrationAIService)
        {
            _insightsCacheRedis = insightsCacheRedis;
            _integrationAIService = integrationAIService;
        }

        public async Task<ResultViewModel<string>> BuildPromptInsightService(string station, DateTime startDate, DateTime endDate, string question)
        {
            // Verificar se há dados em cache
            var cachedData = await _insightsCacheRedis.GetCachedInsightAsync(station);

            if (cachedData != null && cachedData.TryGetValue(station, out var cachedValue))
            {
                return ResultViewModel<string>.Sucess(cachedValue.ToString(), "Dados obtidos do cache");
            }

            // Lógica para construir o prompt
            string prompt = $"""
            Você é um assistente técnico especializado em análise de processos industriais e qualidade de dados.  
            Dado um conjunto de métricas de produção e informações de setup, você deve gerar um relatório técnico padronizado com as seguintes seções e formato:

            1. **Semáforo**  
            Indique o status geral do processo:
            - 🟢 Estável  
            - 🟡 Atenção  
            - 🔴 Crítico  
            Baseie-se em métricas como Cp, Cpk, MSE e taxa de outliers.

            2. **KPIs**  
            Liste os indicadores numéricos principais:
            - Média  
            - Desvio  
            - Cp  
            - Cpk  
            - MSE médio  
            - Outliers (valor absoluto e percentual)

            3. **Qualidade de Dados**  
            Liste validações de integridade:
            - Presença de valores nulos  
            - Variáveis fora de faixa  

            4. **📌 Recomendações (LLM)**  
            Inclua os metadados da estação, modelo da peça, operador, turno, etapa de produção e setup técnico (velocidade, avanço, pressão, temperatura).

            5. **🧠 Hipóteses Técnicas (HT1, HT2...)**  
            Gere de 3 a 5 hipóteses lógicas que expliquem o comportamento observado, baseando-se nas métricas e contexto da produção.

            6. **🔧 Recomendações Práticas (R1, R2...)**  
            Sugira ações objetivas e aplicáveis para melhorar o processo, reduzir outliers e otimizar a operação.

            Saída obrigatoriamente no formato textual, sem código, sem explicações adicionais.

            Exemplo de saída esperada:

            Semáforo  
            🟡 Atenção  

            KPIs  
            Média: 72.409  
            Desvio: 3.921  
            Cp: 1.00  
            Cpk: 1.00  
            MSE médio: 15.2226  
            Outliers: 59 (59.0%)  

            Qualidade de Dados  
            ✅ Sem valores nulos.  
            ✅ Todas as variáveis dentro de faixa.  

            📌 Recomendações (LLM)  
            estacao: CNC-10  
            modelo_peca: TQX-900  
            operador: João M.  
            turno: 2  
            etapa_producao: usinagem cabeçote  
            setup:  
            velocidade_rotacao: 1200  
            avance: 0.3  
            pressao: 9.5  
            temperatura: 50  

            🧠 Hipóteses Técnicas  
            HT1: ...  
            HT2: ...  
            HT3: ...  
            HT4: ...  

            🔧 Recomendações Práticas  
            R1: ...  
            R2: ...  
            R3: ...

            Agora gere o relatório para os seguintes dados:
            [COLE AQUI OS SEUS VALORES]

            
            
            .gere insights sobre a {question} sobre a estação(maquina) {station} considerando o período de {startDate:yyyy-MM-dd} a {endDate:yyyy-MM-dd} 
            
            Formato obrigatório:
            - Use o mesmo padrão de espaçamento e emojis do exemplo.
            - Não explique nada fora da estrutura.
            - Não use bullet points nem listas fora das seções definidas.
            - Mantenha a linguagem técnica e concisa.

            """;


            var request = new GeminiPromptRequest
            {
                Prompt = prompt,
                Model = "gemini-2.0-flash",
                Context = null
            }
            ;


            // Enviar o prompt para o serviço de IA
            var resultAI = await _integrationAIService.SendPromptAsync(request);
            
            

            if (resultAI != null)
            {

                long idRequest = DateTime.Now.Ticks;

                string filePath = @"C:\\temp\\log_responseAI2.txt";

            

                if (!File.Exists(filePath)) // se o arquivo NÃO existe cria
                {

                    using (StreamWriter responseLog = File.CreateText(filePath))
                    {
                        responseLog.WriteLine("--------------------------------------------------");
                        responseLog.WriteLine($" #{idRequest} [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Prompt:");
                        responseLog.WriteLine(question);
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Response:");
                        responseLog.WriteLine(resultAI);
                        responseLog.WriteLine("--------------------------------------------------");
                    }
                    Console.WriteLine($"Arquivo {filePath} criado com sucesso");
                }
                else // se já existe apenas adiciona
                {

                    using (StreamWriter responseLog = File.AppendText(filePath))
                    {
                        responseLog.WriteLine("--------------------------------------------------");
                        responseLog.WriteLine($" #{idRequest} [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]");
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Prompt:");
                        responseLog.WriteLine(question);
                        responseLog.WriteLine();
                        responseLog.WriteLine($"Response:");
                        responseLog.WriteLine(resultAI);
                        responseLog.WriteLine("--------------------------------------------------");                     
                    }


                    Console.WriteLine($"Arquivo {filePath} atualizado com sucesso");
                }

                return ResultViewModel<string>.Sucess(resultAI, "Dados obtidos da API externa");


            }
            else
            {
                return ResultViewModel<string>.Error("Erro ao obter resposta do serviço de IA", 500);
            }
            

            
        }
    }
}