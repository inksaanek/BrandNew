using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    /// <summary>
    /// Презентер формы редактирования сущности
    /// </summary>
    public class ResidentRedactionFormPresenter
    {
        private readonly IResidentRedactionForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        public ResidentRedactionFormPresenter(IResidentRedactionForm<Resident> view, ILogic logic)
        {
            _view = view;
            _logic = logic;
            _model = logic as IModel<Resident>;

            _view.FormLoad += OnFormLoad;
            _view.SaveClicked += OnSaveClicked;
            _view.CancelClicked += OnCancelClicked;
            _view.AddIllnessClicked += OnAddIllnessClicked;
            _view.AddWarningClicked += OnAddWarningClicked;
            _view.DeleteIllnessClicked += OnDeleteIllnessClicked;
            _view.DeleteWarningClicked += OnDeleteWarningClicked;
        }

        private void OnFormLoad(object sender, EventArgs e) => UpdateViewData();

        private void UpdateViewData()
        {
            if (_view.Resident == null) return;
            ResidentParams rp = _view.Resident.ResidentParams;

            ResidentEventArgs dto = new ResidentEventArgs
            {
                FirstName = rp.FirstName,
                LastName = rp.LastName,
                Patronymic = rp.Patronymic,
                Age = rp.Age,
                RoomNumber = rp.RoomNumber,
                Balance = rp.Balance,
                Health = rp.Health
            };
            _view.RedrawForm(new List<ResidentEventArgs> { dto });
            RefreshLists();
        }

        private void RefreshLists()
        {
            List<Warning> warnings = _view.Resident?.ResidentParams?.Warnings;
            if (warnings != null)
            {
                List<string> displayWarnings = new List<string>();
                foreach (Warning w in warnings)
                {
                    string typeText = w.warningType == Warning.WarningType.DisciplinaryOffense ? "Дисциплинарный проступок" : "Антисанитария";
                    displayWarnings.Add(typeText + ": " + w.Message);
                }
                _view.DisplayWarnings(displayWarnings);
            }

            Dictionary<string, string> illnesses = _view.Resident?.ResidentParams?.HealthPrescriptions;
            if (illnesses != null)
            {
                List<string> displayIllnesses = illnesses.Select(kvp => string.Format("{0}: {1}", kvp.Key, kvp.Value)).ToList();
                _view.DisplayIllnesses(displayIllnesses);
                _view.DisplayHealth(_view.Resident.ResidentParams.Health);
            }
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_view.FirstName) || string.IsNullOrWhiteSpace(_view.LastName))
            {
                _view.ShowMessage("Имя и фамилия обязательны");
                return;
            }

            if (_view.Resident == null)
            {
                List<Warning> warnings = new List<Warning>();
                ResidentParams rp = new ResidentParams(_view.FirstName, _view.LastName, _view.Patronymic, _view.Age, _view.RoomNumber, _view.Balance, 100, warnings);
                string em = _logic.CreateResident(rp);
                _view.ShowMessage(em);
                _view.CloseForm();
                return;
            }

            int index = _logic.Residents.IndexOf(_view.Resident);

            if (index != -1)
            {
                _logic.UpdateResidentParameter("firstname", index, _view.FirstName);
                _logic.UpdateResidentParameter("lastname", index, _view.LastName);
                _logic.UpdateResidentParameter("patronymic", index, _view.Patronymic);
                _logic.UpdateResidentParameter("age", index, _view.Age);
                _logic.UpdateResidentParameter("roomnumber", index, _view.RoomNumber);
                _logic.UpdateResidentParameter("balance", index, _view.Balance);
                _view.ShowMessage("Изменения сохранены");
            }
            _view.CloseForm();
        }

        private void OnAddIllnessClicked(object sender, EventArgs e)
        {
            if (_view.Resident == null) { _view.ShowMessage("Сначала сохраните жителя"); return; }
            if (string.IsNullOrWhiteSpace(_view.TreatmentInput)) { _view.ShowMessage("Введите лечение"); return; }

            string value = _view.SelectedIllness + "*" + _view.TreatmentInput;
            int index = _logic.Residents.IndexOf(_view.Resident);

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("healthprescriptions", index, value);
                _view.ShowMessage(em);
                _view.ClearIllnessInput();
                RefreshLists();
            }
        }

        private void OnAddWarningClicked(object sender, EventArgs e)
        {
            if (_view.Resident == null) { _view.ShowMessage("Сначала сохраните жителя"); return; }
            if (string.IsNullOrWhiteSpace(_view.WarningMessageInput)) { _view.ShowMessage("Введите сообщение предупреждения"); return; }

            string type = _view.SelectedWarningType == "Дисциплинарные нарушения" ? Warning.WarningType.DisciplinaryOffense.ToString() : Warning.WarningType.AntiSanitation.ToString();
            string value = type + "*" + _view.WarningMessageInput;
            int index = _logic.Residents.IndexOf(_view.Resident);

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("warnings", index, value);
                _view.ShowMessage(em);
                _view.ClearWarningInput();
                RefreshLists();
            }
        }

        private void OnCancelClicked(object sender, EventArgs e) => _view.CloseForm();

        private void OnDeleteIllnessClicked(object sender, EventArgs e)
        {
            int selectedIdx = _view.GetSelectedIllnessIndex();
            if (_view.Resident == null || selectedIdx == -1) return;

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

        private void OnDeleteWarningClicked(object sender, EventArgs e)
        {
            int selectedIdx = _view.GetSelectedWarningIndex();
            if (_view.Resident == null || selectedIdx == -1) return;

            Warning warningToRemove = _view.Resident.ResidentParams.Warnings[selectedIdx];
            string value = string.Format("{0}*{1}-1", warningToRemove.warningType, warningToRemove.Message);
            int index = _logic.Residents.IndexOf(_view.Resident);

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("warnings", index, value);
                _view.ShowMessage(em);
                RefreshLists();
            }
        }
    }
}