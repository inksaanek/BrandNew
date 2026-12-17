using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfViewModel
{
    /// <summary>
    /// Статичный класс, содержащий данные, необходимых для выпадающих списков в отображении
    /// </summary>
    public static class Dictionaries
    {
        /// <summary>
        /// Список болезней
        /// </summary>
        public static List<string> Illnesses { get; } = new List<string>
        {
            "Простуда", "Грипп", "Давление", "Диабет", "Артрит", "Слабоумие", "Аритмия"
        };

        /// <summary>
        /// Список типов предупреждений
        /// </summary>
        public static List<string> WarningTypes { get; } = new List<string>
        {
            "Дисциплинарные нарушения", "Антисанитария"
        };
    }
}