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
        string FirstName { get; }
        string LastName { get; }
        string Patronymic { get; }
        int Age { get; }
        int RoomNumber { get; }
        int Balance { get; }
        string SelectedIllness { get; }
        string TreatmentInput { get; }
        string SelectedWarningType { get; }
        string WarningMessageInput { get; }
        int GetSelectedWarningIndex();
        int GetSelectedIllnessIndex();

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
        void ClearWarningInput();
        void ClearIllnessInput();
    }
}
