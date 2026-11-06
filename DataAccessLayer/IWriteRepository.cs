using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Интерфейс для изменения сущностей в бд
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IWriteRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Добавляет новую сущность в бд
        /// </summary>
        /// <param name="obj">Объект для добавления</param>
        void Add(T obj);

        /// <summary>
        /// Удаляет сущность из бд
        /// </summary>
        /// <param name="obj">Объект для удаления</param>
        void Delete(T obj);

        /// <summary>
        /// Обновляет данные существующей сущности в бд
        /// </summary>
        /// <param name="obj">Объект с обновлёнными данными</param>
        void Update(T obj);
    }
}
