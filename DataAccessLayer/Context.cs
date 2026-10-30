using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    public class Context : DbContext
    {
        public Context() : base("Data Source=(LocalDB)\\MSSQLLocalDB;" +
                   "AttachDbFilename=C:\\Users\\Creator\\Documents\\GitHub\\BrandNew\\DataAccessLayer\\localdb.mdf;" +
                   "Integrated Security=True")
        {
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<Context>());
        }
        public DbSet<Resident> residents { get; set; }

        protected override void OnModelCreating(DbModelBuilder mb)
        {
            mb.ComplexType<ResidentParams>();

            mb.Entity<Resident>().Property(r => r.ResidentParams.FirstName).HasColumnName("FirstName");
            mb.Entity<Resident>().Property(r => r.ResidentParams.LastName).HasColumnName("LastName");
            mb.Entity<Resident>().Property(r => r.ResidentParams.Patronymic).HasColumnName("Patronymic");
            mb.Entity<Resident>().Property(r => r.ResidentParams.Age).HasColumnName("Age");
            mb.Entity<Resident>().Property(r => r.ResidentParams.RoomNumber).HasColumnName("RoomNumber");
            mb.Entity<Resident>().Property(r => r.ResidentParams.Balance).HasColumnName("Balance");
            mb.Entity<Resident>().Property(r => r.ResidentParams.Health).HasColumnName("Health");
            mb.Entity<Resident>().Property(r => r.ResidentParams.WarningsJson).HasColumnName("WarningsJson");
            mb.Entity<Resident>().Property(r => r.ResidentParams.HealthPrescriptionsJson).HasColumnName("HealthPrescriptionsJson");

            mb.Ignore<Warning>();

            base.OnModelCreating(mb);
        }
    }
}
