using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace WpfViewModel
{
    public class ViewModelManager
    {
        private ILogic _logic;
        public event Action<BaseViewModel> OnViewModelCreated;
        public event Action<BaseViewModel> OnViewModelClosed;
        public IShowMessage MessageService { get; }
        public IDialog DialogService { get; }
        public ISoundPlayer SoundService { get; }
        public ViewModelManager(ILogic logic, IShowMessage messageService,  IDialog dialogService, ISoundPlayer soundService)
        {
            _logic = logic;
            MessageService = messageService;
            DialogService = dialogService;
            SoundService = soundService;
        }
        public void Start()
        {
            MainViewModel mainViewModel = new MainViewModel(_logic, this);
            mainViewModel.Initialize();
        }

        public void OpenViewModel(BaseViewModel viewModel)
        {
            OnViewModelCreated?.Invoke(viewModel);
        }

        public void CloseViewModel(BaseViewModel viewModel)
        {
            OnViewModelClosed?.Invoke(viewModel);
        }

        public void OpenResidentRedactionViewModel(ResidentEventArgs dto)
        {
            ResidentRedactionViewModel residentRedactionViewModel = new ResidentRedactionViewModel(_logic, this, dto);
            OpenViewModel(residentRedactionViewModel);
        }

        public void OpenViolatorsViewModel()
        {
            ViolatorsViewModel violatorsViewModel = new ViolatorsViewModel(_logic, this);
            OpenViewModel(violatorsViewModel);
        }
        public void OpenResidentViewModel(ResidentEventArgs dto) 
        {
            ResidentViewModel residentViewModel = new ResidentViewModel(_logic, this, dto);
            OpenViewModel(residentViewModel);
        }
        public void OpenResidentListViewModel()
        {
            ResidentListViewModel residentListViewModel = new ResidentListViewModel(_logic, this);
            OpenViewModel(residentListViewModel);
        }
        public void OpenIllnessViewModel() 
        {
            IllnessViewModel illnessViewModel = new IllnessViewModel(_logic, this);
            OpenViewModel(illnessViewModel);
        }
        public void OpenDebtorsViewModel()
        {
            DebtorsViewModel debtorsViewModel = new DebtorsViewModel(_logic, this);
            OpenViewModel(debtorsViewModel);
        }
    }
}
