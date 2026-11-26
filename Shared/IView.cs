using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Shared
{
    /// <summary>
    /// Базовый интерфейс для любой View
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IView<T> where T : class
    {
        /// <summary>
        /// Добавление данных
        /// </summary>
        event Action<IEnumerable<T>> AddDataEvent;
        /// <summary>
        /// Удаление данных
        /// </summary>
        event Action<int> DeleteDataEvent;
        /// <summary>
        /// Перерисовать View
        /// </summary>
        /// <param name="data">Данные, помещаемые во View</param>
        void RedrawForm(IEnumerable<ResidentEventArgs> data);
        /// <summary>
        /// Закрыть View
        /// </summary>
        void CloseForm();
    }
}
