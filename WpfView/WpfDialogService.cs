using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfView
{
    /// <summary>
    /// Сервис диалоговых окон подтверждения
    /// </summary>
    public class WpfDialogService : IDialog
    {
        public bool Confirm(string message, string title) => MessageBox.Show(message, title, MessageBoxButton.YesNo) == MessageBoxResult.Yes;
    }
}
