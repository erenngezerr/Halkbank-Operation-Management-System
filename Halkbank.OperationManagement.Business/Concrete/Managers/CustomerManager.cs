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
    public class CustomerManager : ICustomerService
    {

        private ICustomerDal _customerDal;

        public CustomerManager(EfCustomerDal efCustomerDal)
        {
            _customerDal = efCustomerDal;   
        }

        public List<Customer> GetAll()
        {
            return _customerDal.GetAll();
        }

        public int GetAllActiveStatNumber(bool status)
        {
            return _customerDal.GetCount(c => c.IsActive == true);
        }

        public Customer GetByIdCust(int Id)
        {
            return _customerDal.Get(a => a.Id == Id);
        }

        public void Add(Customer customer)
        {
            _customerDal.Add(customer);
        }

        public void Update(Customer customer)
        {
            _customerDal.Update(customer);
        }
    }
}
