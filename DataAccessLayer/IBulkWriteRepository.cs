using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IBulkWriteRepository<T> where T : class, IDomainObject
    {
        void UpdateAll(List<T> entities);
    }
}
