using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IWriteRepository<T> where T : class, IDomainObject
    {
        void Add(T obj);
        void Delete(T obj);
        void Update(T obj);
    }
}
