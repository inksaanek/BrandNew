using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
