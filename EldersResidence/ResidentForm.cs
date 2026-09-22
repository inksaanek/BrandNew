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
{/// <summary>
 /// Карточка жителя. Показывает данные и позволяет редактировать, удалять, списывать день.
 /// </summary>
    public partial class ResidentForm : Form
    {
        private readonly Logic _logic;
        private readonly Resident _resident;

        /// <summary>
        /// Создаёт карточку жителя.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        /// <param name="resident">Житель из списка.</param>
        public ResidentForm(Logic logic, Resident resident)
        {
            InitializeComponent();
            _logic = logic;
            _resident = resident;
            this.Text = "Житель: " + resident.ResidentParams.LastName + " " + resident.ResidentParams.FirstName;
            FillFields();
        }

        /// <summary>
        /// Заполняет лейблы данными жителя.
        /// </summary>
        private void FillFields()
        {
            ResidentParams rp = _resident.ResidentParams;
            labelFirstNameValue.Text = rp.FirstName;
            labelLastNameValue.Text = rp.LastName;
            labelPatronymicValue.Text = rp.Patronymic;
            labelAgeValue.Text = rp.Age.ToString();
            labelRoomValue.Text = rp.RoomNumber.ToString();
            labelBalanceValue.Text = rp.Balance.ToString();
            labelHealthValue.Text = rp.Health.ToString();
            labelWarningsValue.Text = rp.Warnings.Count.ToString() + " / " + ResidentParams.MAX_AMOUNT_OF_WARNINGS;
            labelIllnessesValue.Text = rp.HealthPrescriptions.Count.ToString();
        }

        /// <summary>
        /// Открывает форму редактирования и после закрытия обновляет данные.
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
        /// Списывает стоимость проживания за день у этого жителя.
        /// Пока не реализовано — ждём метод в Logic.
        /// </summary>
        private void buttonCharge_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция ещё не реализована");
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
