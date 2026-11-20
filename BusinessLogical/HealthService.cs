using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// S: сервис поиска больных
    /// </summary>
    public class HealthService : IHealthService
    {
        private readonly IResidentService _residentService;

        /// <summary>
        /// Создаёт сервис с доступом к списку жителей
        /// </summary>
        public HealthService(IResidentService residentService)
        {
            _residentService = residentService;
        }
        public List<Resident> GetIllResidents(string illnessName)
        {
            List<Resident> illResidents = new List<Resident>();
            List<Resident> all = _residentService.GetAll();
            foreach (Resident resident in all)
            {
                if (resident.ResidentParams.HealthPrescriptions.ContainsKey(illnessName))
                {
                    illResidents.Add(resident);
                }
            }
            return illResidents;
        }
    }
}