using BusinessLogical;
using EldersResidence;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    /// <summary>
    /// Презентер для списка сущностей
    /// </summary>
    public class ResidentListPresenter
    {
        private readonly IResidentListForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        private readonly ResidentForm _residentForm;
        private readonly ResidentFormPresenter _residentPresenter;
        private readonly ResidentRedactionForm _redactionForm;
        private readonly ResidentRedactionFormPresenter _redactionPresenter;

        public ResidentListPresenter(
            IResidentListForm<Resident> view, ILogic logic,
            ResidentForm residentForm, ResidentFormPresenter residentPresenter,
            ResidentRedactionForm redactionForm, ResidentRedactionFormPresenter redactionPresenter)
        {
            _view = view;
            _logic = logic;
            _model = logic as IModel<Resident>;

            _residentForm = residentForm;
            _residentPresenter = residentPresenter;
            _redactionForm = redactionForm;
            _redactionPresenter = redactionPresenter;

            _model.DataChanged += OnDataChanged;
            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.AddClicked += OnAddClicked;
            _view.DeleteClicked += OnDeleteClicked;
            _view.OpenClicked += OnOpenClicked;
        }

        private void OnDataChanged(IEnumerable<Resident> data)
        {
            _view.RedrawForm(data.Select(r => r.ToResidentEventArgs()).ToList());
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            OnDataChanged(_model.AllItems);
        }

        private void OnBackClicked(object sender, EventArgs e) => _view.CloseForm();

        private void OnAddClicked(object sender, EventArgs e)
        {
            _redactionForm.SetResident(null);
            _redactionForm.ShowDialog();
        }

        private void OnOpenClicked(object sender, EventArgs e)
        {
            int index = _view.SelectedResidentIndex;
            if (index == -1) { _view.ShowMessage("Выберите жителя"); return; }

            Resident resident = _model.AllItems.ElementAtOrDefault(index);
            if (resident != null)
            {
                _residentForm.SetResident(resident);
                _residentForm.ShowDialog();
            }
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            int index = _view.SelectedResidentIndex;
            if (index == -1) { _view.ShowMessage("Выберите жителя в таблице"); return; }

            Resident resident = _model.AllItems.ElementAtOrDefault(index);
            if (resident == null) return;

            string message = string.Format("Удалить жителя {0} {1}?", resident.ResidentParams.LastName, resident.ResidentParams.FirstName);
            if (_view.Confirm(message, "Подтверждение"))
            {
                string em = _logic.DeleteResident(resident);
                _view.ShowMessage(em);
            }
        }
    }
}