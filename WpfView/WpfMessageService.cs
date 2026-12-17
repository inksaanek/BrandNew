using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Shared;

namespace WpfView
{
    /// <summary>
    /// Сервис вывода сообщений пользователю
    /// </summary>
    public class WpfMessageService : IShowMessage
    {
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }
    }
}
