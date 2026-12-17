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
    /// Создание окон на основе переданной модели представления
    /// </summary>
    public class ViewFactory
    {
        /// <summary>
        /// Создать окно на основе переданной модели представления
        /// </summary>
        /// <param name="viewModel">Модель представления</param>
        /// <returns>Окно</returns>
        /// <exception cref="ArgumentException">Если передана неверная модель представления</exception>
        public Window CreateView(BaseViewModel viewModel)
        {
            if (viewModel is DebtorsViewModel) { return new DebtorsWindow(); }
            else if (viewModel is IllnessViewModel) { return new IllnessWindow(); }
            else if (viewModel is MainViewModel) { return new MainWindow(); }
            else if (viewModel is ResidentListViewModel) { return new ResidentListWindow(); }
            else if (viewModel is ResidentRedactionViewModel) { return new ResidentRedactionWindow(); }
            else if (viewModel is ResidentViewModel) { return new ResidentWindow(); }
            else if (viewModel is ViolatorsViewModel) { return new ViolatorsWindow(); }
            else { throw new ArgumentException($"Неверный вид окна!"); }
        }
    }
}
