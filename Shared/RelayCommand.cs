using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Shared
{
    public class RelayCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        private readonly Action _execute;
        public readonly Func<bool> _canExecute;
        public bool CanExecute(object parameter)
        {
            return _canExecute == null ? true : _canExecute();
        }

        public void Execute(object parameter)
        {
            _execute();
        }

        public RelayCommand(Action Execute, Func<bool> CanExecute)
        {
            _execute = Execute;
            _canExecute = CanExecute;
        }

        public RelayCommand(Action Execute)
        {
            _execute = Execute;
        }
    }
}
