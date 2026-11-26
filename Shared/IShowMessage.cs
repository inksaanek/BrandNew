using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Интерфейс для отображения сообщений
    /// </summary>
    public interface IShowMessage
    {
        /// <summary>
        /// Вывести окно с сообщением
        /// </summary>
        /// <param name="message">Сообщение</param>
        void ShowMessage(string message);
    }
}
