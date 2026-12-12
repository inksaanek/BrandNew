using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfViewModel
{
    public class ResidentRedactionViewModel : BaseViewModel
    {
        private List<string> AvailableWarningTypes = Dictionaries.WarningTypes;
        private List<string> AvailableIllnesses = Dictionaries.Illnesses;

        private readonly ILogic _logic;
        public ResidentEventArgs Resident { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Patronymic { get; }
        public int Age { get; }
        public int RoomNumber { get; }
        public int Balance { get; }
        public int Health { get; }



        

        public ICommand UpNumericAge { get; }
        public ICommand DownNumericAge { get; }
        public ICommand UpNumericRoom { get; }
        public ICommand DownNumericRoom { get; }
        public ICommand UpNumericBalance { get; }
        public ICommand DownNumericBalance { get; }


        public ICommand AddWarning { get; }
        public ICommand RemoveWarning { get; }
        public ICommand AddIllness { get; }
        public ICommand RemoveIllness { get; }


        public ICommand Save { get; }
        public ICommand Cancel { get; }


        public ResidentRedactionViewModel(ILogic logic, ViewModelManager viewModelManager, ResidentEventArgs residentEventArgs) : base(viewModelManager)
        {
            Resident = residentEventArgs;
            _logic = logic;

            UpNumericAge = new RelayCommand(OnUpNumericAge);
            DownNumericAge = new RelayCommand(OnDownNumericAge);
            UpNumericRoom = new RelayCommand(OnUpNumericRoom);
            DownNumericRoom = new RelayCommand(OnDownNumericRoom);
            UpNumericBalance = new RelayCommand(OnUpNumericBalance);
            DownNumericBalance = new RelayCommand(OnDownNumericBalance);
            AddWarning = new RelayCommand(OnAddWarning);
            RemoveWarning = new RelayCommand(OnRemoveWarning);
            AddIllness = new RelayCommand(OnAddIllness);
            RemoveIllness = new RelayCommand(OnRemoveIllness);
            Save = new RelayCommand(OnSave);
            Cancel = new RelayCommand(OnCancel);
        }

        private void OnCancel() { _viewModelManager.CloseViewModel(this); }

        private void OnSave()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                _viewModelManager.MessageService.ShowMessage("Имя и фамилия обязательны");
                return; 
            }

            if (Resident == null)
            {
                List<Warning> warnings = new List<Warning>();
                ResidentParams rp = new ResidentParams(FirstName, LastName, Patronymic, Age, RoomNumber, Balance, 100, warnings);
                string em = _logic.CreateResident(rp);
                _viewModelManager.MessageService.ShowMessage(em);
                _viewModelManager.CloseViewModel(this);
                return;
            }

            Resident original = _logic.Residents.FirstOrDefault(r => r.Id == Resident.Id);

            if (original != null)
            {
                int index = _logic.Residents.IndexOf(original);

                _logic.UpdateResidentParameter("firstname", index, Resident.FirstName);
                _logic.UpdateResidentParameter("lastname", index, Resident.LastName);
                _logic.UpdateResidentParameter("patronymic", index, Resident.Patronymic);
                _logic.UpdateResidentParameter("age", index, Resident.Age);
                _logic.UpdateResidentParameter("roomnumber", index, Resident.RoomNumber);
                _logic.UpdateResidentParameter("balance", index, Resident.Balance);
            }

            _viewModelManager.MessageService.ShowMessage("Изменения сохранены");
            _viewModelManager.CloseViewModel(this);
        }

        //private void OnAddIllnessClicked(object sender, EventArgs e)
        //{
        //    if (_view.Resident == null) { _view.ShowMessage("Сначала сохраните жителя"); return; }
        //    if (string.IsNullOrWhiteSpace(_view.TreatmentInput)) { _view.ShowMessage("Введите лечение"); return; }

        //    string value = _view.SelectedIllness + "*" + _view.TreatmentInput;
        //    int index = _logic.Residents.IndexOf(_view.Resident);

        //    if (index != -1)
        //    {
        //        string em = _logic.UpdateResidentParameter("healthprescriptions", index, value);
        //        _view.ShowMessage(em);
        //        _view.ClearIllnessInput();
        //        RefreshLists();
        //    }
        //}

        //private void OnAddWarningClicked(object sender, EventArgs e)
        //{
        //    if (_view.Resident == null) { _view.ShowMessage("Сначала сохраните жителя"); return; }
        //    if (string.IsNullOrWhiteSpace(_view.WarningMessageInput)) { _view.ShowMessage("Введите сообщение предупреждения"); return; }

        //    string type = _view.SelectedWarningType == "Дисциплинарные нарушения" ? Warning.WarningType.DisciplinaryOffense.ToString() : Warning.WarningType.AntiSanitation.ToString();
        //    string value = type + "*" + _view.WarningMessageInput;
        //    int index = _logic.Residents.IndexOf(_view.Resident);

        //    if (index != -1)
        //    {
        //        string em = _logic.UpdateResidentParameter("warnings", index, value);
        //        _view.ShowMessage(em);
        //        _view.ClearWarningInput();
        //        RefreshLists();
        //    }
        //}

        //private void OnCancelClicked(object sender, EventArgs e) => _view.CloseForm();

        

        //private void OnDeleteWarningClicked(object sender, EventArgs e)
        //{
        //    int selectedIdx = _view.GetSelectedWarningIndex();
        //    if (_view.Resident == null || selectedIdx == -1) return;

        //    Warning warningToRemove = _view.Resident.ResidentParams.Warnings[selectedIdx];
        //    string value = string.Format("{0}*{1}-1", warningToRemove.warningType, warningToRemove.Message);
        //    int index = _logic.Residents.IndexOf(_view.Resident);

        //    if (index != -1)
        //    {
        //        string em = _logic.UpdateResidentParameter("warnings", index, value);
        //        _view.ShowMessage(em);
        //        RefreshLists();
        //    }
        //}

        private void OnRemoveIllness()
        {
            int selectedIdx = _view.GetSelectedIllnessIndex();
            if (Resident == null || selectedIdx == -1) return;

            string selectedIllness = _view.SelectedIllness;
            if (string.IsNullOrEmpty(selectedIllness)) return;

            string value = selectedIllness.Replace(": ", "*") + "-1";
            int index = _logic.Residents.IndexOf(_view.Resident);

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("healthprescriptions", index, value);
                _view.ShowMessage(em);
                RefreshLists();
            }
        }

        private void OnAddIllness() { }

        private void OnRemoveWarning()
        {
            
        }

        private void OnAddWarning()
        {
            
        }

        private void OnDownNumericBalance()
        {
            
        }

        private void OnUpNumericBalance()
        {
            
        }

        private void OnDownNumericRoom()
        {
            
        }

        private void OnUpNumericRoom()
        {
            
        }

        private void OnDownNumericAge()
        {
            
        }

        private void OnUpNumericAge()
        {
            
        }
    }
}
