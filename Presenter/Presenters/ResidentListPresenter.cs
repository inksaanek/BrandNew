using BusinessLogical;
using EldersResidence;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    public class ResidentListPresenter
    {
        private readonly IResidentListForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        public ResidentListPresenter(IResidentListForm<Resident> view, ILogic logic, IModel<Resident> model)
        {
            _view = view;
            _logic = logic;
            _model = model;
            _model.DataChanged += (IEnumerable<Resident> data) => _view.RedrawForm(data.Select(r => r.ToResidentEventArgs()));
            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.AddClicked += OnAddClicked;
            _view.DeleteClicked += OnDeleteClicked;
            _view.OpenClicked += OnOpenClicked;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            var data = _model.AllItems.Select(r => r.ToResidentEventArgs()).ToList();
            _view.RedrawForm(data);
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            _view.CloseForm();
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            ResidentRedactionForm form = new ResidentRedactionForm(null);
            new ResidentRedactionFormPresenter(form, _logic, _model);
            form.ShowDialog();
            OnFormLoad(this, EventArgs.Empty); 
        }

        private void OnOpenClicked(object sender, EventArgs e)
        {
            int index = _view.SelectedResidentIndex;
            if (index == -1) 
            { 
                _view.ShowMessage("Выберите жителя"); 
                return; 
            }
            var resident = _model.AllItems.ElementAtOrDefault(index);
            if (resident != null)
            {
                ResidentForm form = new ResidentForm(resident);
                new ResidentFormPresenter(form, _logic, _model);
                form.ShowDialog();
                OnFormLoad(this, EventArgs.Empty);
            }
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            int index = _view.SelectedResidentIndex;
            if (index == -1)
            {
                _view.ShowMessage("Выберите жителя в таблице");
                return;
            }
            List<Resident> residents = _model.AllItems.ToList();
            if (index >= residents.Count) 
            { 
                return; 
            }
            Resident resident = residents[index];
            string message = "Удалить жителя " + resident.ResidentParams.LastName + " " + resident.ResidentParams.FirstName + "?";
            bool confirm = _view.Confirm(message, "Подтверждение");
            if (confirm)
            {
                string em = _logic.DeleteResident(resident);
                _view.ShowMessage(em);
            }
        }
    }
}