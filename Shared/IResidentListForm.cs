using System;
using System.Collections.Generic;
using Model;

namespace Shared
{
    /// <summary>
    /// Интерфейс для формы со списком сущностей
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IResidentListForm<T> : IShowMessage, IDialog, IView<T> where T : class
    {
        /// <summary>
        /// Текущий список жителей для отображения
        /// </summary>
        IEnumerable<Resident> Residents { get; }
        /// <summary>
        /// Индекс выбранной строки в таблице (-1, если ничего не выбрано)
        /// </summary>
        int SelectedResidentIndex { get; }
        /// <summary>
        /// Открывает форму редактирования выбранного жителя
        /// </summary>
        void OpenResidentRedactionForm();

        /// <summary>
        /// Форма загружена (для первичной инициализации)
        /// </summary>
        event EventHandler FormLoad;
        /// <summary>
        /// Нажата кнопка "Открыть"
        /// </summary>
        event EventHandler OpenClicked;
        /// <summary>
        /// Нажата кнопка "Добавить"
        /// </summary>
        event EventHandler AddClicked;
        /// <summary>
        /// Нажата кнопка "Удалить"
        /// </summary>
        event EventHandler DeleteClicked;
        /// <summary>
        /// Нажата кнопка "Назад"
        /// </summary>
        event EventHandler BackClicked;
    }
}
