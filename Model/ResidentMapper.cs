using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Класс, преобразующий модель сущности в dto-объект
    /// </summary>
    public static class ResidentMapper
    {
        /// <summary>
        /// Преобразовать сущность в dto-объект
        /// </summary>
        /// <param name="resident">Модель сущности</param>
        /// <returns>dto-объект</returns>
        public static ResidentEventArgs ResidentToDto(Resident resident)
        {
            if (resident == null) return null;

            return new ResidentEventArgs
            {
                Id = resident.Id,
                FirstName = resident.ResidentParams.FirstName,
                LastName = resident.ResidentParams.LastName,
                Patronymic = resident.ResidentParams.Patronymic,
                Age = resident.ResidentParams.Age,
                RoomNumber = resident.ResidentParams.RoomNumber,
                Balance = resident.ResidentParams.Balance,
                Health = resident.ResidentParams.Health
            };
        }
    }
}