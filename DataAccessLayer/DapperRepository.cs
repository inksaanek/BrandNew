using Dapper;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using System.Configuration;
namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий для работы с бд через Dapper
    /// </summary>
    public class DapperRepository : IRepository<Resident>
    {
        private string selectColumns = "Id, FirstName, LastName, Patronymic, Age, RoomNumber, Balance, Health, WarningsJson, HealthPrescriptionsJson";
        private string connectionString;

        /// <summary>
        /// Инициализирует реп с строкой подключения по умолчанию
        /// </summary>
        public DapperRepository()
        {
            this.connectionString = ConnectionString.connectionString;
        }

        private void UseScript(string query, object parameters = null)
        {
            if (string.IsNullOrEmpty(query)) { return; }
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Execute(query, parameters);
            }
        }

        /// <summary>
        /// Возвращает список всех жителей из бд
        /// </summary>
        /// <returns>Коллекция объектов Resident</returns>
        public IEnumerable<Resident> ReadAll()
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                List<dynamic> rows = db.Query("SELECT " + selectColumns + " FROM Residents").ToList();
                List<Resident> result = new List<Resident>(rows.Count);
                foreach (dynamic row in rows)
                {
                    result.Add(DapperResidentMapper.MapRowToResident(row));
                }
                return result;
            }
        }

        /// <summary>
        /// Добавляет нового жителя в бд
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        public void Add(Resident resident)
        {
            if (resident == null || resident.ResidentParams == null) { return; }
            string sqlQuery =
                "INSERT INTO Residents " +
                "(FirstName, LastName, Patronymic, Age, RoomNumber, Balance, Health, " +
                " WarningsJson, HealthPrescriptionsJson) " +
                "OUTPUT INSERTED.Id " +
                "VALUES " +
                "(@FirstName, @LastName, @Patronymic, @Age, @RoomNumber, @Balance, @Health, " +
                " @WarningsJson, @HealthPrescriptionsJson)";

            object tempParameters = DapperResidentMapper.ToInsertParams(resident);

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                int residentId = db.ExecuteScalar<int>(sqlQuery, tempParameters);
                if (residentId > 0)
                {
                    resident.Id = residentId;
                }
            }
        }
        /// <summary>
        /// Удаляет жителя из бд
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        public void Delete(Resident resident)
        {
            UseScript("DELETE FROM Residents WHERE Id = @Id", new { Id = resident.Id });
        }

        /// <summary>
        /// Возвращает жителя по его Id
        /// </summary>
        /// <param name="Id">Id жителя</param>
        /// <returns>Объект Resident или null</returns>
        public Resident ReadById(int Id)
        {
            using (IDbConnection db = new SqlConnection(connectionString))
            {
                dynamic row = db.QueryFirstOrDefault("SELECT " + selectColumns + " FROM Residents WHERE Id = @Id", new { Id = Id });
                if (row == null) { return null; }
                return DapperResidentMapper.MapRowToResident(row);
            }
        }

        /// <summary>
        /// Обновляет данные существующего жителя в бд
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        public void Update(Resident resident)
        {
            if (resident == null || resident.ResidentParams == null) { return; }

            string sqlQuery =
                "UPDATE Residents SET FirstName = @FirstName, LastName = @LastName, Patronymic = @Patronymic, Age = @Age, RoomNumber = @RoomNumber, Balance = @Balance, Health = @Health, WarningsJson = @WarningsJson, HealthPrescriptionsJson = @HealthPrescriptionsJson WHERE Id = @Id";

            object tempParameters = DapperResidentMapper.ToUpdateParams(resident);

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Execute(sqlQuery, tempParameters);
            }
        }

        /// <summary>
        /// Массово обновляет данные жителей в бд
        /// </summary>
        /// <param name="residents">Список жителей</param>
        public void UpdateAll(List<Resident> residents)
        {
            if (residents == null || residents.Count == 0) { return; }

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(int));
            dataTable.Columns.Add("FirstName", typeof(string));
            dataTable.Columns.Add("LastName", typeof(string));
            dataTable.Columns.Add("Patronymic", typeof(string));
            dataTable.Columns.Add("Age", typeof(int));
            dataTable.Columns.Add("RoomNumber", typeof(int));
            dataTable.Columns.Add("Balance", typeof(int));
            dataTable.Columns.Add("Health", typeof(int));
            dataTable.Columns.Add("WarningsJson", typeof(string));
            dataTable.Columns.Add("HealthPrescriptionsJson", typeof(string));


            foreach (Resident res in residents)
            {
                if (res == null || res.ResidentParams == null) { continue; }

                string warningsJson = JsonConvert.SerializeObject(res.ResidentParams.Warnings);
                string prescriptionsJson = JsonConvert.SerializeObject(res.ResidentParams.HealthPrescriptions);

                dataTable.Rows.Add(
                    res.Id,
                    res.ResidentParams.FirstName,
                    res.ResidentParams.LastName,
                    res.ResidentParams.Patronymic,
                    res.ResidentParams.Age,
                    res.ResidentParams.RoomNumber,
                    res.ResidentParams.Balance,
                    res.ResidentParams.Health,
                    warningsJson,
                    prescriptionsJson);
            }

            ICustomQueryParameter tvp = dataTable.AsTableValuedParameter("ResidentParamsUpdateTable");

            string sqlQuery =
                "UPDATE R SET FirstName = T.FirstName, LastName = T.LastName, Patronymic = T.Patronymic, Age = T.Age, RoomNumber = T.RoomNumber, Balance = T.Balance, Health = T.Health, WarningsJson = T.WarningsJson, HealthPrescriptionsJson = T.HealthPrescriptionsJson FROM Residents R INNER JOIN @tvp T ON R.Id = T.Id";

            using (IDbConnection db = new SqlConnection(connectionString))
            {
                db.Execute(sqlQuery, new { tvp = tvp });
            }
        }
    }

    /// <summary>
    /// SRP: маппинг между строкой Dapper и Resident
    /// </summary>
    public static class DapperResidentMapper
    {
        /// <summary>
        /// Преобразует строку из бд в объект Resident
        /// </summary>
        /// <param name="row">Динамический объект строки из Dapper</param>
        public static Resident MapRowToResident(dynamic row)
        {
            string warningsJson = (string)row.WarningsJson;
            string prescriptionsJson = (string)row.HealthPrescriptionsJson;

            List<Warning> warnings;
            if (string.IsNullOrWhiteSpace(warningsJson))
            {
                warnings = new List<Warning>();
            }
            else
            {
                warnings = JsonConvert.DeserializeObject<List<Warning>>(warningsJson);
            }

            Dictionary<string, string> healthPrescriptions;
            if (string.IsNullOrWhiteSpace(prescriptionsJson))
            {
                healthPrescriptions = new Dictionary<string, string>();
            }
            else
            {
                healthPrescriptions = JsonConvert.DeserializeObject<Dictionary<string, string>>(prescriptionsJson);
            }

            ResidentParams residentParams = new ResidentParams(
                (string)row.FirstName,
                (string)row.LastName,
                (string)row.Patronymic,
                Convert.ToInt32(row.Age),
                Convert.ToInt32(row.RoomNumber),
                Convert.ToInt32(row.Balance),
                Convert.ToInt32(row.Health),
                warnings);

            if (healthPrescriptions != null)
            {
                residentParams.HealthPrescriptions = healthPrescriptions;
            }

            Resident resident = new Resident(residentParams);
            resident.Id = (int)row.Id;
            return resident;
        }

        /// <summary>
        /// Формирует параметры для SQL запроса добавления жителя
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        /// <returns>Анонимный объект с параметрами</returns>
        public static object ToInsertParams(Resident resident)
        {
            return new
            {
                FirstName = resident.ResidentParams.FirstName,
                LastName = resident.ResidentParams.LastName,
                Patronymic = resident.ResidentParams.Patronymic,
                Age = resident.ResidentParams.Age,
                RoomNumber = resident.ResidentParams.RoomNumber,
                Balance = resident.ResidentParams.Balance,
                Health = resident.ResidentParams.Health,
                WarningsJson = JsonConvert.SerializeObject(resident.ResidentParams.Warnings),
                HealthPrescriptionsJson = JsonConvert.SerializeObject(resident.ResidentParams.HealthPrescriptions)
            };
        }

        /// <summary>
        /// Формирует параметры для SQL запроса обновления жителя
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        /// <returns>Анонимный объект с параметрами</returns>
        public static object ToUpdateParams(Resident resident)
        {
            return new
            {
                FirstName = resident.ResidentParams.FirstName,
                LastName = resident.ResidentParams.LastName,
                Patronymic = resident.ResidentParams.Patronymic,
                Age = resident.ResidentParams.Age,
                RoomNumber = resident.ResidentParams.RoomNumber,
                Balance = resident.ResidentParams.Balance,
                Health = resident.ResidentParams.Health,
                WarningsJson = JsonConvert.SerializeObject(resident.ResidentParams.Warnings),
                HealthPrescriptionsJson = JsonConvert.SerializeObject(resident.ResidentParams.HealthPrescriptions),
                Id = resident.Id
            };
        }
    }
}
