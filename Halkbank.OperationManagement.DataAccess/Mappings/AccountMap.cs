using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.DataAccess.Mappings
{
    internal class AccountMap : EntityTypeConfiguration<Account>
    {

        public AccountMap()
        {
            // --- 4. HESAP (ACCOUNT) KISITLAMALARI VE İLİŞKİLER ---
            this.Property(a => a.AccountNumber).IsRequired().HasMaxLength(20);
            this.Property(a => a.Balance).HasPrecision(18, 2); // DECIMAL(18,2)
            this.Property(a => a.AccountType).HasMaxLength(20);
            this.Property(a => a.IsActive).IsRequired();

            // HESAP - MÜŞTERİ İLİŞKİSİ (Many-to-1)
            this
                .HasRequired(a => a.Customer)
                .WithMany(c => c.Accounts)
                .HasForeignKey(a => a.CustomerId);

            // HESAP - ŞUBE İLİŞKİSİ (Many-to-1)
            this.HasRequired(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchId);
        }

    }
}
