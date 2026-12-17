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
    /// <summary>
    /// Модель представления окна нарушителей
    /// </summary>
    public class ViolatorsViewModel : BaseListViewModel
    {
        /// <summary>
        /// Список доступных типов предупреждений
        /// </summary>
        public List<string> AvailableWarningTypes { get; }

        private readonly ILogic _logic;
        private IShowMessage _messageService;

        private string _selectedWarningMode;

        /// <summary>
        /// Выбранный тип предупреждения
        /// </summary>
        public string SelectedWarningMode { get { return _selectedWarningMode; } set { _selectedWarningMode = value; OnPropertyChanged(nameof(SelectedWarningMode)); } }

        /// <summary>
        /// Команда "Поиск"
        /// </summary>
        public ICommand Find { get; }

        /// <summary>
        /// Команда "Выселить всех нарушителей"
        /// </summary>
        public ICommand EvictAllViolators { get; }

        /// <summary>
        /// Команда "Назад"
        /// </summary>
        public ICommand Back { get; }

        /// <summary>
        /// Конструктор модели представления окна нарушителей
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        public ViolatorsViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;
            _messageService = _viewModelManager.MessageService;
            AvailableWarningTypes = Dictionaries.WarningTypes;

            Find = new RelayCommand(OnFind);
            EvictAllViolators = new RelayCommand(OnEvictAllViolators);
            Back = new RelayCommand(OnBack);

            SelectedWarningMode = AvailableWarningTypes[0];
        }

        private void OnFind() { LoadData(); }
        
        private void OnEvictAllViolators()
        {
            List<Resident> toEvict = GetSourceData();

            if (toEvict == null || toEvict.Count == 0)
            {
                _messageService.ShowMessage("Нарушителей нет!"); 
                return; 
            }
            foreach (Resident resident in toEvict) { _logic.DeleteResident(resident); }
            
            LoadData();
            _messageService.ShowMessage("Все нарушители успешно выселены!");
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