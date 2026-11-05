using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public interface IWarningService
    {
        /// <summary>
        /// Нарушители по типу предупреждения
        /// </summary>
        List<Resident> GetViolatorsByType(Warning.WarningType warningType);

        /// <summary>
        /// Нарушители по числу предупреждений
        /// </summary>
        List<Resident> GetViolatorsByCount(int amount);
    }
}
