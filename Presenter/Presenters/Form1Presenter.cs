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
        private readonly Logic _logic;

        public Form1Presenter(IForm1<Resident> view, Logic logic)
        {
            _view = view;
            _logic = logic;

            _view.FormLoad += OnFormLoad;
            _view.ExitClicked += OnExitClicked;

            _view.IllClicked += OnIllClicked;
            _view.ResidentsClicked += OnResidentsClicked;
            _view.ViolatorsClicked += OnViolatorsClicked;
            _view.DebtorsClicked += OnDebtorsClicked;

            _view.ChargeAllClicked += OnChargeAllClicked;
        }

        private void OnFormLoad(object sender, EventArgs e)
        { }
        private void OnExitClicked(object sender, EventArgs e) { _view.CloseForm(); }
        private void OnIllClicked(object sender, EventArgs e)
        {
            // вот тут аккуратно посмотри, помоему так не должно быть
            IllnessForm illnessForm = new IllnessForm(_logic);
            illnessForm.ShowDialog();
        }
        private void OnResidentsClicked(object sender, EventArgs e)
        {
            // вот тут аккуратно посмотри, помоему так не должно быть
            ResidentsList residentsList = new ResidentsList(_logic);
            residentsList.ShowDialog();
        }
        private void OnViolatorsClicked(object sender, EventArgs e)
        {
            // вот тут аккуратно посмотри, помоему так не должно быть
            ViolatorsForm violatorsForm = new ViolatorsForm(_logic);
            violatorsForm.ShowDialog();
        }
        private void OnDebtorsClicked(object sender, EventArgs e)
        {
            // вот тут аккуратно посмотри, помоему так не должно быть
            DebtorsForm debtorsForm = new DebtorsForm(_logic);
            debtorsForm.ShowDialog();
        }
        private void OnChargeAllClicked(object sender, EventArgs e)
        {
            string em = _logic.ChargeDaily();
            soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "here comes the money.wav");
            if (!em.StartsWith("Ошибка"))
            {
                soundPlayer.PlaySync();
                soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "money2.wav");
                soundPlayer.Play();
            }
            MessageBox.Show(em);
        }
    }
}
