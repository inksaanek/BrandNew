using BusinessLogical;
using Model;
using System;
using Shared;
using System.Windows.Forms;
using System.Collections.Generic;

namespace EldersResidence
{
    public partial class ResidentsList : Form, IResidentListForm<Resident>
    {
        public ResidentsList()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public event EventHandler FormLoad;
        public event EventHandler OpenClicked;
        public event EventHandler AddClicked;
        public event EventHandler DeleteClicked;
        public event EventHandler BackClicked;
        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;

        public IEnumerable<Resident> Residents => new List<Resident>();

        public int SelectedResidentIndex
        {
            get
            {
                if (dataGridViewResidents.SelectedRows.Count > 0)
                    return dataGridViewResidents.SelectedRows[0].Index;
                return -1;
            }
        }

        public void RedrawForm(IEnumerable<ResidentEventArgs> data)
        {
            dataGridViewResidents.Rows.Clear();
            foreach (var resident in data)
            {
                dataGridViewResidents.Rows.Add(
                    resident.FirstName, resident.LastName, resident.Patronymic,
                    resident.Age, resident.RoomNumber, resident.Balance,
                    resident.Health, 0, 0
                );
            }
        }

        public void CloseForm() => this.Close();
        public void ShowMessage(string message) => MessageBox.Show(message);
        public bool Confirm(string message, string title) => MessageBox.Show(message, title, MessageBoxButtons.YesNo) == DialogResult.Yes;
        public void OpenResidentRedactionForm() { }

        private void ResidentsList_Load(object sender, EventArgs e) => FormLoad?.Invoke(this, EventArgs.Empty);
        private void buttonAdd_Click(object sender, EventArgs e) => AddClicked?.Invoke(this, EventArgs.Empty);
        private void buttonOpen_Click(object sender, EventArgs e) => OpenClicked?.Invoke(this, EventArgs.Empty);
        private void buttonDelete_Click(object sender, EventArgs e) => DeleteClicked?.Invoke(this, EventArgs.Empty);
        private void buttonBack_Click(object sender, EventArgs e) => BackClicked?.Invoke(this, EventArgs.Empty);
        private void dataGridViewResidents_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}