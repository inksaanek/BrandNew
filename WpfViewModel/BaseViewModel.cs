using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfViewModel
{
    /// <summary>
    /// Абстрактная базовая модель представления
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        protected readonly ViewModelManager _viewModelManager;

        protected BaseViewModel(ViewModelManager viewModelManager)
        {
            _viewModelManager = viewModelManager;
        }

        /// <summary>
        /// Событие изменения состояния
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}