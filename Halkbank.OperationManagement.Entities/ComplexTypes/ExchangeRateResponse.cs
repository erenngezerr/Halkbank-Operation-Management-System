using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Entities.ComplexTypes
{
    public class ExchangeRateResponse
    {
        public string result { get; set; }
        public Dictionary<string, decimal> conversion_rates { get; set; }

    }
}
