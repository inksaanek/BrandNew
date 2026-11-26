using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows.Forms;
using Shared;

namespace EldersResidence
{
    /// <summary>
    /// Форма со списком должников (баланс меньше нуля).
    /// </summary>
    public partial class DebtorsForm : Form, IDebtorsForm<Resident>
    {
        string relativeDirectory = Path.Combine(Application.StartupPath, "Sounds");
        SoundPlayer soundPlayer = new SoundPlayer();

        /// <summary>
        /// Создаёт форму должников.
        /// </summary>
        public DebtorsForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public event EventHandler FormLoad;
        public event EventHandler BackClicked;
        public event EventHandler RemoveDebtorsClicked;
        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;

        public IEnumerable<Resident> Residents => new List<Resident>();

        public void RedrawForm(IEnumerable<ResidentEventArgs> data)
        {
            dataGridViewDebtors.Rows.Clear();
            foreach (var resident in data)
            {
                dataGridViewDebtors.Rows.Add(
                    resident.FirstName,
                    resident.LastName,
                    resident.Patronymic,
                    resident.Age,
                    resident.RoomNumber,
                    resident.Balance 
                );
            }
        }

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

        private void DebtorsForm_Load(object sender, EventArgs e) => FormLoad?.Invoke(this, EventArgs.Empty);
        private void buttonBack_Click(object sender, EventArgs e) => BackClicked?.Invoke(this, EventArgs.Empty);
        private void RemoveDebtorsButton_Click(object sender, EventArgs e) => RemoveDebtorsClicked?.Invoke(this, EventArgs.Empty);
        private void labelTitle_Click(object sender, EventArgs e) { }
    }
}