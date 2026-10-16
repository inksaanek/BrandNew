using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    internal static class ConnectionStringProvider
    {
        public static string Build()
        {
            string dalFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string mdfPath = Path.Combine(dalFolder, "localdb.mdf");

            return "Data Source=(LocalDB)\\MSSQLLocalDB;" + "AttachDbFilename=" + mdfPath + ";" + "Integrated Security=True";
        }
    }
    public interface IRepository<T> : IDisposable where T : class
    {
        IEnumerable<T> ReadAll();
        void Add(T obj);
        void Delete(T obj);
        T ReadById(int Id);
        void Update(T obj);
        void UpdateAll(List<T> list);
    }
}
