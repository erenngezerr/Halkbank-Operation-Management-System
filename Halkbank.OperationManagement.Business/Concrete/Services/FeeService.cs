using Halkbank.OperationManagement.Business.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Concrete.Services
{
    public class FeeService : IFeeService
    {
        public decimal Calculate(decimal amount)
        {
                if(amount <= 1000) return 5;
                if(amount <= 50000) return 10;
                return 25;
        }
    }
}
