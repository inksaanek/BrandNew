using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace EldersResidence
{
    /// <summary>
    /// Главное меню приложения "Дом престарелых".
    /// </summary>
    public partial class MainForm : Form, IMainForm<Resident>
    {
        string relativeDirectory = Path.Combine(Application.StartupPath, "Sounds");
        SoundPlayer soundPlayer = new SoundPlayer();

        /// <summary>
        /// Создаёт главное меню.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        #region События (View -> Presenter)
        public event EventHandler ResidentsClicked;
        public event EventHandler IllClicked;
        public event EventHandler ViolatorsClicked;
        public event EventHandler DebtorsClicked;
        public event EventHandler ChargeAllClicked;
        public event EventHandler ExitClicked;
        public event EventHandler FormLoad;

        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;
        #endregion

        #region Методы интерфейса (Presenter -> View)
        public void RedrawForm(IEnumerable<ResidentEventArgs> data) { }
        public void CloseForm() => this.Close();
        public void ShowMessage(string message) => MessageBox.Show(message);

        public void PlaySync(string soundName)
        {
            soundPlayer.SoundLocation = Path.Combine(relativeDirectory, soundName);
            soundPlayer.PlaySync();
        }

        public void Play(string soundName)
        {
            soundPlayer.SoundLocation = Path.Combine(relativeDirectory, soundName);
            soundPlayer.Play();
        }

        public void OpenIllnessForm() { }
        public void OpenDebtorsForm() { }
        public void OpenViolatorsForm() { }
        public void OpenResidentListForm() { }
        #endregion

        #region Обработчики кнопок
        private void buttonResidents_Click(object sender, EventArgs e) => ResidentsClicked?.Invoke(this, EventArgs.Empty);
        private void buttonIll_Click(object sender, EventArgs e) => IllClicked?.Invoke(this, EventArgs.Empty);
        private void buttonViolators_Click(object sender, EventArgs e) => ViolatorsClicked?.Invoke(this, EventArgs.Empty);
        private void buttonDebtors_Click(object sender, EventArgs e) => DebtorsClicked?.Invoke(this, EventArgs.Empty);
        private void buttonChargeAll_Click(object sender, EventArgs e) => ChargeAllClicked?.Invoke(this, EventArgs.Empty);
        private void buttonExit_Click(object sender, EventArgs e) => ExitClicked?.Invoke(this, EventArgs.Empty);
        private void Form1_Load(object sender, EventArgs e) => FormLoad?.Invoke(this, EventArgs.Empty);
        private void labelTitle_Click(object sender, EventArgs e) { }
        #endregion
    }
}