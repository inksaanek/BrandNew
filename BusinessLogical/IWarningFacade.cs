using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public interface IWarningFacade
    {
        /// <summary>
        /// Список нарушителей по типу предупреждения.
        /// </summary>
        List<Resident> GetRuleViolators(Warning.WarningType type);

        /// <summary>
        /// Список нарушителей по числу предупреждений.
        /// </summary>
        List<Resident> GetRuleViolators(int amount);

        /// <summary>
        /// Список нарушителей по максимальному числу предупреждений.
        /// </summary>
        List<Resident> GetRuleViolators();

        

        /// <summary>
        /// Списать аренду за день у всех жителей.
        /// </summary>
        string ChargeDaily();
    }
}
