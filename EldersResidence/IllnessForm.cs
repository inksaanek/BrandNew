using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Shared;

namespace EldersResidence
{
    /// <summary>
    /// Форма поиска больных жителей по названию болезни.
    /// </summary>
    public partial class IllnessForm : Form , IIllnessForm<Resident>
    {
        private readonly Logic _logic;
        /// <summary>
        /// Создаёт форму поиска больных.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        public IllnessForm(Logic logic)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _logic = logic;
            FillIllnessesCombo();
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
        /// Ищет больных по выбранной болезни и заполняет таблицу.
        /// </summary>
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            dataGridViewIll.Rows.Clear();
            if (comboBoxIllness.SelectedItem == null)
            {
                MessageBox.Show("Выберите болезнь");
                return;
            }
            string illness = comboBoxIllness.SelectedItem.ToString();
            List<Resident> sick = _logic.GetIllResidents(illness);
            for (int i = 0; i < sick.Count; i++)
            {
                ResidentParams rp = sick[i].ResidentParams;
                dataGridViewIll.Rows.Add(
                    rp.FirstName,
                    rp.LastName,
                    rp.Patronymic,
                    rp.Age,
                    rp.RoomNumber,
                    rp.Health);
            }
            if (sick.Count == 0)
            {
                MessageBox.Show("Больных с такой болезнью не найдено");
            }
        }
        /// <summary>
        /// Закрывает форму.
        /// </summary>
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}