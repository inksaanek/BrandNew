using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfViewModel;
using BusinessLogical;
using System.Windows;

namespace WpfView
{
    /// <summary>
    /// Менеджер представления
    /// </summary>
    public class ViewManager
    {
        private readonly ViewFactory _viewFactory;

        /// <summary>
        /// Конструктор менеджера представления
        /// </summary>
        public ViewManager()
        {
            _viewFactory = new ViewFactory();
        }

        /// <summary>
        /// Запуск менеджера модели представления
        /// </summary>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        public void Start(ViewModelManager viewModelManager)
        {
            viewModelManager.Start();
        }

        /// <summary>
        /// Подписка на события менеджера модели представления
        /// </summary>
        /// <param name="viewModelManager">Менеджер модели представления</param>
        public void Subscribe(ViewModelManager viewModelManager)
        {
            viewModelManager.OnViewModelCreated += ShowView;
            viewModelManager.OnViewModelClosed += CloseView;
        }

        private void ShowView(BaseViewModel viewModel)
        {
            Window window = _viewFactory.CreateView(viewModel);

            if (window is BaseView baseView)
            {
                baseView.SetViewModel(viewModel);
            }
            else
            {
                window.DataContext = viewModel;
            }

            if (viewModel is MainViewModel) { Application.Current.MainWindow = window; }
            window.Show();
        }

        private void CloseView(BaseViewModel viewModel)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window.DataContext == viewModel) { window.Close(); }
            }
        }
    }
}