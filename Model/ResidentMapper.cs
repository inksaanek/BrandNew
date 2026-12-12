using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public static class ResidentMapper
    {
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
