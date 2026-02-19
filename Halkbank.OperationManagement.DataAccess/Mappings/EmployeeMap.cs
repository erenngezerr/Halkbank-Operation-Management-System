using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.DataAccess.Mappings
{
    internal class EmployeeMap : EntityTypeConfiguration<Employee>
    {
        public EmployeeMap()
        {
            // --- 2. ÇALIŞAN (EMPLOYEE) KISITLAMALARI VE İLİŞKİLER ---
            this.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            this.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            this.Property(e => e.Username).IsRequired().HasMaxLength(20);
            this.Property(e => e.Password).IsRequired().HasMaxLength(20);

            // PERSONEL - MÜŞTERİ İLİŞKİSİ (1-to-1)
            // CustomerId özelliğini Foreign Key olarak atıyoruz
            this.HasRequired(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId);
        }


    }
}
