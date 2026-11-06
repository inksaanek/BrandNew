using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Интерфейс для массового изменения сущностей в бд
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IBulkWriteRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Массово обновляет сущностей в бд
        /// </summary>
        /// <param name="entities">Список сущностей</param>
        void UpdateAll(List<T> entities);
    }
}
