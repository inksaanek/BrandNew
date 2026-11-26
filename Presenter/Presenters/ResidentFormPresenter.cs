using BusinessLogical;
using EldersResidence;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presenter
{
    public class ResidentFormPresenter
    {
        private readonly IResidentForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        public ResidentFormPresenter(IResidentForm<Resident> view, ILogic logic, IModel<Resident> model)
        {
            _view = view;
            _logic = logic;
            _model = model;
            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.DeleteClicked += OnDeleteClicked;
            _view.EditClicked += OnEditClicked;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            if (_view.Resident != null)
            {
                _view.RedrawForm(new List<ResidentEventArgs> { _view.Resident.ToResidentEventArgs() });
            }
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            _view.CloseForm();
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirm = _view.Confirm("Удалить этого жителя?", "Подтверждение");
            if (confirm)
            {
                string em = _logic.DeleteResident(_view.Resident);
                _view.ShowMessage(em);
                _view.CloseForm();
            }
        }

        private void OnEditClicked(object sender, EventArgs e)
        {
            ResidentRedactionForm form = new ResidentRedactionForm(_view.Resident);
            new ResidentRedactionFormPresenter(form, _logic, _model);
            form.ShowDialog();
            OnFormLoad(this, EventArgs.Empty);
        }
    }
}