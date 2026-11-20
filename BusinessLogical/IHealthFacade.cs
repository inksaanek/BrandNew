using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    public interface IHealthFacade
    {
        /// <summary>
        /// Возвращает список больных жителей по названию болезни
        /// </summary>
        List<Resident> GetIllResidents(string illnessName);
    }
}
