using Halkbank.OperationManagement.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Entities.Concrete
{
    public class Account : IEntity
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string AccountType { get; set; } 
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual Customer Customer { get; set; } //Bir hesap yalnızca bir müşterinindir.
        public virtual Branch Branch { get; set; }     //Bir hesap yalnızca bir şubeye aittir.
    }
}
