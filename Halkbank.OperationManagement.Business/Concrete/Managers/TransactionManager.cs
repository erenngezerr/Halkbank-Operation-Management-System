using Halkbank.OperationManagement.Business.Abstract;
using Halkbank.OperationManagement.DataAccess.Abstract;
using Halkbank.OperationManagement.DataAccess.Concrete;
using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SysTransaction = System.Transactions;

namespace Halkbank.OperationManagement.Business.Concrete.Managers
{
    public class TransactionManager : ITransactionService
    {
        private readonly ITransactionDal _transactionDal;
        private readonly IAccountDal _accountDal;

        public TransactionManager(EfTransactionDal efTransaction, IAccountDal accountDal)
        {
            _transactionDal = efTransaction;
            _accountDal = accountDal;
        }

        public void Add(Transaction transaction)
        {
            _transactionDal.Add(transaction);
        }

        public List<Transaction> GetAllTransactions()
        {
            return _transactionDal.GetAll();
        }

        public int GetAllTransactionsNumber()
        {
            return _transactionDal.GetCount();
        }

        public void ExecuteTransfer(int? senderId, int? receiverId, decimal amount, decimal fee, string type, string description)
        {
            using(SysTransaction.TransactionScope scope = new SysTransaction.TransactionScope()) //Bir hata olduğu an her şeyi geri alır.
            {

                if(senderId.HasValue)
                {

                    Account senderAcc = _accountDal.Get(x => x.Id == senderId.Value);

                    if(senderAcc.Balance < (amount+fee))
                    {
                        throw new Exception("Insufficient balance! Transaction cancelled.");
                    }

                    senderAcc.Balance -= (amount + fee);
                    _accountDal.Update(senderAcc);
                }

                if(receiverId.HasValue)
                {

                    Account receiverAcc = _accountDal.Get(x => x.Id == receiverId.Value);

                    if(receiverAcc != null)
                    {
                        receiverAcc.Balance += amount;
                        _accountDal.Update(receiverAcc);
                    }

                }

                Transaction newLog = new Transaction
                {
                    FromAccountId = senderId,
                    ToAccountId = receiverId,
                    Amount = amount,
                    TransactionType = type,
                    TransactionDate = DateTime.UtcNow,
                    Description = description
                };
                _transactionDal.Add(newLog);

                scope.Complete(); // Olayın başarı ile tamamlandığını belirtir.

            }
        }

    }
}
