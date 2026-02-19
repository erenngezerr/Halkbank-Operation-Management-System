using Halkbank.OperationManagement.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.Entities.Concrete
{
    public class Transaction : IEntity
    {
        public int Id { get; set; }
        public int? FromAccountId { get; set; }
        public int? ToAccountId { get; set; }           // Yatırma/Çekme işlemlerinde boş olabilir
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }     // Havale, EFT, Para Yatırma vb.
        public string Description { get; set; }


        public virtual Account FromAccount { get; set; }// Hesap hareketlerinde bir gelen bir giden hesap vardır.
        public virtual Account ToAccount { get; set; }  //

    }
}
