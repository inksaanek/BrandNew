using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Shared
{
    /// <summary>
    /// Реализация паттерна "Команда"
    /// </summary>
    public class RelayCommand : ICommand
    {
        /// <summary>
        /// Событие "Изменение возможности выполнения команды"
        /// </summary>
        public event EventHandler CanExecuteChanged;
        private readonly Action _execute;
        
        /// <summary>
        /// Делегат проверки возможности выполнения команды
        /// </summary>
        public readonly Func<bool> _canExecute;
        
        /// <summary>
        /// Проверка возможности выполнения команды
        /// </summary>
        /// <param name="parameter">Параметр команды</param>
        /// <returns>Значение true/false в зависимости от возможности выполнения команды</returns>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null ? true : _canExecute();
        }

        /// <summary>
        /// Выполнение команды
        /// </summary>
        /// <param name="parameter">Параметр команды</param>
        public void Execute(object parameter)
        {
            _execute();
        }

        /// <summary>
        /// Конструктор команды с условием выполнения
        /// </summary>
        /// <param name="Execute">Действие команды</param>
        /// <param name="CanExecute">Условие выполнения</param>
        public RelayCommand(Action Execute, Func<bool> CanExecute)
        {
            _execute = Execute;
            _canExecute = CanExecute;
        }

        /// <summary>
        /// Конструктор команды
        /// </summary>
        /// <param name="Execute">Действие команды</param>
        public RelayCommand(Action Execute)
        {
            _execute = Execute;
        }
    }
}