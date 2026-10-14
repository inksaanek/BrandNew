using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Интерфейс репозитория: базовые CRUD-операции.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    public interface IRepository<T> : IDisposable where T : class
    {
        /// <summary>
        /// Прочитать все записи.
        /// </summary>
        IEnumerable<T> ReadAll();

        /// <summary>
        /// Добавить запись.
        /// </summary>
        void Add(T obj);

        /// <summary>
        /// Удалить запись.
        /// </summary>
        void Delete(T obj);

        /// <summary>
        /// Прочитать запись по идентификатору.
        /// </summary>
        T ReadById(int Id);

        /// <summary>
        /// Обновить запись.
        /// </summary>
        void Update(T obj);
    }
}
