using BusinessLogical;
using Model;
using Presenter.IViews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Presenter
{
    public class ResidentRedactionFormPresenter
    {
        private readonly IResidentRedactionForm<Resident> _view;
        private readonly Logic _logic;

        public ResidentRedactionFormPresenter(IResidentRedactionForm<Resident> view, Logic logic) 
        {
            _view = view;
            _logic = logic;

            _view.FormLoad += OnFormLoad;
            _view.SaveClicked += OnSaveClicked;
            _view.CancelClicked += OnCancelClicked;

            _view.AddIllnessClicked += OnAddIllnessClicked;
            _view.AddWarningClicked += OnAddWarningClicked;
            _view.DeleteIllnessClicked += OnDeleteIllnessClicked;
            _view.DeleteWarningClicked += OnDeleteWarningClicked;
        }

        private void OnFormLoad(object sender, EventArgs e) { }
        private void OnSaveClicked(object sender, EventArgs e) 
        {
            if (textBoxFirstName.Text == "" || textBoxLastName.Text == "")
            {
                MessageBox.Show("Имя и фамилия обязательны");
                return;
            }
            if (_resident == null)
            {
                List<Warning> warnings = new List<Warning>();
                ResidentParams rp = new ResidentParams(
                    textBoxFirstName.Text,
                    textBoxLastName.Text,
                    textBoxPatronymic.Text,
                    (int)numericAge.Value,
                    (int)numericRoom.Value,
                    (int)numericBalance.Value,
                    100,
                    warnings);
                string em = _logic.CreateResident(rp);
                MessageBox.Show(em);
                this.Close();
                return;
            }
            int index = IndexOfResident(_resident);
            _logic.UpdateResidentParatemer("firstname", index, textBoxFirstName.Text);
            _logic.UpdateResidentParatemer("lastname", index, textBoxLastName.Text);
            _logic.UpdateResidentParatemer("patronymic", index, textBoxPatronymic.Text);
            _logic.UpdateResidentParatemer("age", index, (int)numericAge.Value);
            _logic.UpdateResidentParatemer("roomnumber", index, (int)numericRoom.Value);
            _logic.UpdateResidentParatemer("balance", index, (int)numericBalance.Value);
            MessageBox.Show("Изменения сохранены");
            _view.CloseForm();
        }
        private void OnAddIllnessClicked(object sender, EventArgs e)
        {
            if (_resident == null)
            {
                MessageBox.Show("Сначала сохраните жителя");
                return;
            }
            if (textBoxTreatment.Text == "")
            {
                MessageBox.Show("Введите лечение");
                return;
            }
            string illness = comboBoxIllness.SelectedItem.ToString();
            string value = illness + "*" + textBoxTreatment.Text;
            string em = _logic.UpdateResidentParatemer("healthprescriptions", IndexOfResident(_resident), value);
            MessageBox.Show(em);
            textBoxTreatment.Text = "";
            RefreshIllnessesList();
            RefreshHealthField();
        }
        private void OnAddWarningClicked(object sender, EventArgs e)
        {
            if (_resident == null)
            {
                MessageBox.Show("Сначала сохраните жителя");
                return;
            }
            if (textBoxWarningMessage.Text == "")
            {
                MessageBox.Show("Введите сообщение предупреждения");
                return;
            }
            string type = comboBoxWarningType.SelectedItem.ToString();
            if (type == "Дисциплинарные нарушения") { type = $"{Warning.WarningType.DisciplinaryOffense.ToString()}"; } else if (type == "Антисанитария") { type = $"{Warning.WarningType.AntiSanitation.ToString()}"; }
            string value = type + "*" + textBoxWarningMessage.Text;
            string em = _logic.UpdateResidentParatemer("warnings", IndexOfResident(_resident), value);
            MessageBox.Show(em);
            textBoxWarningMessage.Text = "";
            RefreshWarningsList();
        }
        private void OnCancelClicked(object sender, EventArgs e) { _view.CloseForm(); }
        private void OnDeleteIllnessClicked(object sender, EventArgs e)
        {
            if (_resident == null || listBoxIllnesses.SelectedItem == null)
            {
                return;
            }
            string value = listBoxIllnesses.SelectedItem.ToString().Replace(": ", "*") + "-1";
            string em = _logic.UpdateResidentParatemer("healthprescriptions", IndexOfResident(_resident), value);
            MessageBox.Show(em);
            RefreshIllnessesList();
            RefreshHealthField();
        }
        private void OnDeleteWarningClicked(object sender, EventArgs e)
        {
            if (_resident == null || listBoxWarnings.SelectedItem == null)
            {
                return;
            }
            string value = listBoxWarnings.SelectedItem.ToString().Replace("Дисциплинарный проступок: ", "DisciplinaryOffense*").Replace("Антисанитария: ", "AntiSanitation*") + "-1";
            string em = _logic.UpdateResidentParatemer("warnings", IndexOfResident(_resident), value);
            MessageBox.Show(em);
            RefreshWarningsList();
        }
    }
}
