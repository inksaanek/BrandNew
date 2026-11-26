using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Интерфейс для формы с должниками
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IDebtorsForm<T> : IShowMessage, ISoundPlayer, IView<T> where T : class
    {
        /// <summary>
        /// Текущий список жителей для отображения
        /// </summary>
        IEnumerable<Resident> Residents { get; }
        /// <summary>
        /// Нажата кнопка "Назад"
        /// </summary>
        event EventHandler BackClicked;
        /// <summary>
        /// Форма загружена (для первичной инициализации)
        /// </summary>
        event EventHandler FormLoad;
        /// <summary>
        /// Нажата кнопка "Выселить всех"
        /// </summary>
        event EventHandler RemoveDebtorsClicked;
    }
}
