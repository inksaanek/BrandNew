using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public interface IPaymentFacade
    {
        int MAX_COST_PER_DAY { get; set; }
        /// <summary>
        /// Список должников.
        /// </summary>
        List<Resident> GetDebtors();

        /// <summary>
        /// Списать аренду за день у всех жителей.
        /// </summary>
        string ChargeDaily();
    }
}
