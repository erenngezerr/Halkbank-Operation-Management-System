using Halkbank.OperationManagement.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Entities.Concrete
{
    public class Customer : IEntity
    {
        public int Id { get; set; }
        public string TCKN { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public virtual ICollection<Account> Accounts { get; set; } //Bir müşterinin birden fazla hesabı olabilir.
    }
}
