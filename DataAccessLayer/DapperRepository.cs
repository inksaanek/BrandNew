using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Model;

namespace DataAccessLayer
{
    // <summary>
    /// Репозиторий на базе Dapper.
    /// </summary>
    public class DapperRepository : IRepository<Resident>
    {
        /// <summary>
        /// Строка подключения.
        /// </summary>
        private string connectionString;

        /// <summary>
        /// Создаёт репозиторий, читает строку подключения из app.config.
        /// </summary>
        public DapperRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        /// <summary>
        /// Прочитать всех жителей с их предупреждениями и лечениями.
        /// </summary>
        public IEnumerable<Resident> ReadAll()
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                List<Resident> residents = db.Query<Resident>("SELECT * FROM Residents").ToList();
                for (int i = 0; i < residents.Count; i++)
                {
                    residents[i].Warnings = LoadWarnings(residents[i].Id);
                    residents[i].HealthPrescriptions = LoadHealthPrescriptions(residents[i].Id);
                }
                return residents;
            }
        }

        /// <summary>
        /// Добавить жителя вместе с предупреждениями и лечениями.
        /// </summary>
        public void Add(Resident resident)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                string sqlQuery =
                    "INSERT INTO Residents (FirstName, LastName, Patronymic, Age, RoomNumber, Balance, Health) " +
                    "VALUES (@FirstName, @LastName, @Patronymic, @Age, @RoomNumber, @Balance, @Health); " +
                    "SELECT CAST(SCOPE_IDENTITY() as int)";

                int residentId = db.Query<int>(sqlQuery, new
                {
                    FirstName = resident.FirstName,
                    LastName = resident.LastName,
                    Patronymic = resident.Patronymic,
                    Age = resident.Age,
                    RoomNumber = resident.RoomNumber,
                    Balance = resident.Balance,
                    Health = resident.Health
                }).FirstOrDefault();

                resident.Id = residentId;

                // Сохраняем предупреждения
                if (resident.Warnings != null)
                {
                    for (int i = 0; i < resident.Warnings.Count; i++)
                    {
                        InsertWarning(db, resident.Warnings[i], residentId);
                    }
                }

                // Сохраняем лечения
                if (resident.HealthPrescriptions != null)
                {
                    for (int i = 0; i < resident.HealthPrescriptions.Count; i++)
                    {
                        InsertHealthPrescription(db, resident.HealthPrescriptions[i], residentId);
                    }
                }
            }
        }

        /// <summary>
        /// Удалить жителя (связанные удалятся каскадом).
        /// </summary>
        public void Delete(Resident resident)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Execute("DELETE FROM Residents WHERE Id = @Id", new { Id = resident.Id });
            }
        }

        /// <summary>
        /// Прочитать жителя по идентификатору.
        /// </summary>
        public Resident ReadById(int Id)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                Resident resident = db.Query<Resident>(
                    "SELECT * FROM Residents WHERE Id = @Id",
                    new { Id = Id }).FirstOrDefault();

                if (resident != null)
                {
                    resident.Warnings = LoadWarnings(resident.Id);
                    resident.HealthPrescriptions = LoadHealthPrescriptions(resident.Id);
                }
                return resident;
            }
        }

        /// <summary>
        /// Обновить жителя и полностью перезаписать его связанные записи.
        /// </summary>
        public void Update(Resident resident)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Execute(
                    "UPDATE Residents SET FirstName = @FirstName, LastName = @LastName, Patronymic = @Patronymic, " +
                    "Age = @Age, RoomNumber = @RoomNumber, Balance = @Balance, Health = @Health " +
                    "WHERE Id = @Id",
                    new
                    {
                        Id = resident.Id,
                        FirstName = resident.FirstName,
                        LastName = resident.LastName,
                        Patronymic = resident.Patronymic,
                        Age = resident.Age,
                        RoomNumber = resident.RoomNumber,
                        Balance = resident.Balance,
                        Health = resident.Health
                    });

                // Перезаписываем предупреждения
                db.Execute("DELETE FROM Warnings WHERE ResidentId = @Id", new { Id = resident.Id });
                if (resident.Warnings != null)
                {
                    for (int i = 0; i < resident.Warnings.Count; i++)
                    {
                        InsertWarning(db, resident.Warnings[i], resident.Id);
                    }
                }

                // Перезаписываем лечения
                db.Execute("DELETE FROM HealthPrescriptions WHERE ResidentId = @Id", new { Id = resident.Id });
                if (resident.HealthPrescriptions != null)
                {
                    for (int i = 0; i < resident.HealthPrescriptions.Count; i++)
                    {
                        InsertHealthPrescription(db, resident.HealthPrescriptions[i], resident.Id);
                    }
                }
            }
        }

        /// <summary>
        /// Освобождает ресурсы (заглушка).
        /// </summary>
        public void Dispose() { }

        // ============ вспомогательные ============

        /// <summary>
        /// Загружает предупреждения по Id жителя.
        /// </summary>
        private List<Warning> LoadWarnings(int residentId)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                return db.Query<Warning>(
                    "SELECT * FROM Warnings WHERE ResidentId = @Id",
                    new { Id = residentId }).ToList();
            }
        }

        /// <summary>
        /// Загружает лечения по Id жителя.
        /// </summary>
        private List<HealthPrescription> LoadHealthPrescriptions(int residentId)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                return db.Query<HealthPrescription>(
                    "SELECT * FROM HealthPrescriptions WHERE ResidentId = @Id",
                    new { Id = residentId }).ToList();
            }
        }

        /// <summary>
        /// Вставляет предупреждение.
        /// </summary>
        private void InsertWarning(IDbConnection db, Warning warning, int residentId)
        {
            db.Execute(
                "INSERT INTO Warnings (ResidentId, warningType, Message) VALUES (@ResidentId, @warningType, @Message)",
                new { ResidentId = residentId, warningType = (int)warning.warningType, Message = warning.Message });
        }

        /// <summary>
        /// Вставляет назначение лечения.
        /// </summary>
        private void InsertHealthPrescription(IDbConnection db, HealthPrescription h, int residentId)
        {
            db.Execute(
                "INSERT INTO HealthPrescriptions (ResidentId, Illness, Treatment) VALUES (@ResidentId, @Illness, @Treatment)",
                new { ResidentId = residentId, Illness = h.Illness, Treatment = h.Treatment });
        }
    }
}
