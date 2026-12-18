using BusinessLogical;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Windows.Input;
using Shared;

namespace WpfViewModel
{
    /// <summary>
    /// Модель представления окна сущности
    /// </summary>
    public class ResidentViewModel : BaseViewModel
    {
        /// <summary>
        /// Выбранная сущность (dto-объект)
        /// </summary>
        public ResidentEventArgs SelectedResident { get; set; }

        private readonly ILogic _logic;
        private readonly IShowMessage _messageService;
        private readonly IDialog _dialogService;

        /// <summary>
        /// Команда "Редактировать"
        /// </summary>
        public ICommand Edit { get; }

        /// <summary>
        /// Команда "Удалить"
        /// </summary>
        public ICommand Delete { get; }

        /// <summary>
        /// Команда "Назад"
        /// </summary>
        public ICommand Back { get; }

        /// <summary>
        /// Конструктор модели представления окна сущности
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        /// <param name="residentEventArgs">Выбранная сущность (dto-объект)</param>
        public ResidentViewModel(ILogic logic, ViewModelManager viewModelManager, ResidentEventArgs residentEventArgs) : base(viewModelManager)
        {
            _logic = logic;
            _messageService = _viewModelManager.MessageService;
            _dialogService = _viewModelManager.DialogService;

            SelectedResident = residentEventArgs;

            Edit = new RelayCommand(OnEdit);
            Delete = new RelayCommand(OnDelete);
            Back = new RelayCommand(OnBack);
            _viewModelManager.OnViewModelClosed += OnViewModelClosed;
        }

        private void OnViewModelClosed(BaseViewModel vm)
        {
            if (vm is ResidentRedactionViewModel)
            {
                if (SelectedResident != null)
                {
                    Resident updated = _logic.Residents.FirstOrDefault(r => r.Id == SelectedResident.Id);
                    if (updated != null)
                    {
                        SelectedResident = ResidentMapper.ResidentToDto(updated);
                        OnPropertyChanged(nameof(SelectedResident));
                    }
                }
            }
        }
        private void OnEdit() { _viewModelManager.OpenResidentRedactionViewModel(SelectedResident); }
        private void OnDelete()
        {
            Resident residentToDelete = _logic.Residents.FirstOrDefault(r => r.Id == SelectedResident.Id);
            string message = $"Удалить жителя {residentToDelete.ResidentParams.LastName} {residentToDelete.ResidentParams.FirstName}?";

            if (_dialogService.Confirm(message, "Подтверждение"))
            {
                string em = _logic.DeleteResident(residentToDelete);
                _messageService.ShowMessage(em);

                _viewModelManager.CloseViewModel(this);
            }
        }

        private void OnBack() { _viewModelManager.CloseViewModel(this); }
    }
}