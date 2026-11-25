using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Presenter.IViews
{
    public interface IForm1<T> : IShowMessage, ISoundPlayer, IView<T> where T : class
    {
        event EventHandler ResidentsClicked;
        event EventHandler IllClicked;
        event EventHandler ViolatorsClicked;
        event EventHandler DebtorsClicked;
        event EventHandler ChargeAllClicked;
        event EventHandler ExitClicked;
        event EventHandler FormLoad;

        void OpenIllnessForm();
        void OpenDebtorsForm();
        void OpenViolatorsForm();
        void OpenResidentListForm();

    }
}
