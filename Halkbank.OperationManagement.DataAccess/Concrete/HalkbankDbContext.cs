using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Halkbank.OperationManagement.DataAccess.Mappings;
using Halkbank.OperationManagement.Entities.Concrete;


namespace Halkbank.OperationManagement.DataAccess.Concrete
{
    public class HalkbankDbContext : DbContext
    {
        //App.config dosyasındaki name="HalkbankDbConnection" olan satıra bağlanır
        public HalkbankDbContext() : base("name = HalkbankDbConnection")
        {
            //Veritabanı yoksa otomatik oluşsun.
            Database.SetInitializer<HalkbankDbContext>(new CreateDatabaseIfNotExists<HalkbankDbContext>());
        }

        //Tablolar
        
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            modelBuilder.Configurations.Add(new EmployeeMap());
            modelBuilder.Configurations.Add(new AccountMap());
            modelBuilder.Configurations.Add(new CustomerMap());
            modelBuilder.Configurations.Add(new TransactionMap());
            modelBuilder.Configurations.Add(new BranchMap());

            base.OnModelCreating(modelBuilder);
        }



    }
}
