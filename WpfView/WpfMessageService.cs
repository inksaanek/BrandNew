using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Shared;

namespace WpfView
{
    public class WpfMessageService : IShowMessage
    {
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }
    }
}
