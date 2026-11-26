using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using Model;

namespace Shared
{
    /// <summary>
    /// Интерфейс для формы с отображением характеристик сущности
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IResidentForm<T> : IShowMessage, IDialog, IView<T> where T : class
    {
        /// <summary>
        /// Текущий житель, с которым работает форма (null, если создаётся новый)
        /// </summary>
        Resident Resident { get; }

        /// <summary>
        /// Нажата кнопка "Редактировать"
        /// </summary>
        event EventHandler EditClicked;

        /// <summary>
        /// Нажата кнопка "Назад" 
        /// </summary>
        event EventHandler BackClicked;

        /// <summary>
        /// Нажата кнопка "Удалить"
        /// </summary>
        event EventHandler DeleteClicked;

        /// <summary>
        /// Форма загружена (для первичной инициализации)
        /// </summary>
        event EventHandler FormLoad;

        /// <summary>
        /// Открывает форму ResidentForm
        /// </summary>
        void OpenResidentForm();
    }
}
