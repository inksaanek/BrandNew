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

        public ICommand Residents { get; }
        public ICommand IllResidents { get; }
        public ICommand Violators { get; }
        public ICommand Debtors { get; }
        public ICommand ChargeAll { get; }
        public ICommand Exit { get; }

        public MainViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;

            Residents = new RelayCommand(OnResidents);
            IllResidents = new RelayCommand(OnIllResidents);
            Violators = new RelayCommand(OnViolators);
            Debtors = new RelayCommand(OnChargeAll);
            ChargeAll = new RelayCommand(OnChargeAll);
            Exit = new RelayCommand(OnExit);
        }

        private void OnExit() { _viewModelManager.CloseViewModel(this); }
        private void OnChargeAll() { _logic.ChargeDaily(); ExitMessage = "ВСТАВЬЕ СООБЩЕНИЕ"; }
        private void OnViolators() { _viewModelManager.OpenViolatorsViewModel(); }

        private void OnIllResidents() { _viewModelManager.OpenIllnessViewModel(); }

        private void OnResidents() { _viewModelManager.OpenResidentListViewModel(); }

        public void Initialize() { _viewModelManager.OpenViewModel(this); }


    }
}
