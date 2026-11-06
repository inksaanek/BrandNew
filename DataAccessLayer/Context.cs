using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Контекст EF для работы с бд
    /// </summary>
    public class Context : DbContext
    {
        /// <summary>
        /// Инициализирует контекст бд со строкой поделючения по умолчанию
        /// </summary>
        public Context() : base(ConnectionString.connectionString)
        {
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<Context>());
        }

        /// <summary>
        /// Набор сущностей жителей в бд
        /// </summary>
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
