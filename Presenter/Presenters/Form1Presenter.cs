using BusinessLogical;
using EldersResidence;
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

            _model.DataChanged += (IEnumerable<Resident> data) => _view.RedrawForm(data.Select(r => r.ToResidentEventArgs()));

            _view.FormLoad += OnFormLoad;
            _view.ExitClicked += OnExitClicked;

            _view.IllClicked += OnIllClicked;
            _view.ResidentsClicked += OnResidentsClicked;
            _view.ViolatorsClicked += OnViolatorsClicked;
            _view.DebtorsClicked += OnDebtorsClicked;

            _view.ChargeAllClicked += OnChargeAllClicked;
        }

        private void OnFormLoad(object sender, EventArgs e)
        { 
            _view.RedrawForm(new List<ResidentEventArgs>());
        }
        private void OnExitClicked(object sender, EventArgs e)
        {
            _view.CloseForm();
        }
        private void OnIllClicked(object sender, EventArgs e)
        {
            _view.OpenIllnessForm();
        }
        private void OnResidentsClicked(object sender, EventArgs e)
        {
            _view.OpenResidentListForm();
        }
        private void OnViolatorsClicked(object sender, EventArgs e)
        {
            _view.OpenViolatorsForm();
        }
        private void OnDebtorsClicked(object sender, EventArgs e)
        {
            _view.OpenDebtorsForm();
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
