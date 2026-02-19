using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Abstract
{
    public interface ITransactionService
    {
        List<Transaction> GetAllTransactions();
        int GetAllTransactionsNumber();
        void Add(Transaction transaction);
        void ExecuteTransfer(int? senderId, int? receiverId, decimal amount, decimal fee, string type, string description);
    }
}
