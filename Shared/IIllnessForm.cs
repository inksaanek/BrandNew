using Model;
using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс для формы с больными
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IIllnessForm<T> : IShowMessage, IView<T> where T : class
    {
        /// <summary>
        /// Текущий список жителей для отображения
        /// </summary>
        IEnumerable<Resident> Residents { get; }
        /// <summary>
        /// Выбранная болезнь
        /// </summary>
        string SelectedIllness { get; }
        /// <summary>
        /// Нажата кнопка "Поиск"
        /// </summary>
        event EventHandler SearchClicked;

        /// <summary>
        /// Нажата кнопка "Назад"
        /// </summary>
        event EventHandler BackClicked;

        /// <summary>
        /// Форма загружена (для первичной инициализации)
        /// </summary>
        event EventHandler FormLoad;
    }
}
