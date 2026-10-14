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
    /// Форма со списком должников (баланс меньше нуля).
    /// </summary>
    public partial class DebtorsForm : Form
    {
        private readonly Logic _logic;
        string relativeDirectory = Path.Combine(Application.StartupPath, "Sounds");
        SoundPlayer soundPlayer = new SoundPlayer();

        /// <summary>
        /// Создаёт форму должников.
        /// </summary>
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
                Resident r = debtors[i];
                dataGridViewDebtors.Rows.Add(
                    r.FirstName,
                    r.LastName,
                    r.Patronymic,
                    r.Age,
                    r.RoomNumber,
                    r.Balance);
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

        /// <summary>
        /// Выселяет всех должников.
        /// </summary>
        private void RemoveDebtorsButton_Click(object sender, EventArgs e)
        {
            List<Resident> debtors = _logic.GetDebtors();
            foreach (Resident debtor in debtors)
            {
                _logic.DeleteResident(debtor);
            }
            if (debtors.Count > 0)
            {
                soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "yay.wav");
                soundPlayer.Play();
                RefreshGrid();
                MessageBox.Show("Все должники успешно выселены!");
            }
            else
            {
                RefreshGrid();
                MessageBox.Show("Должников нет!");
            }
        }
    }
}