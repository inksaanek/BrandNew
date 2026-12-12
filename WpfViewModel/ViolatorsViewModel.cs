using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using System.Windows.Input;
namespace WpfViewModel
{
    public class ViolatorsViewModel : BaseListViewModel
    {
        private List<string> AvailableWarningTypes = Dictionaries.WarningTypes;

        private readonly ILogic _logic;
        private IShowMessage MessageService;
        private string _selectedWarningMode;

        public ICommand Find { get; }
        public ICommand EvictAllViolators { get; }
        public ICommand Back { get; }

        public string SelectedWarningMode { get { return _selectedWarningMode; } set { _selectedWarningMode = value; OnPropertyChanged(nameof(SelectedWarningMode)); } }
        public ViolatorsViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;
            MessageService = _viewModelManager.MessageService;

            Find = new RelayCommand(OnFind);
            EvictAllViolators = new RelayCommand(OnEvictAllViolators);
            Back = new RelayCommand(OnBack);

            LoadData();
        }

        private void OnFind() { LoadData(); }
        
        private void OnEvictAllViolators()
        {
            List<Resident> toEvict = GetSourceData();

            if (toEvict == null || toEvict.Count == 0)
            {
                MessageService.ShowMessage("Нарушителей нет!"); 
                return; 
            }
            foreach (Resident resident in toEvict) { _logic.DeleteResident(resident); }
            
            LoadData();
            MessageService.ShowMessage("Все нарушители успешно выселены!");
        }
        
        private void OnBack() { _viewModelManager.CloseViewModel(this); }
        
        protected override List<Resident> GetSourceData()
        {
            return GetViolatorsBySelectedWarningMode();
        }

        private List<Resident> GetViolatorsBySelectedWarningMode()
        {
            if (_selectedWarningMode == AvailableWarningTypes[0]) { return _logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense); }
            else if (_selectedWarningMode == AvailableWarningTypes[1]) { return _logic.GetRuleViolators(Warning.WarningType.AntiSanitation); }
            else { return _logic.GetRuleViolators(); }
        }
    }
}
