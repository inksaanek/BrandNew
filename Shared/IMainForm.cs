using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Shared
{
    /// <summary>
    /// Интерфейс для главной формы (landing)
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IMainForm<T> : IShowMessage, ISoundPlayer, IView<T> where T : class
    {
        /// <summary>
        /// Нажата кнопка "Жители"
        /// </summary>
        event EventHandler ResidentsClicked;
        /// <summary>
        /// Нажата кнопка "Бољные"
        /// </summary>
        event EventHandler IllClicked;
        /// <summary>
        /// Нажата кнопка "Нарушители"
        /// </summary>
        event EventHandler ViolatorsClicked;
        /// <summary>
        /// Нажата кнопка "Должники"
        /// </summary>
        event EventHandler DebtorsClicked;
        /// <summary>
        /// Нажата кнопка "Списать аренду за день"
        /// </summary>
        event EventHandler ChargeAllClicked;
        /// <summary>
        /// Нажата кнопка "Выход"
        /// </summary>
        event EventHandler ExitClicked;
        /// <summary>
        /// Форма загружена (для первичной инициализации)
        /// </summary>
        event EventHandler FormLoad;


        /// <summary>
        /// Открывает форму "Бољные"
        /// </summary>
        void OpenIllnessForm();
        /// <summary>
        /// Открывает форму "Должники"
        /// </summary>
        void OpenDebtorsForm();
        /// <summary>
        /// Открывает форму "Нарушители"
        /// </summary>
        void OpenViolatorsForm();
        /// <summary>
        /// Открывает форму "Жильцы"
        /// </summary>
        void OpenResidentListForm();

    }
}