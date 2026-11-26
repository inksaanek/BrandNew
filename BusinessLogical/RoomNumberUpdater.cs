using Model;
using System;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления номера комнаты
    /// </summary>
    public class RoomNumberUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newRoomNumber;
            try
            {
                newRoomNumber = Convert.ToInt32(value);
            }
            catch (Exception)
            {
                return "Ошибка: некорректный формат номера комнаты";
            }
            if (newRoomNumber < 1 || newRoomNumber > 9999)
            {
                return "Ошибка: номер комнаты должен быть от 1 до 9999";
            }

            string message = $"Успешно сменена комната {resident.ResidentParams.FirstName} на {newRoomNumber}";
            resident.ResidentParams.RoomNumber = newRoomNumber;
            return message;
        }
    }
}