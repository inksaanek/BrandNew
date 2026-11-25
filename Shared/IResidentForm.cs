using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using Model;

namespace Presenter.IViews
{
    public interface IResidentForm<T> : IShowMessage, IDialog, IView<T> where T : class
    {
        Resident Resident { get; }

        event EventHandler EditClicked;

        /// <summary>
        /// Нажата кнопка "Назад" (закрыть форму).
        /// </summary>
        event EventHandler BackClicked;

        /// <summary>
        /// Нажата кнопка "Удалить".
        /// </summary>
        event EventHandler DeleteClicked;

        /// <summary>
        /// Форма загружена (для первичной инициализации).
        /// </summary>
        event EventHandler FormLoad;

        void OpenResidentForm();
    }
}
