using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Abstract
{
    public interface IAccountService
    {

        Account getByIdAcc(int Id);

        List<Account> GetAllByCustomerId(int custId);

        List<Account> GetAllAccounts();

        void Update(Account account);

        void Add(Account account);

    }
}
