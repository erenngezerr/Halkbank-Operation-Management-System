using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.UI.DTOs
{
    public class CTCustomerViewDTO
    {
        public int CustomerId { get; set; }
        public string TCKN { get; set; }
        public string FullName { get; set; } // Ad + Soyad birleşik
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }   // "Aktif" veya "Pasif" yazacak
    }
}
