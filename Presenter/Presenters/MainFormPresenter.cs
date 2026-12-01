using BusinessLogical;
using EldersResidence;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    /// <summary>
    /// Презентер для главной формы
    /// </summary>
    public class MainFormPresenter
    {
        private readonly IMainForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        // Ссылки на формы и их презентеры (создаются в Program.cs)
        private readonly ResidentsList _residentsListForm;
        private readonly ResidentListPresenter _residentsListPresenter;
        private readonly IllnessForm _illnessForm;
        private readonly IllnessFormPresenter _illnessPresenter;
        private readonly ViolatorsForm _violatorsForm;
        private readonly ViolatorsFormPresenter _violatorsPresenter;
        private readonly DebtorsForm _debtorsForm;
        private readonly DebtorsFormPresenter _debtorsPresenter;

        public MainFormPresenter(
            IMainForm<Resident> view, ILogic logic,
            ResidentsList residentsListForm, ResidentListPresenter residentsListPresenter,
            IllnessForm illnessForm, IllnessFormPresenter illnessPresenter,
            ViolatorsForm violatorsForm, ViolatorsFormPresenter violatorsPresenter,
            DebtorsForm debtorsForm, DebtorsFormPresenter debtorsPresenter)
        {
            _view = view;
            _logic = logic;
            _model = logic as IModel<Resident>;


            _residentsListForm = residentsListForm;
            _residentsListPresenter = residentsListPresenter;
            _illnessForm = illnessForm;
            _illnessPresenter = illnessPresenter;
            _violatorsForm = violatorsForm;
            _violatorsPresenter = violatorsPresenter;
            _debtorsForm = debtorsForm;
            _debtorsPresenter = debtorsPresenter;

            _view.FormLoad += OnFormLoad;
            _view.ExitClicked += OnExitClicked;
            _view.IllClicked += OnIllClicked;
            _view.ResidentsClicked += OnResidentsClicked;
            _view.ViolatorsClicked += OnViolatorsClicked;
            _view.DebtorsClicked += OnDebtorsClicked;
            _view.ChargeAllClicked += OnChargeAllClicked;
        }

        private void OnFormLoad(object sender, EventArgs e) { }
        private void OnExitClicked(object sender, EventArgs e) { _view.CloseForm(); }

        private void OnIllClicked(object sender, EventArgs e) => _illnessForm.ShowDialog();
        private void OnResidentsClicked(object sender, EventArgs e) => _residentsListForm.ShowDialog();
        private void OnViolatorsClicked(object sender, EventArgs e) => _violatorsForm.ShowDialog();
        private void OnDebtorsClicked(object sender, EventArgs e) => _debtorsForm.ShowDialog();

        private void OnChargeAllClicked(object sender, EventArgs e)
        {
            string em = _logic.ChargeDaily();
            if (!em.StartsWith("Ошибка"))
            {
                _view.PlaySync("here comes the money.wav");
                _view.Play("money2.wav");
            }
            _view.ShowMessage(em);
        }
    }
}