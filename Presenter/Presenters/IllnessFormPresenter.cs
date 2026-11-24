using BusinessLogical;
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
    public class IllnessFormPresenter
    {
        private readonly IIllnessForm<Resident> _view;
        private readonly Logic _logic;

        public IllnessFormPresenter(IIllnessForm<Resident> view, Logic logic) 
        {
            _view = view;
            _logic = logic;

            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.SearchClicked += OnSearchClicked;
        }

        private void OnFormLoad(object sender, EventArgs e) { }
        private void OnBackClicked(object sender, EventArgs e) { _view.CloseForm(); }
        private void OnSearchClicked(object sender, EventArgs e)
        {
            dataGridViewIll.Rows.Clear();
            if (comboBoxIllness.SelectedItem == null)
            {
                MessageBox.Show("Выберите болезнь");
                return;
            }
            string illness = comboBoxIllness.SelectedItem.ToString();
            List<Resident> sick = _logic.GetIllResidents(illness);
            for (int i = 0; i < sick.Count; i++)
            {
                ResidentParams rp = sick[i].ResidentParams;
                dataGridViewIll.Rows.Add(
                    rp.FirstName,
                    rp.LastName,
                    rp.Patronymic,
                    rp.Age,
                    rp.RoomNumber,
                    rp.Health);
            }
            if (sick.Count == 0)
            {
                MessageBox.Show("Больных с такой болезнью не найдено");
            }
        }
    }
}
