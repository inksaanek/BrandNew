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
    public class ResidentViewModel : BaseViewModel
    {
        public ResidentEventArgs SelectedResident { get; set; }

        private readonly ILogic _logic;
        private readonly IShowMessage _messageService;
        private readonly IDialog _dialogService;

        public ICommand Edit { get; }
        public ICommand Delete { get; }
        public ICommand Back { get; }

        public ResidentViewModel(ILogic logic, ViewModelManager viewModelManager, ResidentEventArgs residentEventArgs) : base(viewModelManager)
        {
            _logic = logic;
            _messageService = _viewModelManager.MessageService;
            _dialogService = _viewModelManager.DialogService;

            SelectedResident = residentEventArgs;

            Edit = new RelayCommand(OnEdit);
            Delete = new RelayCommand(OnDelete);
            Back = new RelayCommand(OnBack);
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
