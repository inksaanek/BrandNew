using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления отчества
    /// </summary>
    public class PatronymicUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            string newPatronymic = (string)value;
            string message = $"Успешно изменено отчество {resident.ResidentParams.FirstName} на {newPatronymic}";
            resident.ResidentParams.Patronymic = newPatronymic;
            return message;
        }
    }
}