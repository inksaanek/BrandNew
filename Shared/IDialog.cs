using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Интерфейс для диалогового окна с выбором варианта ответа
    /// </summary>
    public interface IDialog
    {
        /// <summary>
        /// Метод диалогового окна с выбором варианта Да/Нет
        /// </summary>
        /// <param name="message">Сообщение</param>
        /// <param name="title">Заголовок окна</param>
        /// <returns>Значение true/false в зависимости от выбора</returns>
        bool Confirm(string message, string title);
    }
}
