using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stara.InsightsPlatform.Application.Interfaces
{
    public interface IPromptGeneration
    {
        Task<(bool Success, string? Data)> BuildPromptGeneration( string pergunta, string maquina, int top_k);
    }
}
