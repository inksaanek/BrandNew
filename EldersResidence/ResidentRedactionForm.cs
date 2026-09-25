using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogical;
using Model;

namespace EldersResidence
{
    /// <summary>
    /// Форма создания и редактирования жителя.
    /// Если resident == null — режим создания, иначе — редактирование.
    /// </summary>
    public partial class ResidentRedactionForm : Form
    {
        private readonly Logic _logic;
        private readonly Resident _resident;
        /// <summary>
        /// Создаёт форму редактирования или добавления жителя.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        /// <param name="resident">Житель (null — создать нового).</param>
        public ResidentRedactionForm(Logic logic, Resident resident)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _logic = logic;
            _resident = resident;
            if (resident == null)
            {
                this.Text = "Добавление жителя";
                WarningsPanel.Visible = false;
                IllnessesPanel.Visible = false;
                labelHealth.Visible = false;
                textBoxHealth.Visible = false;
                buttonSave.Location = new Point(buttonSave.Location.X, labelBalance.Location.Y + 30);
                buttonSave.Size = new Size(textBoxHealth.Location.X + textBoxHealth.Width - 15, buttonSave.Size.Height);
                buttonCancel.Location = new Point(buttonSave.Location.X, labelBalance.Location.Y + 75);
                buttonCancel.Size = new Size(textBoxHealth.Location.X + textBoxHealth.Width - 15, buttonCancel.Size.Height);
                this.Height = buttonCancel.Location.Y + buttonCancel.Height + 55;
                this.Width = buttonCancel.Location.X + buttonCancel.Width + 35;
            }
            else
            {
                this.Text = "Редактирование жителя";
            }
            FillWarningsCombo();
            FillIllnessesCombo();
            if (resident != null)
            {
                FillExistingData();
            }
        }
        /// <summary>
        /// Заполняет ComboBox типов предупреждений.
        /// </summary>
        private void FillWarningsCombo()
        {
            comboBoxWarningType.Items.Clear();
            comboBoxWarningType.Items.Add("Дисциплинарные нарушения");
            comboBoxWarningType.Items.Add("Антисанитария");
            comboBoxWarningType.SelectedIndex = 0;
        }
        /// <summary>
        /// Заполняет ComboBox болезней.
        /// </summary>
        private void FillIllnessesCombo()
        {
            comboBoxIllness.Items.Clear();
            comboBoxIllness.Items.Add("Простуда");
            comboBoxIllness.Items.Add("Грипп");
            comboBoxIllness.Items.Add("Давление");
            comboBoxIllness.Items.Add("Диабет");
            comboBoxIllness.Items.Add("Артрит");
            comboBoxIllness.Items.Add("Слабоумие");
            comboBoxIllness.Items.Add("Аритмия");
            comboBoxIllness.SelectedIndex = 0;
        }
        /// <summary>
        /// Заполняет поля данными существующего жителя.
        /// </summary>
        private void FillExistingData()
        {
            ResidentParams rp = _resident.ResidentParams;
            textBoxFirstName.Text = rp.FirstName;
            textBoxLastName.Text = rp.LastName;
            textBoxPatronymic.Text = rp.Patronymic;
            numericAge.Value = rp.Age;
            numericRoom.Value = rp.RoomNumber;
            numericBalance.Value = rp.Balance;
            textBoxHealth.Text = rp.Health.ToString();
            RefreshWarningsList();
            RefreshIllnessesList();
        }
        /// <summary>
        /// Обновляет список предупреждений.
        /// </summary>
        private void RefreshWarningsList()
        {
            listBoxWarnings.Items.Clear();
            if (_resident == null)
            {
                return;
            }
            for (int i = 0; i < _resident.ResidentParams.Warnings.Count; i++)
            {
                Warning warning = _resident.ResidentParams.Warnings[i];
                if (warning.warningType == Warning.WarningType.DisciplinaryOffense)
                {
                    listBoxWarnings.Items.Add("Дисциплинарный проступок: " + warning.Message);
                }
                else if (warning.warningType == Warning.WarningType.AntiSanitation)
                {
                    listBoxWarnings.Items.Add("Антисанитария: " + warning.Message);
                }
                    
            }
        }
        /// <summary>
        /// Обновляет список болезней.
        /// </summary>
        private void RefreshIllnessesList()
        {
            listBoxIllnesses.Items.Clear();
            if (_resident == null)
            {
                return;
            }
            foreach (KeyValuePair<string, string> pair in _resident.ResidentParams.HealthPrescriptions)
            {
                listBoxIllnesses.Items.Add(pair.Key + ": " + pair.Value);
            }
        }
        /// <summary>
        /// Обновляет поле здоровья.
        /// </summary>
        private void RefreshHealthField()
        {
            if (_resident == null)
            {
                return;
            }
            textBoxHealth.Text = _resident.ResidentParams.Health.ToString();
        }
        /// <summary>
        /// Ищет индекс жителя в общем списке.
        /// </summary>
        private int IndexOfResident(Resident resident)
        {
            for (int i = 0; i < _logic.Residents.Count; i++)
            {
                if (_logic.Residents[i] == resident)
                {
                    return i;
                }
            }
            return -1;
        }
        /// <summary>
        /// Сохраняет данные: создаёт нового жителя или обновляет существующего.
        /// </summary>
        private void buttonSave_Click(object sender, EventArgs e)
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
                    (uint)numericAge.Value,
                    (uint)numericRoom.Value,
                    (int)numericBalance.Value,
                    100,
                    warnings);
                _logic.CreateResident(rp);
                MessageBox.Show(_logic.ExitMessage);
                _logic.ResetExitMessage();
                this.Close();
                return;
            }
            int index = IndexOfResident(_resident);
            _logic.UpdateResidentParatemer("firstname", index, textBoxFirstName.Text);
            _logic.UpdateResidentParatemer("lastname", index, textBoxLastName.Text);
            _logic.UpdateResidentParatemer("patronymic", index, textBoxPatronymic.Text);
            _logic.UpdateResidentParatemer("age", index, (uint)numericAge.Value);
            _logic.UpdateResidentParatemer("roomnumber", index, (uint)numericRoom.Value);
            _logic.UpdateResidentParatemer("balance", index, (int)numericBalance.Value);
            MessageBox.Show("Изменения сохранены");
            _logic.ResetExitMessage();
            this.Close();
        }
        /// <summary>
        /// Отменяет изменения и закрывает форму.
        /// </summary>
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        /// <summary>
        /// Добавляет предупреждение жителю.
        /// </summary>
        private void buttonAddWarning_Click(object sender, EventArgs e)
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
            _logic.UpdateResidentParatemer("warnings", IndexOfResident(_resident), value);
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
            textBoxWarningMessage.Text = "";
            RefreshWarningsList();
        }
        /// <summary>
        /// Удаляет выбранное предупреждение.
        /// </summary>
        private void buttonDeleteWarning_Click(object sender, EventArgs e)
        {
            if (_resident == null || listBoxWarnings.SelectedItem == null)
            {
                return;
            }
            string value = listBoxWarnings.SelectedItem.ToString().Replace("Дисциплинарный проступок: ", "DisciplinaryOffense*").Replace("Антисанитария: ", "AntiSanitation*") + "-1";
            _logic.UpdateResidentParatemer("warnings", IndexOfResident(_resident), value);
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
            RefreshWarningsList();
        }
        /// <summary>
        /// Добавляет болезнь и лечение жителю. Здоровье уменьшается автоматически в Logic.
        /// </summary>
        private void buttonAddIllness_Click(object sender, EventArgs e)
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
            _logic.UpdateResidentParatemer("healthprescriptions", IndexOfResident(_resident), value);
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
            textBoxTreatment.Text = "";
            RefreshIllnessesList();
            RefreshHealthField();
        }
        /// <summary>
        /// Удаляет выбранную болезнь. Здоровье восстанавливается автоматически в Logic.
        /// </summary>
        private void buttonDeleteIllness_Click(object sender, EventArgs e)
        {
            if (_resident == null || listBoxIllnesses.SelectedItem == null)
            {
                return;
            }
            string value = listBoxIllnesses.SelectedItem.ToString().Replace(": ", "*") + "-1";
            _logic.UpdateResidentParatemer("healthprescriptions", IndexOfResident(_resident), value);
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
            RefreshIllnessesList();
            RefreshHealthField();
        }
    }
}