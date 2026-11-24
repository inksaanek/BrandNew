using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Presenter.IViews
{
    public interface IResidentRedactionForm<T> : IShowMessage, IView<T> where T : class
    {
        Resident Resident { get; }

        event EventHandler FormLoad;
        event EventHandler SaveClicked;
        event EventHandler CancelClicked;

        event EventHandler AddIllnessClicked;
        event EventHandler DeleteIllnessClicked;

        event EventHandler AddWarningClicked;
        event EventHandler DeleteWarningClicked;

        void DisplayWarnings(IEnumerable<string> warnings);
        void DisplayIllnesses(IEnumerable<string> illnesses);
        void DisplayHealth(int health);

        int GetSelectedWarningIndex();
        int GetSelectedIllnessIndex();
        void ClearWarningInput();
        void ClearIllnessInput();
    }
}
