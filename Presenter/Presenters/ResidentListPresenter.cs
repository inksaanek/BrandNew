using BusinessLogical;
using EldersResidence;
using Model;
using Presenter.IViews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            _view.RedrawForm(new List<ResidentEventArgs>());
        }
        private void OnBackClicked(object sender, EventArgs e) 
        {
            _view.CloseForm();
        }
        private void OnAddClicked(object sender, EventArgs e)
        {
            _view.OpenResidentRedactioForm();
        }
        private void OnDeleteClicked(object sender, EventArgs e) 
        {
            int index = _view.SelectedResidentIndex;
            if (index == -1) //В форме сделай чтоб если ниче не выбрано то возвращало -1 в геттер
            {
                _view.ShowMessage("Выберите жителя в таблице");
                return;
            }
            
            List<Resident> residents = _model.GetAll().ToList();
            if (index >= residents.Count) { return; }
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
