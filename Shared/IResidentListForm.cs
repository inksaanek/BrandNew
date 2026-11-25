using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using Model;

namespace Presenter.IViews
{
    public interface IResidentListForm<T> : IShowMessage, IDialog, IView<T> where T : class
    {
        IEnumerable<Resident> Residents { get; }
        int SelectedResidentIndex { get; }
        void OpenResidentRedactioForm();

        event EventHandler FormLoad;
        event EventHandler OpenClicked;
        event EventHandler AddClicked;
        event EventHandler DeleteClicked;
        event EventHandler BackClicked;
    }
}
