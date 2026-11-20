using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    public interface IHealthService
    {
        /// <summary>
        /// Возвращает список больных по болезни
        /// </summary>
        List<Resident> GetIllResidents(string illnessName);
    }
}
