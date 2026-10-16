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
    /// Форма со списком нарушителей. Позволяет фильтровать по типу или по числу нарушений.
    /// </summary>
    public partial class ViolatorsForm : Form
    {
        private readonly Logic _logic;
        string relativeDirectory = Path.Combine(Application.StartupPath, "Sounds");
        SoundPlayer soundPlayer = new SoundPlayer();
        /// <summary>
        /// Создаёт форму нарушителей.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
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

        string mode = "";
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
            mode = comboBoxType.SelectedItem.ToString();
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

        private void RemoveRuleViolatorsButton_Click(object sender, EventArgs e)
        {
            List<Resident> ruleViolators = new List<Resident>();
            if (mode == "Дисциплинарные нарушения")
            {
                ruleViolators = _logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense);
            }
            else if (mode == "Антисанитария")
            {
                ruleViolators = _logic.GetRuleViolators(Warning.WarningType.AntiSanitation);
            }
            else
            {
                ruleViolators = _logic.GetRuleViolators();
            }
            foreach (Resident ruleViolator in ruleViolators)
            {
                _logic.DeleteResident(ruleViolator);
            }
            if (ruleViolators.Count > 0) {
                soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "yay.wav");
                soundPlayer.Play();
                RefreshGrid();
                MessageBox.Show("Все нарушители успешно выселены!");
            } else { RefreshGrid(); MessageBox.Show("Нарушителей нет!"); }
            mode = "";
            RefreshGrid();
            
        }

        private void RefreshGrid()
        {
            dataGridViewViolators.Rows.Clear();
            List<Resident> ruleViolators = _logic.GetRuleViolators();
            for (int i = 0; i < ruleViolators.Count; i++)
            {
                ResidentParams rp = ruleViolators[i].ResidentParams;
                dataGridViewViolators.Rows.Add(
                    rp.FirstName,
                    rp.LastName,
                    rp.Patronymic,
                    rp.Age,
                    rp.RoomNumber,
                    rp.Balance);
            }
        }
    }
}