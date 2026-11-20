using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    public interface IPaymentService
    {
        /// <summary>
        /// Максимальная сумма оплаты проживания
        /// </summary>
        int MAX_COST_PER_DAY { get; set; }
        /// <summary>
        /// Возвращает список должников
        /// </summary>
        List<Resident> GetDebtors();

        /// <summary>
        /// Списать аренду за день у всех жителей
        /// </summary>
        string ChargeDaily();
    }
}
