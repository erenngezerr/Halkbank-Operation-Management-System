using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.UI.DTOs
{
    public class MTSenderAccountDisplayDTO
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string Currency { get; set; }
        public string DisplayText
        {
            get
            {
                return $"{AccountNumber} - {Currency} - {Balance}";
            }
        }
    }
}
