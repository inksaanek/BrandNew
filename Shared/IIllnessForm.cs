using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Presenter.IViews
{
    public interface IIllnessForm<T> : IShowMessage, IView<T> where T : class
    {
        IEnumerable<Resident> Residents { get; }
        string SelectedIllness { get; }
        /// <summary>
        /// Нажата кнопка "Поиск".
        /// </summary>
        event EventHandler SearchClicked;

        /// <summary>
        /// Нажата кнопка "Назад" (закрыть форму).
        /// </summary>
        event EventHandler BackClicked;

        /// <summary>
        /// Форма загружена (для первичной инициализации).
        /// </summary>
        event EventHandler FormLoad;
    }
}
