using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Abstract
{
    public interface IExchangeService
    {
        Task<(decimal Usd, decimal Eur, decimal Gbp)> GetRatesAsync();
    }
}
