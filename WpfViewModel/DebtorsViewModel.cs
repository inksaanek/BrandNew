using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BusinessLogical;
using Model;
using Shared;

namespace WpfViewModel
{
    /// <summary>
    /// Модель представления окна должников
    /// </summary>
    public class DebtorsViewModel : BaseListViewModel
    {
        private readonly ILogic _logic;
        private IShowMessage _messageService;
        private ISoundPlayer _soundService;

        /// <summary>
        /// Команда "Выселить всех"
        /// </summary>
        public ICommand EvictAll { get; }
        
        /// <summary>
        /// Команда "Назад"
        /// </summary>
        public ICommand Back { get; }

        /// <summary>
        /// Конструктор модели представления окна должников
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        public DebtorsViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;
            _messageService = _viewModelManager.MessageService;
            _soundService = _viewModelManager.SoundService;

            EvictAll = new RelayCommand(OnEvictAll);
            Back = new RelayCommand(OnBack);

            LoadData();
        }

        private void OnEvictAll() 
        {
            List<Resident> debtors = _logic.GetDebtors();
            if (debtors.Count > 0)
            {
                foreach (Resident debtor in debtors)
                {
                    _logic.DeleteResident(debtor);
                }
                _soundService.Play("yay.wav");
                _messageService.ShowMessage("Все должники успешно выселены!");
                LoadData();
            }
            else
            {
                _messageService.ShowMessage("Должников нет!");
            }
        }

        private void OnBack() { _viewModelManager.CloseViewModel(this); }

        protected override List<Resident> GetSourceData()
        {
            return _logic.GetDebtors();
        }
    }
}