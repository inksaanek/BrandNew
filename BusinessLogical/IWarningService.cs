using Model;
using System.Collections.Generic;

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
