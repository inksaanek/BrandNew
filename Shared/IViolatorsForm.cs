using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Интерфейс для формы с нарушителями
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IViolatorsForm<T> : IShowMessage, ISoundPlayer, IView<T> where T : class
    {
        /// <summary>
        /// Текущий список жителей для отображения
        /// </summary>
        IEnumerable<Resident> Residents { get; }
        /// <summary>
        /// Выбранный тип предупреждения
        /// </summary>
        string SelectedItem { get; }

        /// <summary>
        /// Нажата кнопка "Поиск".
        /// </summary>
        event EventHandler SearchClicked;

        /// <summary>
        /// Нажата кнопка "Назад"
        /// </summary>
        event EventHandler BackClicked;

        /// <summary>
        /// Нажата кнопка "Выселить нарушителей"
        /// </summary>
        event EventHandler RemoveViolatorsClicked;

        /// <summary>
        /// Форма загружена (для первичной инициализации)
        /// </summary>
        event EventHandler FormLoad;
    }
}
