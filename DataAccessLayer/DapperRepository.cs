using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Model;
using System.Text.Json;

namespace DataAccessLayer
{
    public class DapperRepository: IRepository<Resident>
    {
        static string connectionString = "data source=(localdb)" + "\\MSSQLLocalDB; Initial Catalog=DbConnection; Integrated Security=True";

        IDbConnection db = new SqlConnection(connectionString);
        public IEnumerable<Resident> ReadAll()
        {
            return db.Query<Resident>("SELECT * FROM Residents").ToList();
        }
        public void Add(Resident resident) 
        {
            //this.FirstName = FirstName;
            //this.LastName = LastName;
            //this.Patronymic = Patronymic;
            //this.Age = Age;
            //this.RoomNumber = RoomNumber;
            //this.Balance = Balance;
            //this.Health = Health;
            //this.Warnings = Warnings;
            var sqlQuery = "INSERT INTO Residents (FirstName, LastName, Patronymic, Age, RoomNumber, Balance, Health, WarningsJson)" + "VALUES (@FirstName, @LastName, @Patronymic, @Age, @RoomNumber, @Balance, @Health, @WarningsJson)" + "SELECT CAST(SCOPE_IDENTITY() as int)";

            var tempParameters = new
            {
                FirstName = resident.ResidentParams.FirstName,
                LastName = resident.ResidentParams.LastName,
                Patronymic = resident.ResidentParams.Patronymic,
                Age = resident.ResidentParams.Age,
                RoomNumber = resident.ResidentParams.RoomNumber,
                Balance = resident.ResidentParams.Balance,
                Health = resident.ResidentParams.Health,
                WarningsJson = JsonSerializer.Serialize(resident.ResidentParams.Warnings)
            };

            int residentId = db.Query<int>(sqlQuery, tempParameters).FirstOrDefault();
            resident.Id = residentId;
        }
        public void Delete(Resident resident)
        {
            var sqlQuery = "DELETE FROM Residents WHERE Id = " + resident.Id;
            db.Execute(sqlQuery);
        }
        public Resident ReadById(int Id) 
        {
            var sqlQuery = "SELECT * FROM Residents WHERE Id = " + Id;
            var residentParams = db.Query(sqlQuery).FirstOrDefault();
            List<Warning> warnings = JsonSerializer.Deserialize<List<Warning>>(residentParams.Warnings);
            Resident resident = new Resident(new ResidentParams
                (
                    (string)residentParams.FirstName,
                    (string)residentParams.LastName,
                    (string)residentParams.Patronymic,
                    (uint)residentParams.Age,
                    (uint)residentParams.RoomNumber,
                    (int)residentParams.Balance,
                    (uint)residentParams.Health,
                    warnings
                )
                );
            return resident;
        }
        public void Update(Resident resident) 
        {
            var sqlQuery = "UPDATE Residents SET FirstName = @FirstName, LastName = @LastName, Patronymic = @Patronymic, Age = @Age, RoomNumber = @RoomNumber, Balance = @Balance, Health = @Health, WarningsJson = @WarningsJson";

            var tempParameters = new
            {
                FirstName = resident.ResidentParams.FirstName,
                LastName = resident.ResidentParams.LastName,
                Patronymic = resident.ResidentParams.Patronymic,
                Age = resident.ResidentParams.Age,
                RoomNumber = resident.ResidentParams.RoomNumber,
                Balance = resident.ResidentParams.Balance,
                Health = resident.ResidentParams.Health,
                WarningsJson = JsonSerializer.Serialize(resident.ResidentParams.Warnings)
            };

            db.Execute(sqlQuery, tempParameters);
        }
        public void UpdateAll(List<Resident> residents) 
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(int));
            dataTable.Columns.Add("FirstName", typeof(string));
            dataTable.Columns.Add("LastName", typeof(string));
            dataTable.Columns.Add("Patronymic", typeof(string));
            dataTable.Columns.Add("Age", typeof(uint));
            dataTable.Columns.Add("RoomNumber", typeof(uint));
            dataTable.Columns.Add("Balance", typeof(int));
            dataTable.Columns.Add("Health", typeof(uint));
            dataTable.Columns.Add("WarningsJson", typeof(string));

            foreach (Resident res in residents) 
            {
                string warnings = JsonSerializer.Serialize(res.ResidentParams.Warnings);
                dataTable.Rows.Add(res.Id, res.ResidentParams.FirstName, res.ResidentParams.LastName, res.ResidentParams.Patronymic, res.ResidentParams.Age, res.ResidentParams.RoomNumber, res.ResidentParams.Balance, res.ResidentParams.Health, warnings);
            }

            var tvp = dataTable.AsTableValuedParameter("ResidentParamsUpdateTable");
            var sqlQuery = "UPDATE R SET FirstName = T.FirstName, LastName = T.LastName, Patronymic = T.Patronymic, Age = T.Age, RoomNumber = T.RoomNumber, Balance = T.Balance, Health = T.Health, WarningsJson = T.WarningsJson" +
                "FROM Residents R" +
                "INNER JOIN @tvp T ON R.Id = T.Id";

            db.Execute(sqlQuery, new { tvp });

            //foreach (Resident resident in residents)
            //{
            //    var sqlQuery = "UPDATE Residents SET FirstName = @FirstName, LastName = @LastName, Patronymic = @Patronymic, Age = @Age, RoomNumber = @RoomNumber, Balance = @Balance, Health = @Health, WarningsJson = @WarningsJson" + "WHERE Id = @Id";

            //    var tempParameters = new
            //    {
            //        FirstName = resident.ResidentParams.FirstName,
            //        LastName = resident.ResidentParams.LastName,
            //        Patronymic = resident.ResidentParams.Patronymic,
            //        Age = resident.ResidentParams.Age,
            //        RoomNumber = resident.ResidentParams.RoomNumber,
            //        Balance = resident.ResidentParams.Balance,
            //        Health = resident.ResidentParams.Health,
            //        WarningsJson = JsonSerializer.Serialize(resident.ResidentParams.Warnings),
            //        Id = resident.Id
            //    };

            //    db.Execute(sqlQuery, tempParameters);
            }
        }
        
    }
}
