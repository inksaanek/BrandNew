using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfViewModel
{
    /// <summary>
    /// Модель представления окна редактирования сущности
    /// </summary>
    public class ResidentRedactionViewModel : BaseViewModel
    {
        private readonly ILogic _logic;
        private IShowMessage _messageService;

        /// <summary>
        /// Доступные типы предупреждений
        /// </summary>
        public List<string> AvailableWarningTypes { get; }
        
        /// <summary>
        /// Доступные болезни
        /// </summary>
        public List<string> AvailableIllnesses { get; }
        
        /// <summary>
        /// Коллекция предупреждений
        /// </summary>
        public ObservableCollection<string> WarningsList { get; set; } = new ObservableCollection<string>();

        /// <summary>
        /// Коллекция болезней
        /// </summary>
        public ObservableCollection<string> IllnessesList { get; set; } = new ObservableCollection<string>();

        /// <summary>
        /// Выбранная сущность (dto-объект)
        /// </summary>
        public ResidentEventArgs Resident { get; }
        
        private string _firstName;
        
        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        private string _lastName;
        
        /// <summary>
        /// Фамилия
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        private string _patronymic;
        
        /// <summary>
        /// Отчество
        /// </summary>
        public string Patronymic
        {
            get { return _patronymic; }
            set { _patronymic = value; OnPropertyChanged(nameof(Patronymic)); }
        }

        private int _age;
        
        /// <summary>
        /// Возраст
        /// </summary>
        public int Age
        {
            get { return _age; }
            set { _age = value; OnPropertyChanged(nameof(Age)); }
        }

        private int _roomNumber;
        
        /// <summary>
        /// Номер комнаты
        /// </summary>
        public int RoomNumber
        {
            get { return _roomNumber; }
            set { _roomNumber = value; OnPropertyChanged(nameof(RoomNumber)); }
        }

        private int _balance;
        
        /// <summary>
        /// Баланс
        /// </summary>
        public int Balance
        {
            get { return _balance; }
            set { _balance = value; OnPropertyChanged(nameof(Balance)); }
        }

        private int _health;
        
        /// <summary>
        /// Здоровье
        /// </summary>
        public int Health
        {
            get { return _health; }
            set { _health = value; OnPropertyChanged(nameof(Health)); }
        }

        private string _selectedIllness;
        
        /// <summary>
        /// Выбранная болезнь
        /// </summary>
        public string SelectedIllness
        {
            get { return _selectedIllness; }
            set { _selectedIllness = value; OnPropertyChanged(nameof(SelectedIllness)); }
        }

        private string _treatmentInput;
        
        /// <summary>
        /// Текст назначенного лечения
        /// </summary>
        public string TreatmentInput
        {
            get { return _treatmentInput; }
            set { _treatmentInput = value; OnPropertyChanged(nameof(TreatmentInput)); }
        }

        private string _selectedWarningType;
        
        /// <summary>
        /// Выбранный тип предупреждения
        /// </summary>
        public string SelectedWarningType
        {
            get { return _selectedWarningType; }
            set { _selectedWarningType = value; OnPropertyChanged(nameof(SelectedWarningType)); }
        }

        private string _warningMessageInput;
        
        /// <summary>
        /// Текст предупреждения
        /// </summary>
        public string WarningMessageInput
        {
            get { return _warningMessageInput; }
            set { _warningMessageInput = value; OnPropertyChanged(nameof(WarningMessageInput)); }
        }

        private string _selectedWarning;
        
        /// <summary>
        /// Выбранное предупреждение
        /// </summary>
        public string SelectedWarning
        {
            get { return _selectedWarning; }
            set { _selectedWarning = value; OnPropertyChanged(nameof(SelectedWarning)); }
        }

        private string _selectedIllnessItem;
        
        /// <summary>
        /// Выбранная болезнь (оформленная)
        /// </summary>
        public string SelectedIllnessItem
        {
            get { return _selectedIllnessItem; }
            set { _selectedIllnessItem = value; OnPropertyChanged(nameof(SelectedIllnessItem)); }
        }

        /// <summary>
        /// Команда "Добавить предупреждение"
        /// </summary>
        public ICommand AddWarning { get; }

        /// <summary>
        /// Команда "Удалить предупреждение"
        /// </summary>
        public ICommand RemoveWarning { get; }

        /// <summary>
        /// Команда "Добавить болезнь"
        /// </summary>
        public ICommand AddIllness { get; }

        /// <summary>
        /// Команда "Удалить болезнь"
        /// </summary>
        public ICommand RemoveIllness { get; }

        /// <summary>
        /// Команда "Сохранить"
        /// </summary>
        public ICommand Save { get; }

        /// <summary>
        /// Команда "Отменить"
        /// </summary>
        public ICommand Cancel { get; }

        /// <summary>
        /// Конструктор модели представления окна редактирования сущности
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        /// <param name="residentEventArgs">Свойства сущности (dto-объект)</param>
        public ResidentRedactionViewModel(ILogic logic, ViewModelManager viewModelManager, ResidentEventArgs residentEventArgs) : base(viewModelManager)
        {
            Resident = residentEventArgs;
            _logic = logic;
            _messageService = _viewModelManager.MessageService;

            AvailableWarningTypes = Dictionaries.WarningTypes;
            AvailableIllnesses = Dictionaries.Illnesses;

            AddWarning = new RelayCommand(OnAddWarning);
            RemoveWarning = new RelayCommand(OnRemoveWarning);
            AddIllness = new RelayCommand(OnAddIllness);
            RemoveIllness = new RelayCommand(OnRemoveIllness);
            Save = new RelayCommand(OnSave);
            Cancel = new RelayCommand(OnCancel);

            if (Resident != null)
            {
                FirstName = Resident.FirstName;
                LastName = Resident.LastName;
                Patronymic = Resident.Patronymic;
                Age = Resident.Age;
                RoomNumber = Resident.RoomNumber;
                Balance = Resident.Balance;
                Health = Resident.Health;

                SelectedWarningType = AvailableWarningTypes.FirstOrDefault();
                SelectedIllness = AvailableIllnesses.FirstOrDefault();
                RefreshLists();
            }
        }

        private void RefreshLists()
        {
            WarningsList.Clear();
            IllnessesList.Clear();

            Resident original = _logic.Residents.FirstOrDefault(r => r.Id == Resident.Id);
            if (original == null) { return; }
            foreach (Warning warning in original.ResidentParams.Warnings)
            {
                string typeText = warning.warningType == Warning.WarningType.DisciplinaryOffense ? "Дисциплинарный проступок" : "Антисанитария";
                WarningsList.Add($"{typeText}: {warning.Message}");
            }

            foreach (var kvp in original.ResidentParams.HealthPrescriptions)
            {
                IllnessesList.Add($"{kvp.Key}: {kvp.Value}");
            }

            UpdateHealth(original);
        }

        private void UpdateHealth(Resident resident) { Health = resident.ResidentParams.Health; }

        private void OnCancel() { _viewModelManager.CloseViewModel(this); }

        private void OnSave()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                _messageService.ShowMessage("Имя и фамилия обязательны");
                return;
            }

            if (Resident == null)
            {
                List<Warning> warnings = new List<Warning>();
                ResidentParams rp = new ResidentParams(FirstName, LastName, Patronymic, Age, RoomNumber, Balance, 100, warnings);
                string em = _logic.CreateResident(rp);
                _messageService.ShowMessage(em);
                _viewModelManager.CloseViewModel(this);
                return;
            }

            Resident original = _logic.Residents.FirstOrDefault(r => r.Id == Resident.Id);

            if (original != null)
            {
                int index = _logic.Residents.IndexOf(original);

                _logic.UpdateResidentParameter("firstname", index, FirstName);
                _logic.UpdateResidentParameter("lastname", index, LastName);
                _logic.UpdateResidentParameter("patronymic", index, Patronymic);
                _logic.UpdateResidentParameter("age", index, Age);
                _logic.UpdateResidentParameter("roomnumber", index, RoomNumber);
                _logic.UpdateResidentParameter("balance", index, Balance);
            }

            _messageService.ShowMessage("Изменения сохранены");
            _viewModelManager.CloseViewModel(this);
        }

        private void OnAddIllness()
        {
            if (Resident == null) { _messageService.ShowMessage("Сначала сохраните жителя"); return; }
            if (string.IsNullOrWhiteSpace(TreatmentInput)) { _messageService.ShowMessage("Введите лечение"); return; }

            string value = SelectedIllness + "*" + TreatmentInput;

            Resident original = _logic.Residents.FirstOrDefault(r => r.Id == Resident.Id);
            int index = _logic.Residents.IndexOf(original);

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("healthprescriptions", index, value);
                _messageService.ShowMessage(em);
                RefreshLists();
            }
        }

        private void OnRemoveIllness()
        {
            if (Resident == null || string.IsNullOrEmpty(SelectedIllnessItem)) { return; }

            string value = SelectedIllnessItem.Replace(": ", "*") + "-1";
            int index = _logic.Residents.IndexOf(_logic.Residents.FirstOrDefault(r => r.Id == Resident.Id));

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("healthprescriptions", index, value);
                _messageService.ShowMessage(em);
                RefreshLists();
            }
        }

        private void OnAddWarning()
        {
            if (Resident == null) { _messageService.ShowMessage("Сначала сохраните жителя"); return; }
            if (string.IsNullOrWhiteSpace(WarningMessageInput)) { _messageService.ShowMessage("Введите сообщение предупреждения"); return; }

            string type = SelectedWarningType == "Дисциплинарные нарушения" ? Warning.WarningType.DisciplinaryOffense.ToString() : Warning.WarningType.AntiSanitation.ToString();
            string value = type + "*" + WarningMessageInput;

            Resident original = _logic.Residents.FirstOrDefault(r => r.Id == Resident.Id);
            int index = _logic.Residents.IndexOf(original);

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("warnings", index, value);
                _messageService.ShowMessage(em);
                RefreshLists();
            }
        }

        private void OnRemoveWarning()
        {
            if (Resident == null || string.IsNullOrEmpty(SelectedWarning)) { return; }
            Resident original = _logic.Residents.FirstOrDefault(r => r.Id == Resident.Id);

            string type = SelectedWarning.StartsWith("Дисциплинарный") ? Warning.WarningType.DisciplinaryOffense.ToString() : Warning.WarningType.AntiSanitation.ToString();
            string msg = SelectedWarning.Substring(SelectedWarning.IndexOf(": ") + 2);
            string value = $"{type}*{msg}-1";

            int index = _logic.Residents.IndexOf(original);

            if (index != -1)
            {
                string em = _logic.UpdateResidentParameter("warnings", index, value);
                _messageService.ShowMessage(em);
                RefreshLists();
            }
        }
    }
}