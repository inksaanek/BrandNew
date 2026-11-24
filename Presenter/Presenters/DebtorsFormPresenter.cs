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
        private readonly Logic _logic;

        public DebtorsFormPresenter(IDebtorsForm<Resident> view, Logic logic)
        {
            _view = view;
            _logic = logic;

            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.RemoveDebtorsClicked += OnRemoveDebtorsClicked;
        }

        private void OnFormLoad(object sender, EventArgs e) { _view.RedrawForm(); }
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
                soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "yay.wav");
                soundPlayer.Play();
                RefreshGrid();
                MessageBox.Show("Все должники успешно выселены!");
            }
            else { RefreshGrid(); MessageBox.Show("Должников нет!"); }
        }
    }
}
