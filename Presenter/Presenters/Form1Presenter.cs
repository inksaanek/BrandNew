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
    /// Презентер для главной формы.
    /// </summary>
    /// <summary>
    /// Презентер главного меню.
    /// </summary>
    public class Form1Presenter
    {
        private readonly IForm1<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        public Form1Presenter(IForm1<Resident> view, ILogic logic, IModel<Resident> model)
        {
            _view = view;
            _logic = logic;
            _model = model;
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

        private void OnIllClicked(object sender, EventArgs e)
        {
            IllnessForm form = new IllnessForm();
            new IllnessFormPresenter(form, _logic, _model);
            form.ShowDialog();
        }

        private void OnResidentsClicked(object sender, EventArgs e)
        {
            ResidentsList form = new ResidentsList();
            new ResidentListPresenter(form, _logic, _model);
            form.ShowDialog();
        }

        private void OnViolatorsClicked(object sender, EventArgs e)
        {
            ViolatorsForm form = new ViolatorsForm();
            new ViolatorsFormPresenter(form, _logic, _model);
            form.ShowDialog();
        }

        private void OnDebtorsClicked(object sender, EventArgs e)
        {
            DebtorsForm form = new DebtorsForm();
            new DebtorsFormPresenter(form, _logic, _model);
            form.ShowDialog();
        }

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