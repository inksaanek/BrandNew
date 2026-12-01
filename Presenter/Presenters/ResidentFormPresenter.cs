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
    /// <summary>
    /// Презентер формы просмотра сущности
    /// </summary>
    public class ResidentFormPresenter
    {
        private readonly IResidentForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;
        private readonly ResidentRedactionForm _redactionForm;

        public ResidentFormPresenter(
            IResidentForm<Resident> view, ILogic logic,
            ResidentRedactionForm redactionForm)
        {
            _view = view;
            _logic = logic;
            _model = logic as IModel<Resident>;
            _redactionForm = redactionForm;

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

        private void OnBackClicked(object sender, EventArgs e) => _view.CloseForm();

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_view.Confirm("Удалить этого жителя?", "Подтверждение"))
            {
                string em = _logic.DeleteResident(_view.Resident);
                _view.ShowMessage(em);
                _view.CloseForm();
            }
        }

        private void OnEditClicked(object sender, EventArgs e)
        {
            _redactionForm.SetResident(_view.Resident);
            _redactionForm.ShowDialog();
            OnFormLoad(this, EventArgs.Empty);
        }
    }
}