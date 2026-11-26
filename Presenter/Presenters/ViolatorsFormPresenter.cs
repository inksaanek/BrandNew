using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    /// <summary>
    /// Презентер формы нарушителей
    /// </summary>
    public class ViolatorsFormPresenter
    {
        private readonly IViolatorsForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;


        private string _currentMode = "";

        /// <summary>
        /// Конструктор презентера формы нарушителей
        /// </summary>
        /// <param name="view">Вьюха</param>
        /// <param name="logic"></param>
        /// <param name="model"></param>
        public ViolatorsFormPresenter(IViolatorsForm<Resident> view, ILogic logic, IModel<Resident> model)
        {
            _view = view;
            _logic = logic;
            _model = model;

            _model.DataChanged += (IEnumerable<Resident> data) => _view.RedrawForm(data.Select(r => r.ToResidentEventArgs()));

            _view.SearchClicked += OnSearchButtonClicked;
            _view.BackClicked += OnBackButtonClicked;
            _view.RemoveViolatorsClicked += OnRemoveRuleViolatorsClicked;
            _view.FormLoad += OnFormLoad;
        }
        private void OnFormLoad(object sender, EventArgs e)
        {
            _view.RedrawForm(new List<ResidentEventArgs>());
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
                _view.Play("yay.wav");
                _view.ShowMessage("Все нарушители успешно выселены!");
            }
            else
            {
                _view.ShowMessage("Нарушителей нет!");
            }
            _currentMode = "";
        }
        private void OnBackButtonClicked(object sender, EventArgs e)
        {
            _view.CloseForm();
        }
        private void OnSearchButtonClicked(object sender, EventArgs e)
        {
            string selectedItem = _view.SelectedItem;

            if (string.IsNullOrEmpty(selectedItem))
            {
                _view.ShowMessage("Выберите тип");
                return;
            }
            _currentMode = selectedItem;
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
            List<ResidentEventArgs> violatorsDto = violators.Select(v => v.ToResidentEventArgs()).ToList();
            if (violators.Count == 0)
            {
                _view.ShowMessage("Нарушителей не найдено");
            }

            _view.RedrawForm(violatorsDto);
        }
    }
}
