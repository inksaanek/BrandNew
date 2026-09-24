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
    /// Форма со списком должников (баланс меньше нуля).
    /// </summary>
    public partial class DebtorsForm : Form
    {
        private readonly Logic _logic;
        /// <summary>
        /// Создаёт форму должников.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        public DebtorsForm(Logic logic)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _logic = logic;
        }
        /// <summary>
        /// При открытии формы заполняет таблицу должниками.
        /// </summary>
        private void DebtorsForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }
        /// <summary>
        /// Обновляет данные в таблице.
        /// </summary>
        private void RefreshGrid()
        {
            dataGridViewDebtors.Rows.Clear();
            List<Resident> debtors = _logic.GetDebtors();
            for (int i = 0; i < debtors.Count; i++)
            {
                ResidentParams rp = debtors[i].ResidentParams;
                dataGridViewDebtors.Rows.Add(
                    rp.FirstName,
                    rp.LastName,
                    rp.Patronymic,
                    rp.Age,
                    rp.RoomNumber,
                    rp.Balance);
            }
        }
        /// <summary>
        /// Закрывает форму.
        /// </summary>
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void RemoveDebtorsButton_Click(object sender, EventArgs e)
        {
            List<Resident> debtors = _logic.GetDebtors();
            foreach (Resident debtor in debtors)
            {
                _logic.DeleteResident(debtor);
            }
            if (debtors.Count > 0) { MessageBox.Show("Все должники успешно выселены!"); } else { MessageBox.Show("Должников нет!"); }
            RefreshGrid();
        }
    }
}