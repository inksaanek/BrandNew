using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления номера комнаты
    /// </summary>
    public class RoomNumberUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newRoomNumber = (int)value;
            string message = $"Успешно сменена комната {resident.ResidentParams.FirstName} на {newRoomNumber}";
            resident.ResidentParams.RoomNumber = newRoomNumber;
            return message;
        }
    }
}