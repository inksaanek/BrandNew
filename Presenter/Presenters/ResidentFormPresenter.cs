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
    public class ResidentFormPresenter
    {
        private readonly IResidentForm<Resident> _view;
        private readonly Logic _logic;

        public ResidentFormPresenter(IResidentForm<Resident> view, Logic logic)
        {
            _view = view;
            _logic = logic;

            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.DeleteClicked += OnDeleteClicked;
            _view.EditClicked += OnEditClicked;
        }

        private void OnFormLoad(object sender, EventArgs e) { }
        private void OnBackClicked(object sender, EventArgs e) { _view.CloseForm(); }
        private void OnDeleteClicked(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Удалить этого жителя?",
                "Подтверждение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                string em = _logic.DeleteResident(_resident);
                MessageBox.Show(em);
                this.Close();
            }
        }
        private void OnEditClicked(object sender, EventArgs e)
        {
            // вот тут аккуратно посмотри, помоему так не должно быть
            ResidentRedactionForm redactionForm = new ResidentRedactionForm(_logic, _resident);
            redactionForm.ShowDialog();
            FillFields();
        }
    }
}
