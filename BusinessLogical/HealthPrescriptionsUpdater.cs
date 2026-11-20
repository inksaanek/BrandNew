using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления болезней
    /// </summary>
    public class HealthPrescriptionsUpdater : IResidentUpdater
    {
        private static readonly Dictionary<string, int> illnesses = new Dictionary<string, int>
        {
            { "Простуда", 5 },
            { "Грипп", 10 },
            { "Давление", 15 },
            { "Диабет", 60 },
            { "Артрит", 50 },
            { "Слабоумие", 2 },
            { "Аритмия", 30 }
        };

        public string Update(Resident resident, object value)
        {
            string unprocessedHealthPrescription = (string)value;
            if (unprocessedHealthPrescription.ToLower() == "reset")
            {
                resident.ResidentParams.HealthPrescriptions.Clear();
                resident.ResidentParams.Health = 100;
                return $"Успешно удалены болезни у {resident.ResidentParams.FirstName}";
            }

            string[] hep = unprocessedHealthPrescription.Split('*');
            string illness = hep[0];
            string prescription = hep[1];

            if (prescription.EndsWith("-1"))
            {
                resident.ResidentParams.HealthPrescriptions.Remove(illness);
                ChangeHealthBasedOnIllness(resident, illness, true);
                return $"Успешно удалена болезнь {illness} у {resident.ResidentParams.FirstName}";
            }
            else
            {
                if (!resident.ResidentParams.HealthPrescriptions.ContainsKey(illness))
                {
                    resident.ResidentParams.HealthPrescriptions.Add(illness, prescription);
                    ChangeHealthBasedOnIllness(resident, illness, false);
                    return $"Успешно добавлена болезнь {illness} у {resident.ResidentParams.FirstName} и предписаны пути лечения";
                }
                return $"У жителя {resident.ResidentParams.FirstName} уже есть болезнь {illness}";
            }
        }

        /// <summary>
        /// Изменяет здоровье жителя в зависимости от болезни
        /// </summary>
        private void ChangeHealthBasedOnIllness(Resident resident, string illnessName, bool incrementHealth)
        {
            if (resident.ResidentParams.Health < 5)
            {
                resident.ResidentParams.Health = 1;
                return;
            }

            if (!incrementHealth)
            {
                int amount = illnesses[illnessName];
                int newHealth = resident.ResidentParams.Health - amount;
                if (newHealth <= 0) { resident.ResidentParams.Health = 0; }
                else { resident.ResidentParams.Health -= amount; }
            }
            else
            {
                resident.ResidentParams.Health += illnesses[illnessName];
            }
        }
    }
}