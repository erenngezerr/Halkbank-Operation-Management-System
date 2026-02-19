using Halkbank.OperationManagement.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Entities.Concrete
{
    public class Employee : IEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int BranchId { get; set; }
        public int CustomerId { get; set; }

        public virtual Branch Branch { get; set; } //Bir çalışan bir şubeye aittir.
        public virtual Customer Customer { get; set; } //Bir çalışan Bir Müşteridir
    }
}
