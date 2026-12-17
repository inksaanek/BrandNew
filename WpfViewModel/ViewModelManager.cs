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
    /// <summary>
    /// Менеджер модели представления
    /// </summary>
    public class ViewModelManager
    {
        private ILogic _logic;

        /// <summary>
        /// Событие "Создана модель представления"
        /// </summary>
        public event Action<BaseViewModel> OnViewModelCreated;

        /// <summary>
        /// Событие "Закрыта модель представления"
        /// </summary>
        public event Action<BaseViewModel> OnViewModelClosed;
        
        /// <summary>
        /// Сервис вывода сообщений пользователю
        /// </summary>
        public IShowMessage MessageService { get; }
        
        /// <summary>
        /// Сервис диалоговых окон подтверждения
        /// </summary>
        public IDialog DialogService { get; }

        /// <summary>
        /// Сервис воспроизведения аудиофайлов
        /// </summary>
        public ISoundPlayer SoundService { get; }

        /// <summary>
        /// Конструктор менеджера модели представления
        /// </summary>
        /// <param name="logic">Объединение фасадов бизнес-логики</param>
        /// <param name="messageService">Сервис вывода сообщений пользователю</param>
        /// <param name="dialogService">Сервис диалоговых окон подтверждения</param>
        /// <param name="soundService">Сервис воспроизведения аудиофайлов</param>
        public ViewModelManager(ILogic logic, IShowMessage messageService,  IDialog dialogService, ISoundPlayer soundService)
        {
            _logic = logic;
            MessageService = messageService;
            DialogService = dialogService;
            SoundService = soundService;
        }

        /// <summary>
        /// Запуск модели представления главного окна
        /// </summary>
        public void Start()
        {
            MainViewModel mainViewModel = new MainViewModel(_logic, this);
            mainViewModel.Initialize();
        }

        /// <summary>
        /// Открыть модель представления
        /// </summary>
        /// <param name="viewModel">Модель представления</param>
        public void OpenViewModel(BaseViewModel viewModel)
        {
            OnViewModelCreated?.Invoke(viewModel);
        }

        /// <summary>
        /// Закрыть модель представления
        /// </summary>
        /// <param name="viewModel">Модель представления</param>
        public void CloseViewModel(BaseViewModel viewModel)
        {
            OnViewModelClosed?.Invoke(viewModel);
        }

        /// <summary>
        /// Открыть модель представления окна редактирования сущности
        /// </summary>
        /// <param name="dto">Состояние сущности (dto-объект)</param>
        public void OpenResidentRedactionViewModel(ResidentEventArgs dto)
        {
            ResidentRedactionViewModel residentRedactionViewModel = new ResidentRedactionViewModel(_logic, this, dto);
            OpenViewModel(residentRedactionViewModel);
        }

        /// <summary>
        /// Открыть модель представления окна нарушителей
        /// </summary>
        public void OpenViolatorsViewModel()
        {
            ViolatorsViewModel violatorsViewModel = new ViolatorsViewModel(_logic, this);
            OpenViewModel(violatorsViewModel);
        }

        /// <summary>
        /// Открыть модель представления окна сущности
        /// </summary>
        /// <param name="dto">Состояние сущности (dto-объект)</param>
        public void OpenResidentViewModel(ResidentEventArgs dto) 
        {
            ResidentViewModel residentViewModel = new ResidentViewModel(_logic, this, dto);
            OpenViewModel(residentViewModel);
        }

        /// <summary>
        /// Открыть модель представления окна сущностей
        /// </summary>
        public void OpenResidentListViewModel()
        {
            ResidentListViewModel residentListViewModel = new ResidentListViewModel(_logic, this);
            OpenViewModel(residentListViewModel);
        }

        /// <summary>
        /// Открыть модель представления окна больных
        /// </summary>
        public void OpenIllnessViewModel() 
        {
            IllnessViewModel illnessViewModel = new IllnessViewModel(_logic, this);
            OpenViewModel(illnessViewModel);
        }

        /// <summary>
        /// Открыть модель представления окна должников
        /// </summary>
        public void OpenDebtorsViewModel()
        {
            DebtorsViewModel debtorsViewModel = new DebtorsViewModel(_logic, this);
            OpenViewModel(debtorsViewModel);
        }
    }
}