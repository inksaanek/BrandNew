using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий на слое доступа к данным, CRUD-операции
    /// </summary>
    /// <typeparam name="T">Тип Т, являющийся сущностью в рамках данной работы</typeparam>
    public interface IRepository<T> where T : class, IDomainObject
    {
        IEnumerable<T> ReadAll();
        void Add(T obj);
        void Delete(T obj);
        T ReadById(int Id);
        void Update(T obj);
        void UpdateAll(List<T> list);
    }
}
