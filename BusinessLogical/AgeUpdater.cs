using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления возраста
    /// </summary>
    public class AgeUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newAge = (int)value;
            string message = $"Успешно изменен возраст {resident.ResidentParams.FirstName} на {newAge}";
            resident.ResidentParams.Age = newAge;
            return message;
        }
    }
}