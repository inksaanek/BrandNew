using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class ConnectionString
    {
        public const string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;" +
                   "AttachDbFilename=C:\\Users\\sanek\\Documents\\GitHub\\BrandNew\\DataAccessLayer\\localdb.mdf;" +
                   "Integrated Security=True";
    }
}
