using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Интерфейс для чтения сущностей из бд
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IReadRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Возвращает все сущности из бд
        /// </summary>
        /// <returns>Коллекция сущностей</returns>
        IEnumerable<T> ReadAll();

        /// <summary>
        /// Возвращает сущность по ее Id
        /// </summary>
        /// <param name="id">Id сущности</param>
        /// <returns>Объект сущности или null</returns>
        T ReadById(int id);
    }
}
