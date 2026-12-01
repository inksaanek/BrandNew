using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EldersResidence
{
    public partial class ResidentForm : Form, IResidentForm<Resident>
    {
        private Resident _resident;

        public ResidentForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            if (_resident != null && _resident.ResidentParams != null)
            {
                this.Text = "Житель: " + _resident.ResidentParams.LastName + " " + _resident.ResidentParams.FirstName;
                FillLabels(_resident.ResidentParams);
            }
        }

        public event EventHandler FormLoad;
        public event EventHandler EditClicked;
        public event EventHandler BackClicked;
        public event EventHandler DeleteClicked;
        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;

        public Resident Resident => _resident;

        public void RedrawForm(IEnumerable<ResidentEventArgs> data)
        {
            var dto = data.FirstOrDefault();
            if (dto != null && _resident != null)
            {
                FillLabels(_resident.ResidentParams);
            }
        }

        private void FillLabels(ResidentParams rp)
        {
            labelFirstNameValue.Text = rp.FirstName;
            labelLastNameValue.Text = rp.LastName;
            labelPatronymicValue.Text = rp.Patronymic;
            labelAgeValue.Text = rp.Age.ToString();
            labelRoomValue.Text = rp.RoomNumber.ToString();
            labelBalanceValue.Text = rp.Balance.ToString();
            labelHealthValue.Text = rp.Health.ToString();
            labelWarningsValue.Text = rp.Warnings.Count + " / " + ResidentParams.MAX_AMOUNT_OF_WARNINGS;
            labelIllnessesValue.Text = rp.HealthPrescriptions.Count.ToString();
        }

        public void CloseForm() => this.Hide();
        public void ShowMessage(string message) => MessageBox.Show(message);
        public bool Confirm(string message, string title) => MessageBox.Show(message, title, MessageBoxButtons.YesNo) == DialogResult.Yes;

        public void SetResident(Resident resident)
        {
            _resident = resident;

            // Здесь заполняем лейблы (если форма открывается через ShowDialog)
            if (resident != null)
            {
                ResidentParams rp = resident.ResidentParams;
                labelFirstNameValue.Text = rp.FirstName;
                labelLastNameValue.Text = rp.LastName;
                labelPatronymicValue.Text = rp.Patronymic;
                labelAgeValue.Text = rp.Age.ToString();
                labelRoomValue.Text = rp.RoomNumber.ToString();
                labelBalanceValue.Text = rp.Balance.ToString();
                labelHealthValue.Text = rp.Health.ToString();
                labelWarningsValue.Text = $"{rp.Warnings.Count} / {ResidentParams.MAX_AMOUNT_OF_WARNINGS}";
                labelIllnessesValue.Text = rp.HealthPrescriptions.Count.ToString();
            }
        }
        public void OpenResidentForm() { }

        private void buttonEdit_Click(object sender, EventArgs e) => EditClicked?.Invoke(this, EventArgs.Empty);
        private void buttonDelete_Click(object sender, EventArgs e) => DeleteClicked?.Invoke(this, EventArgs.Empty);
        private void buttonBack_Click(object sender, EventArgs e) => BackClicked?.Invoke(this, EventArgs.Empty);

        private void ResidentForm_Load(object sender, EventArgs e)
        {
            FormLoad?.Invoke(this, EventArgs.Empty);
        }
    }
}