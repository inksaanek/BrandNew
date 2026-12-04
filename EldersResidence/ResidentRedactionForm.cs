using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EldersResidence
{
    public partial class ResidentRedactionForm : Form, IResidentRedactionForm<Resident>
    {
        private Resident _resident;

        public ResidentRedactionForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            FillWarningsCombo();
            FillIllnessesCombo();
        }

        public event EventHandler FormLoad;
        public event EventHandler SaveClicked;
        public event EventHandler CancelClicked;
        public event EventHandler AddIllnessClicked;
        public event EventHandler DeleteIllnessClicked;
        public event EventHandler AddWarningClicked;
        public event EventHandler DeleteWarningClicked;
        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;

        public Resident Resident => _resident;
        public string FirstName => textBoxFirstName.Text;
        public string LastName => textBoxLastName.Text;
        public string Patronymic => textBoxPatronymic.Text;
        public int Age => (int)numericAge.Value;
        public int RoomNumber => (int)numericRoom.Value;
        public int Balance => (int)numericBalance.Value;
        public string SelectedIllness => comboBoxIllness.SelectedItem?.ToString();
        public string TreatmentInput => textBoxTreatment.Text;
        public string SelectedWarningType => comboBoxWarningType.SelectedItem?.ToString();
        public string WarningMessageInput => textBoxWarningMessage.Text;

        /// <summary>
        /// Перерисовывает форму. игнорирует входящие данные, 
        /// так как они могут принадлежать другому жителю. Берем данные только из _resident.
        /// </summary>
        public void RedrawForm(IEnumerable<ResidentEventArgs> data)
        {
            if (_resident == null) return; 

            ResidentEventArgs dto = data.FirstOrDefault(r => r.Id == _resident.Id);

            if (dto != null)
            {
                textBoxFirstName.Text = dto.FirstName;
                textBoxLastName.Text = dto.LastName;
                textBoxPatronymic.Text = dto.Patronymic;
                numericAge.Value = dto.Age;
                numericRoom.Value = dto.RoomNumber;
                numericBalance.Value = dto.Balance;
                textBoxHealth.Text = dto.Health.ToString();
            }
        }
        public void CloseForm() => this.Hide();

        public void SetResident(Resident resident)
        {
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
                buttonCancel.Location = new Point(buttonSave.Location.X, labelBalance.Location.Y + 80);
                buttonCancel.Size = new Size(textBoxHealth.Location.X + textBoxHealth.Width - 15, buttonCancel.Size.Height);
                this.Height = buttonCancel.Location.Y + buttonCancel.Height + 55;
                this.Width = buttonCancel.Location.X + buttonCancel.Width + 35;
                textBoxFirstName.Text = "";
                textBoxLastName.Text = "";
                textBoxPatronymic.Text = "";
                numericAge.Value = 0;
                numericRoom.Value = 1;
                numericBalance.Value = 0;
            }
            else 
            {
                this.Text = "Редактирование жителя";
                WarningsPanel.Visible = true;
                IllnessesPanel.Visible = true;
                labelHealth.Visible = true;
                textBoxHealth.Visible = true;
                buttonSave.Location = new Point(20, 720);
                buttonSave.Size = new Size(200, 50);
                buttonCancel.Location = new Point(500, 720);
                buttonCancel.Size = new Size(200, 50);
                this.Height = buttonCancel.Location.Y + buttonCancel.Height + 55;
                this.Width = buttonCancel.Location.X + buttonCancel.Width + 35;
                FillFieldsFromResident();
            }
        }
        public void ShowMessage(string message) => MessageBox.Show(message);

        public void DisplayWarnings(IEnumerable<string> warnings)
        {
            listBoxWarnings.Items.Clear();
            foreach (string w in warnings) listBoxWarnings.Items.Add(w);
        }

        public void DisplayIllnesses(IEnumerable<string> illnesses)
        {
            listBoxIllnesses.Items.Clear();
            foreach (string i in illnesses) listBoxIllnesses.Items.Add(i);
        }

        public void DisplayHealth(int health) => textBoxHealth.Text = health.ToString();
        public void ClearWarningInput() => textBoxWarningMessage.Text = "";
        public void ClearIllnessInput() => textBoxTreatment.Text = "";
        public int GetSelectedWarningIndex() => listBoxWarnings.SelectedIndex;
        public int GetSelectedIllnessIndex() => listBoxIllnesses.SelectedIndex;

        private void FillWarningsCombo()
        {
            comboBoxWarningType.Items.Clear();
            comboBoxWarningType.Items.Add("Дисциплинарные нарушения");
            comboBoxWarningType.Items.Add("Антисанитария");
            comboBoxWarningType.SelectedIndex = 0;
        }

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

        private void FillFieldsFromResident()
        {
            if (_resident?.ResidentParams == null) return;
            ResidentParams rp = _resident.ResidentParams;
            textBoxFirstName.Text = rp.FirstName;
            textBoxLastName.Text = rp.LastName;
            textBoxPatronymic.Text = rp.Patronymic;
            numericAge.Value = rp.Age;
            numericRoom.Value = rp.RoomNumber;
            numericBalance.Value = rp.Balance;
            textBoxHealth.Text = rp.Health.ToString();
        }

        private void ResidentRedactionForm_Load(object sender, EventArgs e) => FormLoad?.Invoke(this, EventArgs.Empty);
        private void buttonSave_Click(object sender, EventArgs e) => SaveClicked?.Invoke(this, EventArgs.Empty);
        private void buttonCancel_Click(object sender, EventArgs e) => CancelClicked?.Invoke(this, EventArgs.Empty);
        private void buttonAddIllness_Click(object sender, EventArgs e) => AddIllnessClicked?.Invoke(this, EventArgs.Empty);
        private void buttonDeleteIllness_Click(object sender, EventArgs e) => DeleteIllnessClicked?.Invoke(this, EventArgs.Empty);
        private void buttonAddWarning_Click(object sender, EventArgs e) => AddWarningClicked?.Invoke(this, EventArgs.Empty);
        private void buttonDeleteWarning_Click(object sender, EventArgs e) => DeleteWarningClicked?.Invoke(this, EventArgs.Empty);
    }
}