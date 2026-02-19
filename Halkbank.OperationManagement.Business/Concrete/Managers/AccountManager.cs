using Halkbank.OperationManagement.Business.Abstract;
using Halkbank.OperationManagement.DataAccess.Abstract;
using Halkbank.OperationManagement.DataAccess.Concrete;
using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Concrete.Managers
{
    public class AccountManager : IAccountService
    {

        private IAccountDal _accountDal;

        public AccountManager(EfAccountDal efAccount)
        {
            _accountDal = efAccount;
        }

        public void Add(Account account)
        {
            _accountDal.Add(account);
        }

        public List<Account> GetAllAccounts()
        {
            return _accountDal.GetAll();
        }

        public List<Account> GetAllByCustomerId(int custId)
        {
            return _accountDal.GetAll(a => a.CustomerId == custId);
        }

        public Account getByIdAcc(int Id)
        {
            return _accountDal.Get(a => a.Id == Id);
        }

        public void Update(Account account)
        {
            _accountDal.Update(account);
        }
    }
}
