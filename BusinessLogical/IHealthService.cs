using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public interface IHealthService
    {
        /// <summary>
        /// Возвращает список больных по болезни.
        /// </summary>
        List<Resident> GetIllResidents(string illnessName);
    }
}
