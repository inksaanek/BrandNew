using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Shared;

namespace EldersResidence
{
    /// <summary>
    /// Форма поиска больных жителей по названию болезни.
    /// </summary>
    public partial class IllnessForm : Form, IIllnessForm<Resident>
    {
        /// <summary>
        /// Создаёт форму поиска больных.
        /// </summary>
        public IllnessForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            FillIllnessesCombo();
        }

        #region События (View -> Presenter)
        public event EventHandler FormLoad;
        public event EventHandler SearchClicked;
        public event EventHandler BackClicked;
        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;
        #endregion

        #region Свойства (View -> Presenter)
        public IEnumerable<Resident> Residents => new List<Resident>();

        /// <summary>
        /// Выбранная болезнь.
        /// </summary>
        public string SelectedIllness => comboBoxIllness.SelectedItem?.ToString();
        #endregion

        #region Методы интерфейса (Presenter -> View)

        /// <summary>
        /// Заполняет таблицу больными на основе переданных данных.
        /// </summary>
        public void RedrawForm(IEnumerable<ResidentEventArgs> data)
        {
            dataGridViewIll.Rows.Clear();
            foreach (var resident in data)
            {
                dataGridViewIll.Rows.Add(
                    resident.FirstName,
                    resident.LastName,
                    resident.Patronymic,
                    resident.Age,
                    resident.RoomNumber,
                    resident.Health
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
        #endregion

        #region Вспомогательные методы (для дизайнера)
        /// <summary>
        /// Заполняет ComboBox болезней.
        /// </summary>
        private void FillIllnessesCombo()
        {
            comboBoxIllness.Items.Clear();
            comboBoxIllness.Items.Add("Простуда");
            comboBoxIllness.Items.Add("Грипп");
            comboBoxIllness.Items.Add("Давление");
            comboBoxIllness.Items.Add("Диабет");
            comboBoxIllness.Items.Add("Артрит");
            comboBoxIllness.Items.Add("Слабоумие");
            comboBoxIllness.Items.Add("Аритмия");
            comboBoxIllness.SelectedIndex = 0;
        }
        #endregion

        #region Обработчики нажатий кнопок (вызывают события)
        private void IllnessForm_Load(object sender, EventArgs e)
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
        #endregion
    }
}