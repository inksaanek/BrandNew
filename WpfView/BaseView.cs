using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfViewModel;

namespace WpfView
{
    /// <summary>
    /// Базовый класс для всех представлений (окон) WPF.
    /// Обеспечивает связь с ViewModel и общую логику закрытия.
    /// </summary>
    public abstract class BaseView : Window
    {
        /// <summary>
        /// Инициализирует базовый класс представления.
        /// </summary>
        protected BaseView()
        {
            // Общие настройки для всех окон
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;
        }

        /// <summary>
        /// Устанавливает ViewModel в качестве DataContext и подписывается на события.
        /// </summary>
        /// <param name="viewModel">Модель представления</param>
        public void SetViewModel(BaseViewModel viewModel)
        {
            DataContext = viewModel;
        }
    }
}
