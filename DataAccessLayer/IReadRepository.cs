using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IReadRepository<T> where T : class, IDomainObject
    {
        IEnumerable<T> ReadAll();
        T ReadById(int id);
    }
}
