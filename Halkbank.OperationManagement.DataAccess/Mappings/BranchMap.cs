using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.DataAccess.Mappings
{
    internal class BranchMap :EntityTypeConfiguration<Branch>
    {
        // --- 1. ŞUBE (BRANCH) KISITLAMALARI ---

        public BranchMap()
        {
            this.ToTable("Branches");
            // --- 1. ŞUBE (BRANCH) KISITLAMALARI ---
            this.Property(b => b.BranchCode).IsRequired().HasMaxLength(10);
            this.Property(b => b.BranchName).IsRequired().HasMaxLength(100);
            this.Property(b => b.City).IsRequired().HasMaxLength(50);
        }
    }
}
