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
    /// Форма со списком нарушителей. Позволяет фильтровать по типу или по числу нарушений.
    /// </summary>
    public partial class ViolatorsForm : Form
    {
        private readonly Logic _logic;
        /// <summary>
        /// Создаёт форму нарушителей.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        public ViolatorsForm(Logic logic)
        {
            InitializeComponent();
            _logic = logic;
            FillTypesCombo();
        }
        /// <summary>
        /// Заполняет ComboBox режимов поиска нарушителей.
        /// </summary>
        private void FillTypesCombo()
        {
            comboBoxType.Items.Clear();
            comboBoxType.Items.Add("Дисциплинарные нарушения");
            comboBoxType.Items.Add("Антисанитария");
            comboBoxType.Items.Add("7 и больше предупреждений");
            comboBoxType.SelectedIndex = 0;
        }
        /// <summary>
        /// Заполняет таблицу нарушителями по выбранному режиму.
        /// </summary>
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            dataGridViewViolators.Rows.Clear();

            if (comboBoxType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип");
                return;
            }
            string mode = comboBoxType.SelectedItem.ToString();
            List<Resident> violators;
            if (mode == "Дисциплинарные нарушения")
            {
                violators = _logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense);
            }
            else if (mode == "Антисанитария")
            {
                violators = _logic.GetRuleViolators(Warning.WarningType.AntiSanitation);
            }
            else
            {
                violators = _logic.GetRuleViolators();
            }
            for (int i = 0; i < violators.Count; i++)
            {
                ResidentParams rp = violators[i].ResidentParams;
                dataGridViewViolators.Rows.Add(
                    rp.FirstName,
                    rp.LastName,
                    rp.Patronymic,
                    rp.Age,
                    rp.RoomNumber,
                    rp.Warnings.Count);
            }
            if (violators.Count == 0)
            {
                MessageBox.Show("Нарушителей не найдено");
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