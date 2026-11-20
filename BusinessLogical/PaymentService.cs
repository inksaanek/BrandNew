using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// S: сервис оплаты и должников
    /// </summary>
    public class PaymentService : IPaymentService
    {
        private readonly IResidentService _residentService;
        public int MAX_COST_PER_DAY { get; set; } = 1000;

        /// <summary>
        /// Создаёт сервис с доступом к списку жителей
        /// </summary>
        public PaymentService(IResidentService residentService)
        {
            _residentService = residentService;
        }

        public List<Resident> GetDebtors()
        {
            List<Resident> debtors = new List<Resident>();
            List<Resident> all = _residentService.GetAll();
            foreach (Resident resident in all)
            {
                if (resident.ResidentParams.Balance < 0) { debtors.Add(resident); }
            }
            return debtors;
        }

        public string ChargeDaily()
        {
            List<Resident> all = _residentService.GetAll();
            if (all.Count == 0)
            {
                return "Ошибка: жители отсутствуют";
            }

            foreach (Resident resident in all)
            {
                resident.ResidentParams.Balance -= MAX_COST_PER_DAY;
            }

            return $"Успешно списано {MAX_COST_PER_DAY} рублей у {all.Count} жителей";
        }
    }
}