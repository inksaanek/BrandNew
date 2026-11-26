using Model;
using Shared;
using System;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// фасад бизнес логики (делегирует вызовы сервисам)
    /// </summary>
    public class Logic : ILogic, IModel<Resident>
    {
        private readonly IResidentService _residentService;
        private readonly IHealthService _healthService;
        private readonly IWarningService _warningService;
        private readonly IPaymentService _paymentService;

        public event Action<IEnumerable<Resident>> DataChanged;
        IEnumerable<Resident> IModel<Resident>.AllItems => Residents;
        /// <summary>
        /// Создаёт бизнес логику
        /// </summary>
        public Logic(IResidentService _residentService, IHealthService _healthService, IWarningService _warningService, IPaymentService _paymentService)
        {
            this._residentService = _residentService;
            this._healthService = _healthService;
            this._warningService = _warningService;
            this._paymentService = _paymentService;
        }
        public List<Resident> Residents
        {
            get { return _residentService.GetAll(); }
        }
        public int MAX_COST_PER_DAY
        {
            get { return _paymentService.MAX_COST_PER_DAY; }
            set { _paymentService.MAX_COST_PER_DAY = value; }
        }

        public string CreateResident(ResidentParams rp)
        {
            string result = _residentService.Create(rp);
            DataChanged?.Invoke(Residents);
            return result;
        }
        public string ReadResidentParatemers(int index) 
        {
            return _residentService.Read(index);
        }
        public string UpdateResidentParatemer(string parameterName, int index, object value)
        {
            DataChanged?.Invoke(Residents);
            return _residentService.Update(parameterName, index, value);
        }
        public string DeleteResident(Resident resident)
        {
            string result = _residentService.Delete(resident);
            DataChanged?.Invoke(Residents);
            return result;
        }
        public List<Resident> GetIllResidents(string illnessName) { return _healthService.GetIllResidents(illnessName); }
        public List<Resident> GetRuleViolators(Warning.WarningType type) { return _warningService.GetViolatorsByType(type); }
        public List<Resident> GetRuleViolators(int amount) { return _warningService.GetViolatorsByCount(amount); }
        public List<Resident> GetRuleViolators() { return _warningService.GetViolatorsByCount(ResidentParams.MAX_AMOUNT_OF_WARNINGS); }
        public List<Resident> GetDebtors() { return _paymentService.GetDebtors(); }
        public string ChargeDaily()
        {
            string result = _paymentService.ChargeDaily();
            DataChanged?.Invoke(Residents);
            return result;
        }
    }
}