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
using Presenter.IViews;

namespace Presenter
{
    public class ViolatorsFormPresenter
    {
        private readonly IViolatorsForm<Resident> _view;
        private readonly Logic _logic;
        private string _currentMode = "";
        public ViolatorsFormPresenter(IViolatorsForm<Resident> view, Logic logic)
        {
            _view = view;
            _logic = logic;

            _view.SearchClicked += OnSearchButtonClicked;
            _view.BackClicked += OnBackButtonClicked;
            _view.RemoveViolatorsClicked += OnRemoveRuleViolatorsClicked;
            _view.FormLoad += OnFormLoad;
        }
        private void OnFormLoad(object sender, EventArgs e)
        {
            _view.RedrawForm(...);
        }
        private void OnRemoveRuleViolatorsClicked(object sender, EventArgs e)
        {
            List<Resident> ruleViolators = new List<Resident>();
            if (_currentMode == "Дисциплинарные нарушения")
            {
                ruleViolators = _logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense);
            }
            else if (_currentMode == "Антисанитария")
            {
                ruleViolators = _logic.GetRuleViolators(Warning.WarningType.AntiSanitation);
            }
            else
            {
                ruleViolators = _logic.GetRuleViolators();
            }
            foreach (Resident ruleViolator in ruleViolators)
            {
                _logic.DeleteResident(ruleViolator);
            }
            if (ruleViolators.Count > 0)
            {
                soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "yay.wav");
                soundPlayer.Play();
                _view.RedrawForm();
                MessageBox.Show("Все нарушители успешно выселены!");
            }
            else { _view.RedrawForm(); _view.ShowMessage("Нарушителей нет!"); }
            _currentMode = "";
            _view.RedrawForm();
        }
        private void OnBackButtonClicked(object sender, EventArgs e)
        {
            _view.CloseForm();
        }
        private void OnSearchButtonClicked(object sender, EventArgs e)
        {
            dataGridViewViolators.Rows.Clear();

            if (comboBoxType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип");
                return;
            }
            mode = comboBoxType.SelectedItem.ToString();
            List<Resident> violators;
            if (_currentMode == "Дисциплинарные нарушения")
            {
                violators = _logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense);
            }
            else if (_currentMode == "Антисанитария")
            {
                violators = _logic.GetRuleViolators(Warning.WarningType.AntiSanitation);
            }
            else
            {
                violators = _logic.GetRuleViolators();
            }
            for (int i = 0; i < violators.Count; i++)
            {
                ResidentParams rp = violators[i].ResidentParams;
                dataGridViewViolators.Rows.Add(
                    rp.FirstName,
                    rp.LastName,
                    rp.Patronymic,
                    rp.Age,
                    rp.RoomNumber,
                    rp.Warnings.Count);
            }
            if (violators.Count == 0)
            {
                MessageBox.Show("Нарушителей не найдено");
            }
        }
    }
}
