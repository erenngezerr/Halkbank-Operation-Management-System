using Halkbank.OperationManagement.Business.Abstract;
using Halkbank.OperationManagement.DataAccess.Abstract;
using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Concrete.Managers
{
    public class BranchManager : IBranchService
    {

        private IBranchDal _branchDal;

        public BranchManager(IBranchDal branchDal)
        {
            _branchDal = branchDal;
        }

        public Branch GetById(int id)
        {
            return _branchDal.Get(b => b.Id == id );
        }
    }
}
