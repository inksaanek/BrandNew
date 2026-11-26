using Model;
using System;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления возраста
    /// </summary>
    public class AgeUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newAge;
            try
            {
                newAge = Convert.ToInt32(value);
            }
            catch (Exception)
            {
                return "Ошибка: некорректный формат возраста";
            }
            if (newAge < 0 || newAge > 120)
            {
                return "Ошибка: возраст должен быть от 0 до 120";
            }

            string message = $"Успешно изменен возраст {resident.ResidentParams.FirstName} на {newAge}";
            resident.ResidentParams.Age = newAge;
            return message;
        }
    }
}