using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления здоровья
    /// </summary>
    public class HealthUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newHealth = (int)value;
            string message = $"Успешно изменено здоровье {resident.ResidentParams.FirstName} на {newHealth}";
            resident.ResidentParams.Health = newHealth;
            return message;
        }
    }
}