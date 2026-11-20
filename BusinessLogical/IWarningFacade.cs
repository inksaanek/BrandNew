using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// Интерфейс фасад предупреждений
    /// </summary>
    public interface IWarningFacade
    {
        /// <summary>
        /// Список нарушителей по типу предупреждения
        /// </summary>
        List<Resident> GetRuleViolators(Warning.WarningType type);

        /// <summary>
        /// Список нарушителей по числу предупреждений
        /// </summary>
        List<Resident> GetRuleViolators(int amount);

        /// <summary>
        /// Список нарушителей по максимальному числу предупреждений
        /// </summary>
        List<Resident> GetRuleViolators();
    }
}
