using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfViewModel
{
    /// <summary>
    /// Модель представления окна сущностей
    /// </summary>
    public class ResidentListViewModel : BaseListViewModel
    {
        private readonly ILogic _logic;
        private IShowMessage _messageService;
        private IDialog _dialogService;

        /// <summary>
        /// Команда "Добавить"
        /// </summary>
        public ICommand Add { get; }

        /// <summary>
        /// Команда "Удалить"
        /// </summary>
        public ICommand Remove { get; }

        /// <summary>
        /// Команда "Открыть"
        /// </summary>
        public ICommand Open { get; }

        /// <summary>
        /// Команда "Назад"
        /// </summary>
        public ICommand Back { get; }

        private ResidentEventArgs _selectedResident;
        
        /// <summary>
        /// Выбранная сущность (dto-объект)
        /// </summary>
        public ResidentEventArgs SelectedResident
        {
            get { return _selectedResident; }
            set { _selectedResident = value; OnPropertyChanged(nameof(SelectedResident)); }
        }

        /// <summary>
        /// Конструктор модели представления окна сущностей
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        public ResidentListViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;
            _messageService = viewModelManager.MessageService;
            _dialogService = viewModelManager.DialogService;

            LoadData();

            Add = new RelayCommand(OnAdd);
            Remove = new RelayCommand(OnRemove);
            Open = new RelayCommand(OnOpen);
            Back = new RelayCommand(OnBack);
            _viewModelManager.OnViewModelClosed += OnViewModelClosed;
        }

        private void OnViewModelClosed(BaseViewModel vm)
        {
            if (vm is ResidentRedactionViewModel || vm is ResidentViewModel)
            {
                LoadData();
            }
        }

        private void OnAdd() { _viewModelManager.OpenResidentRedactionViewModel(null); }

        private void OnRemove()
        {
            if (SelectedResident == null) { _messageService.ShowMessage("Выберите жителя в таблице"); return; }

            Resident original = _logic.Residents.FirstOrDefault(r => r.Id == SelectedResident.Id);
            if (original == null) { return; }

            string message = string.Format("Удалить жителя {0} {1}?", original.ResidentParams.LastName, original.ResidentParams.FirstName);
            if (_dialogService.Confirm(message, "Подтверждение"))
            {
                string em = _logic.DeleteResident(original);
                _messageService.ShowMessage(em);
                Items.Remove(SelectedResident);
            }
        }

        private void OnOpen()
        {
            if (SelectedResident == null)
            {
                _messageService.ShowMessage("Выберите жителя");
                return;
            }
            _viewModelManager.OpenResidentViewModel(SelectedResident);
        }

        private void OnBack() { _viewModelManager.CloseViewModel(this); }
        protected override List<Resident> GetSourceData() { return _logic.Residents; }
    }
}