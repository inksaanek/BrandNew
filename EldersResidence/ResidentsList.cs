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
    /// Форма со списком всех жителей дома престарелых.
    /// </summary>
    public partial class ResidentsList : Form
    {
        private readonly Logic _logic;
        /// <summary>
        /// Создаёт форму со списком жителей.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        public ResidentsList(Logic logic)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _logic = logic;
        }
        /// <summary>
        /// При открытии формы заполняет таблицу жителями.
        /// </summary>
        private void ResidentsList_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }
        /// <summary>
        /// Обновляет данные в таблице.
        /// </summary>
        private void RefreshGrid()
        {
            dataGridViewResidents.Rows.Clear();
            for (int i = 0; i < _logic.Residents.Count; i++)
            {
                Resident resident = _logic.Residents[i];
                ResidentParams rp = resident.ResidentParams;
                dataGridViewResidents.Rows.Add(
                    rp.FirstName,
                    rp.LastName,
                    rp.Patronymic,
                    rp.Age,
                    rp.RoomNumber,
                    rp.Balance,
                    rp.Health,
                    rp.Warnings.Count,
                    rp.HealthPrescriptions.Count);
            }
        }
        /// <summary>
        /// Открывает карточку выбранного жителя.
        /// </summary>
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (dataGridViewResidents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите жителя в таблице");
                return;
            }
            int index = dataGridViewResidents.SelectedRows[0].Index;
            Resident resident = _logic.Residents[index];
            ResidentForm residentForm = new ResidentForm(_logic, resident);
            residentForm.ShowDialog();
            RefreshGrid();
        }
        /// <summary>
        /// Удаляет выбранного жителя.
        /// </summary>
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewResidents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите жителя в таблице");
                return;
            }
            int index = dataGridViewResidents.SelectedRows[0].Index;
            Resident resident = _logic.Residents[index];
            DialogResult result = MessageBox.Show(
                "Удалить жителя " + resident.ResidentParams.LastName + " " + resident.ResidentParams.FirstName + "?",
                "Подтверждение",
                MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                _logic.DeleteResident(resident);
                MessageBox.Show(_logic.ExitMessage);
                _logic.ResetExitMessage();
                RefreshGrid();
            }
        }
        /// <summary>
        /// Открывает форму добавления жителя.
        /// </summary>
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            ResidentRedactionForm redactionForm = new ResidentRedactionForm(_logic, null);
            redactionForm.ShowDialog();

            RefreshGrid();
        }
        /// <summary>
        /// Закрывает форму.
        /// </summary>
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dataGridViewResidents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}