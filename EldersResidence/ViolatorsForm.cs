using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EldersResidence
{
    /// <summary>
    /// Форма со списком нарушителей.
    /// </summary>
    public partial class ViolatorsForm : Form
    {
        private readonly Logic _logic;
        string relativeDirectory = Path.Combine(Application.StartupPath, "Sounds");
        SoundPlayer soundPlayer = new SoundPlayer();

        /// <summary>
        /// Создаёт форму нарушителей.
        /// </summary>
        public ViolatorsForm(Logic logic)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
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
                Resident r = violators[i];
                dataGridViewViolators.Rows.Add(
                    r.FirstName,
                    r.LastName,
                    r.Patronymic,
                    r.Age,
                    r.RoomNumber,
                    r.Warnings.Count);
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

        /// <summary>
        /// Выселяет всех нарушителей.
        /// </summary>
        private void RemoveRuleViolatorsButton_Click(object sender, EventArgs e)
        {
            List<Resident> ruleViolators = _logic.GetRuleViolators();
            foreach (Resident ruleViolator in ruleViolators)
            {
                _logic.DeleteResident(ruleViolator);
            }
            if (ruleViolators.Count > 0)
            {
                soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "yay.wav");
                soundPlayer.Play();
                RefreshGrid();
                MessageBox.Show("Все нарушители успешно выселены!");
            }
            else
            {
                RefreshGrid();
                MessageBox.Show("Нарушителей нет!");
            }
            RefreshGrid();
        }

        /// <summary>
        /// Обновляет таблицу.
        /// </summary>
        private void RefreshGrid()
        {
            dataGridViewViolators.Rows.Clear();
            List<Resident> ruleViolators = _logic.GetRuleViolators();
            for (int i = 0; i < ruleViolators.Count; i++)
            {
                Resident r = ruleViolators[i];
                dataGridViewViolators.Rows.Add(
                    r.FirstName,
                    r.LastName,
                    r.Patronymic,
                    r.Age,
                    r.RoomNumber,
                    r.Balance);
            }
        }
    }
}