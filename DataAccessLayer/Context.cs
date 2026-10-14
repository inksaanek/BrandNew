using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Контекст Entity Framework для работы с базой данных.
    /// </summary>
    public class Context : DbContext
    {
        /// <summary>
        /// Создаёт контекст с подключением "DefaultConnection" из app.config.
        /// Создаёт БД и таблицы, если их нет.
        /// </summary>
        public Context() : base("name=DefaultConnection")
        {
            Database.CreateIfNotExists();
        }

        /// <summary>
        /// Таблица жителей.
        /// </summary>
        public DbSet<Resident> Residents { get; set; }

        /// <summary>
        /// Таблица предупреждений.
        /// </summary>
        public DbSet<Warning> Warnings { get; set; }

        /// <summary>
        /// Таблица назначенных лечений.
        /// </summary>
        public DbSet<HealthPrescription> HealthPrescriptions { get; set; }

        /// <summary>
        /// Настройка связей между сущностями.
        /// </summary>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Resident>()
                .HasMany(r => r.Warnings)
                .WithRequired()
                .HasForeignKey(w => w.ResidentId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Resident>()
                .HasMany(r => r.HealthPrescriptions)
                .WithRequired()
                .HasForeignKey(h => h.ResidentId)
                .WillCascadeOnDelete(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}