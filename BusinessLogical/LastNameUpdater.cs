using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления фамилии
    /// </summary>
    public class LastNameUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            string newLastName = (string)value;
            string message = $"Успешно изменена фамилия {resident.ResidentParams.FirstName} на {newLastName}";
            resident.ResidentParams.LastName = newLastName;
            return message;
        }
    }
}