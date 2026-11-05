using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Abstractions
{
    /// <summary>
    /// OCP: интерфейс стратегии обновления параметра.
    /// </summary>
    public interface IResidentUpdater
    {
        /// <summary>
        /// Обновляет параметр жителя и возвращает сообщение.
        /// </summary>
        string Update(Resident resident, object value);
    }
}
