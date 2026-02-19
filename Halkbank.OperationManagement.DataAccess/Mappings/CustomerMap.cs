using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.DataAccess.Mappings
{
    internal class CustomerMap : EntityTypeConfiguration<Customer>
    {

        public CustomerMap()
        {
            // --- 3. MÜŞTERİ (CUSTOMER) KISITLAMALARI ---
            this.Property(c => c.TCKN).IsRequired().HasMaxLength(11);
            this.Property(c => c.FirstName).IsRequired().HasMaxLength(50);
            this.Property(c => c.LastName).IsRequired().HasMaxLength(50);
            this.Property(c => c.PhoneNumber).HasMaxLength(15);
            this.Property(c => c.Email).HasMaxLength(100);
        }

    }
}
