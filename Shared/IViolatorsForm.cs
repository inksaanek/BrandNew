using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presenter.IViews
{
    public interface IViolatorsForm<T> : IShowMessage, ISoundPlayer, IView<T> where T : class
    {
        IEnumerable<Resident> Residents { get; }
        string SelectedMode { get; }
        void PlaySound(string soundPath);
        void CloseForm();
        /// <summary>
        /// Нажата кнопка "Поиск".
        /// </summary>
        event EventHandler SearchClicked;

        /// <summary>
        /// Нажата кнопка "Назад" (закрыть форму).
        /// </summary>
        event EventHandler BackClicked;

        /// <summary>
        /// Нажата кнопка "Выселить нарушителей".
        /// </summary>
        event EventHandler RemoveViolatorsClicked;

        /// <summary>
        /// Форма загружена (для первичной инициализации).
        /// </summary>
        event EventHandler FormLoad;
    }
}
