using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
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
