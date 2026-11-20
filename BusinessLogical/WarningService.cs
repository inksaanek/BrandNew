using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// S: сервис поиска нарушителей
    /// </summary>
    public class WarningService : IWarningService
    {
        private readonly IResidentService _residentService;

        /// <summary>
        /// Создаёт сервис с доступом к списку жителей
        /// </summary>
        public WarningService(IResidentService residentService)
        {
            _residentService = residentService;
        }
        public List<Resident> GetViolatorsByType(Warning.WarningType warningType)
        {
            List<Resident> ruleViolators = new List<Resident>();
            List<Resident> all = _residentService.GetAll();

            if (warningType == Warning.WarningType.NULL) return ruleViolators;

            foreach (Resident resident in all)
            {
                foreach (Warning warning in resident.ResidentParams.Warnings)
                {
                    if (warning.warningType == warningType)
                    {
                        ruleViolators.Add(resident);
                        break;
                    }
                }
            }
            return ruleViolators;
        }
        public List<Resident> GetViolatorsByCount(int amount)
        {
            List<Resident> ruleViolators = new List<Resident>();
            List<Resident> all = _residentService.GetAll();
            foreach (Resident resident in all)
            {
                if (resident.ResidentParams.Warnings.Count >= amount)
                {
                    ruleViolators.Add(resident);
                }
            }
            return ruleViolators;
        }
    }
}