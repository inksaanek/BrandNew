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

namespace EldersResidence
{
    /// <summary>
    /// Главное меню приложения "Дом престарелых".
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly Logic _logic;

        /// <summary>
        /// Создаёт главное меню.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        public Form1(Logic logic)
        {
            InitializeComponent();
            _logic = logic;
        }

        /// <summary>
        /// Открывает список всех жителей.
        /// </summary>
        private void buttonResidents_Click(object sender, EventArgs e)
        {
            ResidentsList residentsList = new ResidentsList(_logic);
            residentsList.ShowDialog();
        }

        /// <summary>
        /// Открывает форму поиска больных по болезни.
        /// </summary>
        private void buttonIll_Click(object sender, EventArgs e)
        {
            IllnessForm illnessForm = new IllnessForm(_logic);
            illnessForm.ShowDialog();
        }

        /// <summary>
        /// Открывает список нарушителей.
        /// </summary>
        private void buttonViolators_Click(object sender, EventArgs e)
        {
            ViolatorsForm violatorsForm = new ViolatorsForm(_logic);
            violatorsForm.ShowDialog();
        }

        /// <summary>
        /// Открывает список должников.
        /// </summary>
        private void buttonDebtors_Click(object sender, EventArgs e)
        {
            DebtorsForm debtorsForm = new DebtorsForm(_logic);
            debtorsForm.ShowDialog();
        }

        /// <summary>
        /// Списывает стоимость проживания за день у всех жителей.
        /// Пока не реализовано — ждём метод ChargeDaily в Logic.
        /// </summary>
        private void buttonChargeAll_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция ещё не реализована");
        }

        /// <summary>
        /// Закрывает приложение.
        /// </summary>
        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
