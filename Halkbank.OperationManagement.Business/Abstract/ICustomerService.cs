using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Business.Abstract
{
    public interface ICustomerService
    {
        int GetAllActiveStatNumber(bool status);

        Customer GetByIdCust(int Id);

        List<Customer> GetAll();

        void Add(Customer customer);

        void Update(Customer customer);
    }
}
