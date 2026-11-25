using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter.IViews
{
    public interface IDebtorsForm<T> : IShowMessage, ISoundPlayer, IView<T> where T : class
    {
        IEnumerable<Resident> Residents { get; }

        event EventHandler BackClicked;
        event EventHandler FormLoad;
        event EventHandler RemoveDebtorsClicked;
    }
}
