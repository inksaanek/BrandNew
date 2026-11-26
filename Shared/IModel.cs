using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс модели данных, предоставляющий доступ к коллекции сущностей и оповещающий об её изменениях
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IModel<T> where T : class
    {
        /// <summary>
        /// Событие изменения данных в бд
        /// </summary>
        event Action<IEnumerable<T>> DataChanged;
        
        /// <summary>
        /// Полный список сущностей (только для чтения)
        /// </summary>
        IEnumerable<T> AllItems { get; }

    }
}
