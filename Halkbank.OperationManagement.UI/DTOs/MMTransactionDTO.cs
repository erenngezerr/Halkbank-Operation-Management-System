using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.UI.DTOs
{
    public class MMTransactionDTO
    {
        public int Id { get; set; } 
        public string SenderReceiver { get; set; }      //"Eren -> Ahmet"
        public string AmountStr { get; set; }           // "5000 TL"
        public string Time { get; set; }                //"14:30"
        public string Type { get; set; }                // "Havale
        public int SenderCustomerId { get; set; }
    }
}
