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
    /// <summary>
    /// Модель представления главного окна
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly ILogic _logic;
        private IShowMessage _messageService;
        private ISoundPlayer _soundService;

        /// <summary>
        /// Команда "Жители"
        /// </summary>
        public ICommand Residents { get; }

        /// <summary>
        /// Команда "Больные"
        /// </summary>
        public ICommand IllResidents { get; }

        /// <summary>
        /// Команда "Нарушители"
        /// </summary>
        public ICommand Violators { get; }

        /// <summary>
        /// Команда "Должники"
        /// </summary>
        public ICommand Debtors { get; }

        /// <summary>
        /// Команда "Списать аренду за день"
        /// </summary>
        public ICommand ChargeAll { get; }

        /// <summary>
        /// Команда "Выйти"
        /// </summary>
        public ICommand Exit { get; }

        /// <summary>
        /// Конструктор модели представления главного окна
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="viewModelManager">Менеджер модели представления</param>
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

        /// <summary>
        /// Инициализировать модель представления главного окна
        /// </summary>
        public void Initialize() { _viewModelManager.OpenViewModel(this); }
    }
}