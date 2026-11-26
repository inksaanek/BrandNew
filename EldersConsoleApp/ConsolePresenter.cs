using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldersConsoleApp
{
    public class ConsolePresenter
    {
        private readonly IForm1<Resident> _view;
        private readonly ILogic _logic;

        public ConsolePresenter(IForm1<Resident> view, ILogic logic, IModel<Resident> model)
        {
            _view = view;
            _logic = logic;

            _view.ExitClicked += OnExitClicked;
            _view.IllClicked += OnIllClicked;
            _view.ResidentsClicked += OnResidentsClicked;
            _view.ViolatorsClicked += OnViolatorsClicked;
            _view.DebtorsClicked += OnDebtorsClicked;
            _view.ChargeAllClicked += OnChargeAllClicked;
        }

        private void OnExitClicked(object sender, EventArgs e) => _view.CloseForm();
        private void OnIllClicked(object sender, EventArgs e) => ConsoleLogic.IllnessSearch();
        private void OnResidentsClicked(object sender, EventArgs e) => ConsoleLogic.ResidentsMenu();
        private void OnViolatorsClicked(object sender, EventArgs e) => ConsoleLogic.ViolatorsSearch();
        private void OnDebtorsClicked(object sender, EventArgs e) => ConsoleLogic.DebtorsList();

        private void OnChargeAllClicked(object sender, EventArgs e)
        {
            // В реальном коде тут нужен вызов Confirm, но для примера просто вызываем
            string msg = _logic.ChargeDaily();
            _view.ShowMessage(msg);
        }
    }
}