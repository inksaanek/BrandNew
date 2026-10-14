using BusinessLogical;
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
    /// Главное меню приложения "Дом престарелых".
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly Logic _logic;
        string relativeDirectory = Path.Combine(Application.StartupPath, "Sounds");
        SoundPlayer soundPlayer = new SoundPlayer();

        /// <summary>
        /// Создаёт главное меню.
        /// </summary>
        /// <param name="logic">Общий экземпляр бизнес-логики.</param>
        public Form1(Logic logic)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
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
        /// Списывает аренду за день у всех жителей.
        /// </summary>
        private void buttonChargeAll_Click(object sender, EventArgs e)
        {
            _logic.ChargeDaily();
            soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "here comes the money.wav");
            if (!_logic.ExitMessage.StartsWith("Ошибка"))
            {
                soundPlayer.PlaySync();
                soundPlayer.SoundLocation = Path.Combine(relativeDirectory, "money2.wav");
                soundPlayer.Play();
            }
            MessageBox.Show(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }

        /// <summary>
        /// Закрывает приложение.
        /// </summary>
        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {
        }
    }
}