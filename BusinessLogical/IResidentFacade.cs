using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public interface IResidentFacade
    {
        /// <summary>
        /// Список всех жителей.
        /// </summary>
        List<Resident> Residents { get; }

        /// <summary>
        /// C-операция. Создать жителя.
        /// </summary>
        string CreateResident(ResidentParams rp);

        /// <summary>
        /// R-операция. Прочитать все параметры жителя одной строкой.
        /// </summary>
        string ReadResidentParatemers(int index);

        /// <summary>
        /// U-операция. Обновить один параметр жителя.
        /// </summary>
        string UpdateResidentParatemer(string parameterName, int index, object value);

        /// <summary>
        /// D-операция. Удалить жителя.
        /// </summary>
        string DeleteResident(Resident resident);
    }
}
