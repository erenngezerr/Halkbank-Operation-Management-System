using Halkbank.OperationManagement.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Entities.Concrete
{
    public class Branch : IEntity
    {
        public int Id { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string City { get; set; }


        public virtual ICollection<Employee> Employees { get; set; } //Bir şubenin birden fazla çalışanı olabilir
        public virtual ICollection<Account> Accounts { get; set; }   //Bir şubede birden fazla hesap olabilir 
    }
}
