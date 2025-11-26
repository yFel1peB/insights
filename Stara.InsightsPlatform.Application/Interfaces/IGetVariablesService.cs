using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Stara.InsightsPlatform.Application.Models.Result;

namespace Stara.InsightsPlatform.Application.Interfaces
{
    public interface IGetVariablesService
    {
        
        Task<ResultViewModel<string>> SaveAsyncVariables(
            string pergunta,
            string maquina,
            Dictionary<string, object> errors,
            string endDate,
            string startDate
            );

    }
}