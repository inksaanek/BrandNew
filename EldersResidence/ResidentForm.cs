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
    /// Карточка жителя. Показывает данные и позволяет редактировать и удалять.
    /// </summary>
    public partial class ResidentForm : Form
    {
        private readonly Logic _logic;
        private readonly Resident _resident;

        /// <summary>
        /// Создаёт карточку жителя.
        /// </summary>
        public ResidentForm(Logic logic, Resident resident)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _logic = logic;
            _resident = resident;
            this.Text = "Житель: " + resident.LastName + " " + resident.FirstName;
            FillFields();
        }

        /// <summary>
        /// Заполняет лейблы данными жителя.
        /// </summary>
        private void FillFields()
        {
            labelFirstNameValue.Text = _resident.FirstName;
            labelLastNameValue.Text = _resident.LastName;
            labelPatronymicValue.Text = _resident.Patronymic;
            labelAgeValue.Text = _resident.Age.ToString();
            labelRoomValue.Text = _resident.RoomNumber.ToString();
            labelBalanceValue.Text = _resident.Balance.ToString();
            labelHealthValue.Text = _resident.Health.ToString();
            labelWarningsValue.Text = _resident.Warnings.Count.ToString() + " / " + Resident.MAX_AMOUNT_OF_WARNINGS;
            labelIllnessesValue.Text = _resident.HealthPrescriptions.Count.ToString();
        }

        /// <summary>
        /// Открывает форму редактирования.
        /// </summary>
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            ResidentRedactionForm redactionForm = new ResidentRedactionForm(_logic, _resident);
            redactionForm.ShowDialog();
            FillFields();
        }

        /// <summary>
        /// Удаляет жителя.
        /// </summary>
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Удалить этого жителя?",
                "Подтверждение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                _logic.DeleteResident(_resident);
                MessageBox.Show(_logic.ExitMessage);
                _logic.ResetExitMessage();
                this.Close();
            }
        }

        /// <summary>
        /// Закрывает карточку.
        /// </summary>
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}