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
    /// Модель представления окна больных
    /// </summary>
    public class IllnessViewModel : BaseListViewModel
    {
        /// <summary>
        /// Список доступных болезней
        /// </summary>
        public List<string> AvailableIllnesses { get; }

        private readonly ILogic _logic;
        private IShowMessage _messageService;

        private string _selectedIllness;

        /// <summary>
        /// Команда "Найти"
        /// </summary>
        public ICommand Find { get; }
        
        /// <summary>
        /// Команда "Назад"
        /// </summary>
        public ICommand Back { get; }

        /// <summary>
        /// Выбранная болезнь
        /// </summary>
        public string SelectedIllness { get { return _selectedIllness; } set { _selectedIllness = value; OnPropertyChanged(nameof(SelectedIllness)); } }

        /// <summary>
        /// Конструктор модели представления окна больных
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        public IllnessViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager) 
        {
            _logic = logic;
            _messageService = _viewModelManager.MessageService;
            AvailableIllnesses = Dictionaries.Illnesses;

            Find = new RelayCommand(OnFind);
            Back = new RelayCommand(OnBack);

            if (AvailableIllnesses.Count > 0)
            {
                SelectedIllness = AvailableIllnesses[0];
            }

            LoadData();
        }

        private void OnFind()
        {
            if (string.IsNullOrEmpty(SelectedIllness))
            {
                _messageService.ShowMessage("Выберите болезнь");
                return;
            }

            LoadData();

            if (Items.Count == 0)
            {
                _messageService.ShowMessage("Больных с такой болезнью не найдено");
            }
        }
        private void OnBack() { _viewModelManager.CloseViewModel(this); }

        protected override List<Resident> GetSourceData()
        {
            if (string.IsNullOrEmpty(SelectedIllness)) return new List<Resident>();
            return _logic.GetIllResidents(SelectedIllness);
        }
    }
}