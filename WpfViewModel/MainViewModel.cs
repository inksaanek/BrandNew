using BusinessLogical;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfViewModel
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ILogic _logic;
        private IShowMessage _messageService;
        private ISoundPlayer _soundService;
        public ICommand Residents { get; }
        public ICommand IllResidents { get; }
        public ICommand Violators { get; }
        public ICommand Debtors { get; }
        public ICommand ChargeAll { get; }
        public ICommand Exit { get; }

        public MainViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;
            _messageService = _viewModelManager.MessageService;
            _soundService = _viewModelManager.SoundService;

            Residents = new RelayCommand(OnResidents);
            IllResidents = new RelayCommand(OnIllResidents);
            Violators = new RelayCommand(OnViolators);
            Debtors = new RelayCommand(OnDebtors);
            ChargeAll = new RelayCommand(OnChargeAll);
            Exit = new RelayCommand(OnExit);
        }

        private void OnExit() { _viewModelManager.CloseViewModel(this); }
        private void OnChargeAll()
        { 
            string result = _logic.ChargeDaily();
            if (!result.StartsWith("Ошибка"))
            {
                _soundService.PlaySync("here comes the money.wav");
                _soundService.Play("money2.wav");
            }
            _messageService.ShowMessage(result);
        }
        private void OnViolators() { _viewModelManager.OpenViolatorsViewModel(); }
        private void OnDebtors() { _viewModelManager.OpenDebtorsViewModel(); }
        private void OnIllResidents() { _viewModelManager.OpenIllnessViewModel(); }
        private void OnResidents() { _viewModelManager.OpenResidentListViewModel(); }
        public void Initialize() { _viewModelManager.OpenViewModel(this); }
    }
}
