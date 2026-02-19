using Halkbank.OperationManagement.DataAccess.Abstract;
using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.DataAccess.Concrete
{
    public class EfTransactionDal : EfEntityRepositoryBase<Transaction, HalkbankDbContext>, ITransactionDal
    {
    }
}
