using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    public class ResidentRedactionFormPresenter
    {
        private readonly IResidentRedactionForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        public ResidentRedactionFormPresenter(IResidentRedactionForm<Resident> view, ILogic logic, IModel<Resident> model)
        {
            _view = view;
            _logic = logic;
            _model = model;
            _model.DataChanged += (IEnumerable<Resident> data) => _view.RedrawForm(data.Select(r => r.ToResidentEventArgs()));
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
            if (_view.Resident == null) { return; }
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
            var warnings = _view.Resident?.ResidentParams?.Warnings;
            if (warnings != null)
            {
                List<string> displayWarnings = new List<string>();
                foreach (var w in warnings)
                {
                    string typeText = w.warningType == Warning.WarningType.DisciplinaryOffense ? "Дисциплинарный проступок" : "Антисанитария";
                    displayWarnings.Add(typeText + ": " + w.Message);
                }
                _view.DisplayWarnings(displayWarnings);
            }

            var illnesses = _view.Resident?.ResidentParams?.HealthPrescriptions;
            if (illnesses != null)
            {
                var displayIllnesses = illnesses.Select(kvp => $"{kvp.Key}: {kvp.Value}");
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

            var original = _logic.Residents.FirstOrDefault(r => r.Id == _view.Resident.Id) ?? _logic.Residents.FirstOrDefault(r => r == _view.Resident);

            if (original != null)
            {
                original.ResidentParams.FirstName = _view.FirstName;
                original.ResidentParams.LastName = _view.LastName;
                original.ResidentParams.Patronymic = _view.Patronymic;
                original.ResidentParams.Age = _view.Age;
                original.ResidentParams.RoomNumber = _view.RoomNumber;
                original.ResidentParams.Balance = _view.Balance;

                int index = _logic.Residents.IndexOf(original);

                if (index != -1)
                {
                    _logic.UpdateResidentParatemer("firstname", index, _view.FirstName);
                    _view.ShowMessage("Изменения сохранены");
                }
            }
            else
            {
                _view.ShowMessage("Ошибка: Житель не найден в кэше");
            }

            _view.CloseForm();
        }

        private void OnAddIllnessClicked(object sender, EventArgs e)
        {
            if (_view.Resident == null) { _view.ShowMessage("Сначала сохраните жителя"); return; }
            if (string.IsNullOrWhiteSpace(_view.TreatmentInput)) { _view.ShowMessage("Введите лечение"); return; }

            string value = _view.SelectedIllness + "*" + _view.TreatmentInput;

            int index = -1;
            var residents = _logic.Residents;
            for (int i = 0; i < residents.Count; i++) { if (residents[i].Id == _view.Resident.Id || residents[i] == _view.Resident) { index = i; break; } }

            if (index != -1)
            {
                string em = _logic.UpdateResidentParatemer("healthprescriptions", index, value);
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

            int index = -1;
            var residents = _logic.Residents;
            for (int i = 0; i < residents.Count; i++) { if (residents[i].Id == _view.Resident.Id || residents[i] == _view.Resident) { index = i; break; } }

            if (index != -1)
            {
                string em = _logic.UpdateResidentParatemer("warnings", index, value);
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

            int index = -1;
            var residents = _logic.Residents;
            for (int i = 0; i < residents.Count; i++) { if (residents[i].Id == _view.Resident.Id || residents[i] == _view.Resident) { index = i; break; } }

            if (index != -1)
            {
                string em = _logic.UpdateResidentParatemer("healthprescriptions", index, value);
                _view.ShowMessage(em);
                RefreshLists();
            }
        }

        private void OnDeleteWarningClicked(object sender, EventArgs e)
        {
            int selectedIdx = _view.GetSelectedWarningIndex();
            if (_view.Resident == null || selectedIdx == -1) return;

            Warning warningToRemove = _view.Resident.ResidentParams.Warnings[selectedIdx];
            string value = $"{warningToRemove.warningType}*{warningToRemove.Message}-1";

            int index = -1;
            var residents = _logic.Residents;
            for (int i = 0; i < residents.Count; i++) { if (residents[i].Id == _view.Resident.Id || residents[i] == _view.Resident) { index = i; break; } }

            if (index != -1)
            {
                string em = _logic.UpdateResidentParatemer("warnings", index, value);
                _view.ShowMessage(em);
                RefreshLists();
            }
        }
    }
}