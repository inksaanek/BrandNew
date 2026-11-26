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
    /// Форма со списком нарушителей. Позволяет фильтровать по типу или по числу нарушений.
    /// </summary>
    public partial class ViolatorsForm : Form, IViolatorsForm<Resident>
    {
        string relativeDirectory = Path.Combine(Application.StartupPath, "Sounds");
        SoundPlayer soundPlayer = new SoundPlayer();

        /// <summary>
        /// Создаёт форму нарушителей.
        /// </summary>
        public ViolatorsForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            FillTypesCombo();
        }
        #region События (View -> Presenter)
        public event EventHandler FormLoad;
        public event EventHandler SearchClicked;
        public event EventHandler BackClicked;
        public event EventHandler RemoveViolatorsClicked;
        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;
        #endregion
        #region Свойства (View -> Presenter)
        public IEnumerable<Resident> Residents => new List<Resident>();

        /// <summary>
        /// Выбранный тип предупреждения (режим поиска).
        /// </summary>
        public string SelectedItem => comboBoxType.SelectedItem?.ToString();
        #endregion

        #region Методы интерфейса (Presenter -> View)

        /// <summary>
        /// Заполняет таблицу нарушителями на основе переданных данных.
        /// </summary>
        public void RedrawForm(IEnumerable<ResidentEventArgs> data)
        {
            dataGridViewViolators.Rows.Clear();
            foreach (var resident in data)
            {
                dataGridViewViolators.Rows.Add(
                    resident.FirstName,
                    resident.LastName,
                    resident.Patronymic,
                    resident.Age,
                    resident.RoomNumber,
                    0 
                );
            }
        }

        /// <summary>
        /// Закрывает форму.
        /// </summary>
        public void CloseForm()
        {
            this.Close();
        }

        /// <summary>
        /// Выводит всплывающее сообщение.
        /// </summary>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        /// <summary>
        /// Синхронно проигрывает звук.
        /// </summary>
        public void PlaySync(string soundName)
        {
            soundPlayer.SoundLocation = Path.Combine(relativeDirectory, soundName);
            soundPlayer.PlaySync();
        }

        /// <summary>
        /// Асинхронно проигрывает звук.
        /// </summary>
        public void Play(string soundName)
        {
            soundPlayer.SoundLocation = Path.Combine(relativeDirectory, soundName);
            soundPlayer.Play();
        }
        #endregion

        #region Вспомогательные методы (для дизайнера)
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
        #endregion

        #region Обработчики нажатий кнопок (вызывают события)
        private void ViolatorsForm_Load(object sender, EventArgs e)
        {
            FormLoad?.Invoke(this, EventArgs.Empty);
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            SearchClicked?.Invoke(this, EventArgs.Empty);
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            BackClicked?.Invoke(this, EventArgs.Empty);
        }

        private void RemoveRuleViolatorsButton_Click(object sender, EventArgs e)
        {
            RemoveViolatorsClicked?.Invoke(this, EventArgs.Empty);
        }
        #endregion
    }
}