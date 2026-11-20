using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления предупреждений
    /// </summary>
    public class WarningsUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            string unprocessedWarning = (string)value;
            if (unprocessedWarning.ToLower() == "reset")
            {
                resident.ResidentParams.Warnings.Clear();
                return $"Успешно удалены предупреждения у {resident.ResidentParams.FirstName}";
            }

            string[] wn = unprocessedWarning.Split('*');
            string warningType = wn[0];
            string warningMessage = wn[1];

            if (warningMessage.EndsWith("-1"))
            {
                resident.ResidentParams.RemoveWarningByString(warningMessage);
                return $"Успешно удалено предупреждение {warningMessage.Substring(0, warningMessage.Length - 2)} у {resident.ResidentParams.FirstName}";
            }
            else
            {
                resident.ResidentParams.Warnings.Add(new Warning(Warning.GetWarningType(warningType), warningMessage));
                return $"Успешно добавлено предупреждение {warningMessage} у {resident.ResidentParams.FirstName}";
            }
        }
    }
}