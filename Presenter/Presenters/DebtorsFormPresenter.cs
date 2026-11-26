using BusinessLogical;
using Model;
using Shared;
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
    /// <summary>
    /// Презентер формы должников.
    /// </summary>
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
            _model.DataChanged += OnDataChanged;
            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.RemoveDebtorsClicked += OnRemoveDebtorsClicked;
        }

        /// <summary>
        /// Обработчик изменения данных в модели
        /// </summary>
        private void OnDataChanged(IEnumerable<Resident> data)
        {
            var debtors = data.Where(r => r.ResidentParams.Balance < 0)
                              .Select(r => r.ToResidentEventArgs())
                              .ToList();
            _view.RedrawForm(debtors);
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            var debtors = _logic.GetDebtors();
            var dtoList = debtors.Select(r => r.ToResidentEventArgs()).ToList();
            _view.RedrawForm(dtoList);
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