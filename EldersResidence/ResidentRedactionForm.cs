using System;
using System.Collections.Generic;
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
                buttonSave.Location = new System.Drawing.Point(buttonSave.Location.X, labelBalance.Location.Y + 30);
                buttonSave.Size = new System.Drawing.Size(textBoxHealth.Location.X + textBoxHealth.Width - 15, buttonSave.Size.Height);
                buttonCancel.Location = new System.Drawing.Point(buttonSave.Location.X, labelBalance.Location.Y + 75);
                buttonCancel.Size = new System.Drawing.Size(textBoxHealth.Location.X + textBoxHealth.Width - 15, buttonCancel.Size.Height);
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
            textBoxFirstName.Text = _resident.FirstName;
            textBoxLastName.Text = _resident.LastName;
            textBoxPatronymic.Text = _resident.Patronymic;
            numericAge.Value = _resident.Age;
            numericRoom.Value = _resident.RoomNumber;
            numericBalance.Value = _resident.Balance;
            textBoxHealth.Text = _resident.Health.ToString();
            RefreshWarningsList();
            RefreshIllnessesList();
        }

        /// <summary>
        /// Обновляет список предупреждений.
        /// </summary>
        private void RefreshWarningsList()
        {
            listBoxWarnings.Items.Clear();
            if (_resident == null) return;

            for (int i = 0; i < _resident.Warnings.Count; i++)
            {
                Warning warning = _resident.Warnings[i];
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
            if (_resident == null) return;

            for (int i = 0; i < _resident.HealthPrescriptions.Count; i++)
            {
                HealthPrescription hp = _resident.HealthPrescriptions[i];
                listBoxIllnesses.Items.Add(hp.Illness + ": " + hp.Treatment);
            }
        }

        /// <summary>
        /// Обновляет поле здоровья.
        /// </summary>
        private void RefreshHealthField()
        {
            if (_resident == null) return;
            textBoxHealth.Text = _resident.Health.ToString();
        }

        /// <summary>
        /// Сохраняет данные.
        /// </summary>
        private void buttonSave_Click(object sender, EventArgs e)
        {
            // === Проверки ===
            if (textBoxFirstName.Text == "" || textBoxLastName.Text == "")
            {
                MessageBox.Show("Имя и фамилия обязательны");
                return;
            }

            // === Создание ===
            if (_resident == null)
            {
                Resident resident = new Resident();
                resident.FirstName = textBoxFirstName.Text;
                resident.LastName = textBoxLastName.Text;
                resident.Patronymic = textBoxPatronymic.Text;
                resident.Age = (uint)numericAge.Value;
                resident.RoomNumber = (uint)numericRoom.Value;
                resident.Balance = (int)numericBalance.Value;
                resident.Health = 100;
                resident.Warnings = new List<Warning>();
                resident.HealthPrescriptions = new List<HealthPrescription>();

                _logic.CreateResident(resident);
                MessageBox.Show(_logic.ExitMessage);
                _logic.ResetExitMessage();
                this.Close();
                return;
            }

            // === Редактирование ===
            _logic.UpdateResidentParatemer("firstname", _resident.Id, textBoxFirstName.Text);
            _logic.UpdateResidentParatemer("lastname", _resident.Id, textBoxLastName.Text);
            _logic.UpdateResidentParatemer("patronymic", _resident.Id, textBoxPatronymic.Text);
            _logic.UpdateResidentParatemer("age", _resident.Id, (uint)numericAge.Value);
            _logic.UpdateResidentParatemer("roomnumber", _resident.Id, (uint)numericRoom.Value);
            _logic.UpdateResidentParatemer("balance", _resident.Id, (int)numericBalance.Value);

            MessageBox.Show("Изменения сохранены");
            _logic.ResetExitMessage();
            this.Close();
        }

        /// <summary>
        /// Отменяет изменения.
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
            if (type == "Дисциплинарные нарушения") { type = Warning.WarningType.DisciplinaryOffense.ToString(); }
            else if (type == "Антисанитария") { type = Warning.WarningType.AntiSanitation.ToString(); }

            string value = type + "*" + textBoxWarningMessage.Text;
            _logic.UpdateResidentParatemer("warnings", _resident.Id, value);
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
            if (_resident == null || listBoxWarnings.SelectedItem == null) return;

            string value = listBoxWarnings.SelectedItem.ToString()
                .Replace("Дисциплинарный проступок: ", "DisciplinaryOffense*")
                .Replace("Антисанитария: ", "AntiSanitation*") + "-1";

            _logic.UpdateResidentParatemer("warnings", _resident.Id, value);
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
            RefreshWarningsList();
        }

        /// <summary>
        /// Добавляет болезнь и лечение.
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

            _logic.UpdateResidentParatemer("healthprescriptions", _resident.Id, value);
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
            textBoxTreatment.Text = "";
            RefreshIllnessesList();
            RefreshHealthField();
        }

        /// <summary>
        /// Удаляет выбранную болезнь.
        /// </summary>
        private void buttonDeleteIllness_Click(object sender, EventArgs e)
        {
            if (_resident == null || listBoxIllnesses.SelectedItem == null) return;

            string value = listBoxIllnesses.SelectedItem.ToString().Replace(": ", "*") + "-1";
            _logic.UpdateResidentParatemer("healthprescriptions", _resident.Id, value);
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
            RefreshIllnessesList();
            RefreshHealthField();
        }
    }
}