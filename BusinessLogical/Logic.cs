using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using DataAccessLayer;

namespace BusinessLogical
{
    public class Logic
    {
        private IRepository<Resident> repository;

        /// <summary>
        /// Кэш жителей для View. Источник истины — repository (БД).
        /// </summary>
        public List<Resident> Residents { get; private set; } = new List<Resident>();

        public int MAX_COST_PER_DAY { get; set; } = 1000;

        Dictionary<string, int> illnesses = new Dictionary<string, int>()
        {
            { "Простуда", 5 },
            { "Грипп", 10 },
            { "Давление", 15 },
            { "Диабет", 60 },
            { "Артрит", 50 },
            { "Слабоумие", 2 },
            { "Аритмия", 30 }
        };

        public Logic(string repType)
        {
            if (repType == "EF")
            {
                repository = new EntityRepository(new Context());
            }
            else
            {
                repository = new DapperRepository();
            }

            ReloadResidents();
        }

        private void ReloadResidents()
        {
            Residents = repository.ReadAll().ToList();
        }

        /// <summary>
        /// C-операция. Создать жителя по переданным параметрам и внести в список жителей
        /// </summary>
        /// <param name="rp">Параметры, на основе которых создается житель</param>
        public string CreateResident(ResidentParams rp)
        {
            Resident resident = new Resident(rp);
            repository.Add(resident);
            Residents.Add(resident);
            return $"Житель {rp.FirstName} успешно добавлен";
        }

        /// <summary>
        /// R-операция. Прочитать все свойства жителя (житель ищется по его индексу в списке жителей)
        /// </summary>
        /// <param name="residentIndex">Номер жителя в списке жителей</param>
        /// <returns> Строка со всеми параметрами жителя, записанными через разделитель "; " </returns>
        //Все Warning записываются в одну подстроку через warnType: warn&warnType2: warn2& ... (в последней warn "&" отсутствует
        //Идентично для HealthPrescriptions
        public string ReadResidentParatemers(int residentIndex)
        {
            Resident resident = Residents[residentIndex];

            string warnings = "";
            if (resident.ResidentParams.Warnings.Count > 0)
            {
                for (int i = 0; i < resident.ResidentParams.Warnings.Count; i++)
                {
                    if (i != resident.ResidentParams.Warnings.Count - 1)
                    {
                        warnings += resident.ResidentParams.Warnings[i].warningType.ToString()
                                    + ": " + resident.ResidentParams.Warnings[i].Message + "&";
                    }
                    else
                    {
                        warnings += resident.ResidentParams.Warnings[i].warningType.ToString()
                                    + ": " + resident.ResidentParams.Warnings[i].Message;
                    }
                }
            }
            else
            {
                warnings = "нет";
            }

            string healthPrescriptions = "";
            if (resident.ResidentParams.HealthPrescriptions.Count > 0)
            {
                int i = 0;
                foreach (KeyValuePair<string, string> pair in resident.ResidentParams.HealthPrescriptions)
                {
                    if (i != resident.ResidentParams.HealthPrescriptions.Count - 1)
                    {
                        healthPrescriptions += pair.Key + ": " + pair.Value + "&";
                    }
                    else
                    {
                        healthPrescriptions += pair.Key + ": " + pair.Value;
                    }
                    i++;
                }
            }
            else
            {
                healthPrescriptions = "нет";
            }

            string result =
                resident.ResidentParams.FirstName + "; " +
                resident.ResidentParams.LastName + "; " +
                resident.ResidentParams.Patronymic + "; " +
                resident.ResidentParams.Age + "; " +
                resident.ResidentParams.RoomNumber + "; " +
                resident.ResidentParams.Balance + "; " +
                resident.ResidentParams.Health + "; " +
                warnings + "; " + healthPrescriptions;

            return result;
        }

        /// <summary>
        /// U-операция. Обновить одно любое свойство жителя
        /// Формат value для Warning: WarningType*WarningMessage (разделяется по "*")
        /// Для HealthPrescriptions формат value идентичен
        /// </summary>
        /// <param name="parameterName">Название параметра (переводится в нижний регист)</param>
        /// <param name="residentIndex">Номер жителя в списке жителей</param>
        /// <param name="value">Значение (будет произведена распаковка с проверкой)</param>
        public string UpdateResidentParatemer(string parameterName, int residentIndex, object value)
        {
            Resident resident = Residents[residentIndex];
            string message;

            switch (parameterName.ToLower())
            {
                case "firstname":
                    string newFirstName = (string)value;
                    message = $"Успешно изменено имя {resident.ResidentParams.FirstName} на {newFirstName}";
                    resident.ResidentParams.FirstName = newFirstName;
                    break;

                case "lastname":
                    string newLastName = (string)value;
                    message = $"Успешно изменена фамилия {resident.ResidentParams.FirstName} на {newLastName}";
                    resident.ResidentParams.LastName = newLastName;
                    break;

                case "patronymic":
                    string newPatronymic = (string)value;
                    message = $"Успешно изменено отчество {resident.ResidentParams.FirstName} на {newPatronymic}";
                    resident.ResidentParams.Patronymic = newPatronymic;
                    break;

                case "age":
                    int newAge = (int)value;
                    message = $"Успешно изменен возраст {resident.ResidentParams.FirstName} на {newAge}";
                    resident.ResidentParams.Age = newAge;
                    break;

                case "roomnumber":
                    int newRoomNumber = (int)value;
                    message = $"Успешно сменена комната {resident.ResidentParams.FirstName} на {newRoomNumber}";
                    resident.ResidentParams.RoomNumber = newRoomNumber;
                    break;

                case "balance":
                    int newBalance = (int)value;
                    message = $"Успешно изменен баланс {resident.ResidentParams.FirstName} на {newBalance}";
                    resident.ResidentParams.Balance = newBalance;
                    break;

                case "health":
                    int newHealth = (int)value;
                    message = $"Успешно изменено здоровье {resident.ResidentParams.FirstName} на {newHealth}";
                    resident.ResidentParams.Health = newHealth;
                    break;

                case "warnings":
                    string unprocessedWarning = (string)value;
                    if (unprocessedWarning.ToLower() == "reset")
                    {
                        resident.ResidentParams.Warnings.Clear();
                        message = $"Успешно удалены предупреждения у {resident.ResidentParams.FirstName}";
                        break;
                    }

                    string[] wn = unprocessedWarning.Split('*');
                    string warningType = wn[0];
                    string warningMessage = wn[1];

                    if (warningMessage.EndsWith("-1"))
                    {
                        resident.ResidentParams.RemoveWarningByString(warningMessage);
                        message = $"Успешно удалено предупреждение {warningMessage.Substring(0, warningMessage.Length - 2)} у {resident.ResidentParams.FirstName}";
                    }
                    else
                    {
                        resident.ResidentParams.Warnings.Add(new Warning(Warning.GetWarningType(warningType), warningMessage));
                        message = $"Успешно добавлено предупреждение {warningMessage} у {resident.ResidentParams.FirstName}";
                    }
                    break;

                case "healthprescriptions":
                    string unprocessedHealthPrescription = (string)value;
                    if (unprocessedHealthPrescription.ToLower() == "reset")
                    {
                        resident.ResidentParams.HealthPrescriptions.Clear();
                        resident.ResidentParams.Health = 100;
                        message = $"Успешно удалены болезни у {resident.ResidentParams.FirstName}";
                        break;
                    }

                    string[] hep = unprocessedHealthPrescription.Split('*');
                    string illness = hep[0];
                    string prescription = hep[1];

                    if (prescription.EndsWith("-1"))
                    {
                        resident.ResidentParams.HealthPrescriptions.Remove(illness);
                        message = $"Успешно удалена болезнь {illness} у {resident.ResidentParams.FirstName}";
                        ChangeHealthBasedOnIllness(residentIndex, illness, true);
                    }
                    else
                    {
                        if (!resident.ResidentParams.HealthPrescriptions.ContainsKey(illness))
                        {
                            resident.ResidentParams.HealthPrescriptions.Add(illness, prescription);
                            message = $"Успешно добавлена болезнь {illness} у {resident.ResidentParams.FirstName} и предписаны пути лечения";
                            ChangeHealthBasedOnIllness(residentIndex, illness, false);
                        }
                        else
                        {
                            message = $"У жителя {resident.ResidentParams.FirstName} уже есть болезнь {illness}";
                        }
                    }
                    break;

                default:
                    return $"Ошибка: параметра {parameterName} не существует";
            }

            repository.Update(resident);
            return message;
        }

        /// <summary>
        /// D-операция. Удаляет жителя из списка жителей
        /// </summary>
        /// <param name="resident">Житель</param>
        public string DeleteResident(Resident resident)
        {
            repository.Delete(resident);
            Residents.Remove(resident);
            return $"Житель {resident.ResidentParams.FirstName} успешно удален";
        }

        /// <summary>
        /// Выдает список больных жителей
        /// </summary>
        /// <param name="illnessName">Название болезни</param>
        public List<Resident> GetIllResidents(string illnessName)
        {
            List<Resident> illResidents = new List<Resident>();
            foreach (Resident resident in Residents)
            {
                if (resident.ResidentParams.HealthPrescriptions.ContainsKey(illnessName))
                {
                    illResidents.Add(resident);
                }
            }
            return illResidents;
        }

        /// <summary>
        /// Выдает список нарушителей по типу предупеждения
        /// </summary>
        /// <param name="warningType">Тип предупреждения, по которому выбирать</param>
        /// <returns>Список нарушителей</returns>
        public List<Resident> GetRuleViolators(Warning.WarningType warningType)
        {
            List<Resident> ruleViolators = new List<Resident>();
            switch (warningType)
            {
                case Warning.WarningType.AntiSanitation:
                    foreach (Resident resident in Residents)
                    {
                        foreach (Warning warning in resident.ResidentParams.Warnings)
                        {
                            if (warning.warningType == Warning.WarningType.AntiSanitation)
                            {
                                ruleViolators.Add(resident);
                                break;
                            }
                        }
                    }
                    break;

                case Warning.WarningType.DisciplinaryOffense:
                    foreach (Resident resident in Residents)
                    {
                        foreach (Warning warning in resident.ResidentParams.Warnings)
                        {
                            if (warning.warningType == Warning.WarningType.DisciplinaryOffense)
                            {
                                ruleViolators.Add(resident);
                                break;
                            }
                        }
                    }
                    break;

                case Warning.WarningType.NULL:
                    return ruleViolators;
            }
            return ruleViolators;
        }

        /// <summary>
        /// Выдает список нарушителей по конкретному числу нарушений
        /// </summary>
        /// <param name="amount">Число нарушений</param>
        /// <returns>Список нарушителей</returns>
        public List<Resident> GetRuleViolators(int amount)
        {
            List<Resident> ruleViolators = new List<Resident>();
            foreach (Resident resident in Residents)
            {
                if (resident.ResidentParams.Warnings.Count >= amount)
                {
                    ruleViolators.Add(resident);
                }
            }
            return ruleViolators;
        }

        /// <summary>
        /// Выдает список нарушителей по числу нарушений MAX_AMOUNT_OF_WARNINGS
        /// </summary>
        /// <param name="amount">Число нарушений</param>
        /// <returns>Список нарушителей</returns>
        public List<Resident> GetRuleViolators()
        {
            List<Resident> ruleViolators = new List<Resident>();
            foreach (Resident resident in Residents)
            {
                if (resident.ResidentParams.Warnings.Count >= ResidentParams.MAX_AMOUNT_OF_WARNINGS)
                {
                    ruleViolators.Add(resident);
                }
            }
            return ruleViolators;
        }

        /// <summary>
        /// Выдает список должников
        /// </summary>
        /// <returns></returns>
        public List<Resident> GetDebtors()
        {
            List<Resident> debtors = new List<Resident>();
            foreach (Resident resident in Residents)
            {
                if (resident.ResidentParams.Balance < 0) { debtors.Add(resident); }
            }
            return debtors;
        }

        /// <summary>
        /// Вычесть сумму оплаты за один день у каждого жителя
        /// </summary>
        public string ChargeDaily()
        {
            if (Residents.Count == 0)
            {
                return "Ошибка: жители отсутствуют";
            }

            foreach (Resident resident in Residents)
            {
                resident.ResidentParams.Balance -= MAX_COST_PER_DAY;
            }

            repository.UpdateAll(Residents);
            return $"Успешно списано {MAX_COST_PER_DAY} рублей у {Residents.Count} жителей";
        }

        private void ChangeHealthBasedOnIllness(int residentIndex, string illnessName, bool incrementHealth)
        {
            if (Residents[residentIndex].ResidentParams.Health < 5)
            {
                Residents[residentIndex].ResidentParams.Health = 1;
                return;
            }

            if (!incrementHealth)
            {
                int amount = (int)illnesses[illnessName];
                int newHealth = (int)Residents[residentIndex].ResidentParams.Health - amount;
                if (newHealth <= 0) { Residents[residentIndex].ResidentParams.Health = 0; }
                else { Residents[residentIndex].ResidentParams.Health -= amount; }
            }
            else
            {
                Residents[residentIndex].ResidentParams.Health += illnesses[illnessName];
            }

            repository.UpdateAll(Residents);
        }
    }
}

