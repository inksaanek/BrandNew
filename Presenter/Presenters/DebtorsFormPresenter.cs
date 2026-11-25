using BusinessLogical;
using Model;
using Presenter.IViews;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presenter
{
    public class DebtorsFormPresenter
    {
        private readonly IDebtorsForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;
        public DebtorsFormPresenter(IDebtorsForm<Resident> view, ILogic logic, IModel<Resident> model)
        {
            _view = view;
            _logic = logic;
            _model = model;

            _model.DataChanged += (IEnumerable<Resident> data) => _view.RedrawForm(data.Select(r => r.ToResidentEventArgs()));

            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.RemoveDebtorsClicked += OnRemoveDebtorsClicked;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            _view.RedrawForm(new List<ResidentEventArgs>());
        }
        private void OnBackClicked(object sender, EventArgs e) 
        {
            _view.CloseForm();
        }
        private void OnRemoveDebtorsClicked(object sender, EventArgs e) 
        {
            List<Resident> debtors = _logic.GetDebtors();
            foreach (Resident debtor in debtors)
            {
                _logic.DeleteResident(debtor);
            }
            if (debtors.Count > 0)
            {
                _view.Play("yay.wav");
                _view.ShowMessage("Все должники успешно выселены!");
            }
            else 
            {
                _view.ShowMessage("Должников нет!"); 
            }
        }
    }
}
