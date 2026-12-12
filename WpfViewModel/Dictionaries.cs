using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfViewModel
{
    public static class Dictionaries
    {
        public static List<string> Illnesses { get; } = new List<string>
        {
            "Простуда", "Грипп", "Давление", "Диабет", "Артрит", "Слабоумие", "Аритмия"
        };

        public static List<string> WarningTypes { get; } = new List<string>
        {
            "Дисциплинарные нарушения", "Антисанитария"
        };
    }
}
