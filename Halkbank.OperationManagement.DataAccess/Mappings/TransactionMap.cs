using Halkbank.OperationManagement.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halkbank.OperationManagement.DataAccess.Mappings
{
    internal class TransactionMap : EntityTypeConfiguration<Transaction>
    {

        public TransactionMap()
        {
            // --- 5. İŞLEM (TRANSACTION) KISITLAMALARI VE İLİŞKİLER ---
            this.Property(t => t.Amount).IsRequired().HasPrecision(18, 2);
            this.Property(t => t.TransactionType).HasMaxLength(50);
            this.Property(t => t.Description).HasMaxLength(250);

            // TRANSFER İŞLEMLERİ (Çakışan Foreign Key'ler)
            // SQL'de hem From hem To AccountId olduğu için cascade delete'i kapatmalıyız.
            this
                .HasRequired(t => t.FromAccount)
                .WithMany()
                .HasForeignKey(t => t.FromAccountId)
                .WillCascadeOnDelete(false); // Veri silinirken hata almamak için

            this
                .HasOptional(t => t.ToAccount)   // Yatırma/Çekme işlemlerinde boş olabilir
                .WithMany()
                .HasForeignKey(t => t.ToAccountId)
                .WillCascadeOnDelete(false);
        }
    }
}
