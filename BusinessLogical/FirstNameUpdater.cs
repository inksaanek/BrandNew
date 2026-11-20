using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления имени
    /// </summary>
    public class FirstNameUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            string newFirstName = (string)value;
            string message = $"Успешно изменено имя {resident.ResidentParams.FirstName} на {newFirstName}";
            resident.ResidentParams.FirstName = newFirstName;
            return message;
        }
    }
}