using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace BusinessLogical
{
    internal class Logic
    {
        public Logic() { }
        public List<Resident> Residents { get; private set; } = new List<Resident>();
        public string ExitMessage { get; private set; }
        public int MAX_COST_PER_DAY { get; set; } = 1000;

        /// <summary>
        /// очистить сообщение для вывода
        /// </summary>
        [Obsolete]
        public void ResetExitMessage() { ExitMessage = ""; }

        /// <summary>
        /// C-операция. Создать жителя по переданным параметрам и внести в список жителей
        /// </summary>
        /// <param name="rp">Параметры, на основе которых создается житель</param>
        public void CreateResident(ResidentParams rp)
        {
            if (rp == null)
            {
                ExitMessage = "Ошибка добавления: Null житель";
                return;
            }
            Resident resident = new Resident(rp);
            try
            {
                Residents.Add(resident);
                ExitMessage = $"Житель {resident.ResidentParams.FirstName} успешно добавлен";
            }
            catch (Exception ex)
            {
                ExitMessage = $"Ошибка добавления: {ex.Message}";
                return;
            }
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
            if (Residents == null)
            {
                ExitMessage = "Ошибка чтения: Null список жителей";
                return ExitMessage;
            }

            if (residentIndex < 0 || residentIndex >= Residents.Count)
            {
                ExitMessage = "Ошибка чтения: Неверный индекс жителя";
                return ExitMessage;
            }

            if (Residents[residentIndex] == null)
            {
                ExitMessage = "Ошибка чтения: Null житель";
                return ExitMessage;
            }

            Resident resident = Residents[residentIndex];

            if (resident.ResidentParams == null)
            {
                ExitMessage = "Ошибка чтения: Null параметры жителя";
                return ExitMessage;
            }

            try
            {
                string warnings = "";
                if (resident.ResidentParams.Warnings != null && resident.ResidentParams.Warnings.Count > 0)
                {
                    for (int i = 0; i < resident.ResidentParams.Warnings.Count; i++)
                    {
                        if (i != resident.ResidentParams.Warnings.Capacity - 1) { warnings = warnings + resident.ResidentParams.Warnings[i].warningType.ToString() + ": " + resident.ResidentParams.Warnings[i].Message + "&"; }
                        else { warnings = warnings + resident.ResidentParams.Warnings[i].warningType.ToString() + ": " + resident.ResidentParams.Warnings[i].Message; }
                    }
                }
                else
                {
                    warnings = "нет";
                }

                string healthPrescriptions = "";
                if (resident.ResidentParams.HealthPrescriptions != null && resident.ResidentParams.HealthPrescriptions.Count > 0)
                {
                    int i = 0;
                    foreach (KeyValuePair<string, string> pair in resident.ResidentParams.HealthPrescriptions)
                    {
                        if (i != resident.ResidentParams.HealthPrescriptions.Count - 1)
                        {
                            healthPrescriptions = healthPrescriptions + pair.Key + ": " + pair.Value + "&";
                        }
                        else
                        {
                            healthPrescriptions = healthPrescriptions + pair.Key + ": " + pair.Value;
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

                ExitMessage = "Житель успешно прочитан";
                return result;
            }
            catch (Exception ex)
            {
                ExitMessage = $"Ошибка чтения: {ex.Message}";
                return ExitMessage;
            }
        }

        /// <summary>
        /// U-операция. Обновить одно любое свойство жителя
        /// Формат value для Warning: WarningType*WarningMessage (разделяется по "*")
        /// Для HealthPrescriptions формат value идентичен
        /// </summary>
        /// <param name="parameterName">Название параметра (переводится в нижний регист)</param>
        /// <param name="residentIndex">Номер жителя в списке жителей</param>
        /// <param name="value">Значение (будет произведена распаковка с проверкой)</param>
        public void UpdateResidentParatemer(string parameterName, int residentIndex, object value)
        {

            if (Residents[residentIndex] == null)
            {
                ExitMessage = "Ошибка записи: Null житель";
                return;
            }

            if (parameterName == null || parameterName == "")
            {
                ExitMessage = "Ошибка записи: Null параметр";
                return;
            }

            if (value == null)
            {
                ExitMessage = "Ошибка записи: Null значение";
                return;
            }


            switch (parameterName.ToLower())
            {
                case "firstname":
                    try
                    {
                        string newFirstName = (string)value;
                        ExitMessage = $"Успешно изменено имя {Residents[residentIndex].ResidentParams.FirstName} на {newFirstName}";
                        Residents[residentIndex].ResidentParams.FirstName = newFirstName;
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "lastname":
                    try
                    {
                        string newLastName = (string)value;
                        ExitMessage = $"Успешно изменена фамилия {Residents[residentIndex].ResidentParams.FirstName} на {newLastName}";
                        Residents[residentIndex].ResidentParams.LastName = newLastName;
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "patronymic":
                    try
                    {
                        string newPatronymic = (string)value;
                        ExitMessage = $"Успешно изменено отчество {Residents[residentIndex].ResidentParams.FirstName} на {newPatronymic}";
                        Residents[residentIndex].ResidentParams.Patronymic = newPatronymic;
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "age":
                    try
                    {
                        uint newAge = (uint)value;
                        ExitMessage = $"Успешно изменен возраст {Residents[residentIndex].ResidentParams.FirstName} на {newAge}";
                        Residents[residentIndex].ResidentParams.Age = newAge;
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "roomnumber":
                    try
                    {
                        uint newRoomNumber = (uint)value;
                        ExitMessage = $"Успешно сменена комната {Residents[residentIndex].ResidentParams.FirstName} на {newRoomNumber}";
                        Residents[residentIndex].ResidentParams.RoomNumber = newRoomNumber;
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "balance":
                    try
                    {
                        int newBalance = (int)value;
                        ExitMessage = $"Успешно изменен баланс {Residents[residentIndex].ResidentParams.FirstName} на {newBalance}";
                        Residents[residentIndex].ResidentParams.Balance = newBalance;
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "health":
                    try
                    {
                        uint newHealth = (uint)value;
                        ExitMessage = $"Успешно изменено здоровье {Residents[residentIndex].ResidentParams.FirstName} на {newHealth}";
                        Residents[residentIndex].ResidentParams.Health = newHealth;
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "warnings":
                    try
                    {
                        string unprocessedWarning = (string)value;
                        string[] wn = unprocessedWarning.Split('*');
                        string warningType = wn[0];
                        string warningMessage = wn[1];
                        if (unprocessedWarning.ToLower() == "reset")
                        {
                            Residents[residentIndex].ResidentParams.Warnings.Clear();
                            return;
                        }
                        else if (warningMessage.EndsWith("-1"))
                        {
                            try
                            {
                                Residents[residentIndex].ResidentParams.RemoveWarningByString(warningMessage);
                                ExitMessage = $"Успешно удалено предупреждение {warningMessage.Substring(0, warningMessage.Length - 2)} у {Residents[residentIndex].ResidentParams.FirstName}";
                            }
                            catch (Exception nEx)
                            {
                                ExitMessage = $"Ошибка удаления: {nEx.Message}";
                                return;
                            }
                        }
                        else
                        {
                            try
                            {
                                Residents[residentIndex].ResidentParams.Warnings.Add(new Warning(Warning.GetWarningType(warningType), warningMessage));
                                ExitMessage = $"Успешно добавлено предупреждение {warningMessage.Substring(0, warningMessage.Length - 2)} у {Residents[residentIndex].ResidentParams.FirstName}";

                            }
                            catch (Exception nEx)
                            {
                                ExitMessage = $"Ошибка удаления: {nEx.Message}";
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;
                case "healthprescriptions":
                    try
                    {
                        string unprocessedhealthPrescription = (string)value;
                        string[] hep = unprocessedhealthPrescription.Split('*');
                        string illness = hep[0];
                        string prescription = hep[1];
                        if (unprocessedhealthPrescription.ToLower() == "reset")
                        {
                            Residents[residentIndex].ResidentParams.HealthPrescriptions.Clear();
                            return;
                        }
                        else if (prescription.EndsWith("-1"))
                        {
                            try
                            {
                                Residents[residentIndex].ResidentParams.HealthPrescriptions.Remove(illness);
                                ExitMessage = $"Успешно удалено предупреждение {illness} у {Residents[residentIndex].ResidentParams.FirstName}";
                            }
                            catch (Exception nEx)
                            {
                                ExitMessage = $"Ошибка удаления: {nEx.Message}";
                                return;
                            }
                        }
                        else
                        {
                            try
                            {
                                if (!Residents[residentIndex].ResidentParams.HealthPrescriptions.ContainsKey(illness))
                                {
                                    Residents[residentIndex].ResidentParams.HealthPrescriptions.Add(illness, prescription);
                                    ExitMessage = $"Успешно добавлена болезнь {illness} у {Residents[residentIndex].ResidentParams.FirstName} и успешно предписаны пути лечения";
                                }
                            }
                            catch (Exception nEx)
                            {
                                ExitMessage = $"Ошибка удаления: {nEx.Message}";
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ExitMessage = $"Ошибка записи: {ex.Message}";
                        return;
                    }
                    break;

                default:
                    ExitMessage = $"Ошибка: параметра {parameterName} не существует";
                    break;
            }
        }

        /// <summary>
        /// D-операция. Удаляет жителя из списка жителей
        /// </summary>
        /// <param name="resident">Житель</param>
        public void DeleteResident(Resident resident)
        {
            if (resident == null)
            {
                ExitMessage = "Ошибка удаления: Null житель";
                return;
            }
            try
            {
                Residents.Remove(resident);
                ExitMessage = $"Житель {resident.ResidentParams.FirstName} успешно удален";
            }
            catch (Exception ex)
            {
                ExitMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        /// <summary>
        /// Выдает список больных жителей
        /// </summary>
        /// <param name="illnessName">Название болезни</param>
        public List<Resident> GetIllResidents(string illnessName)
        {
            List<Resident> IllResidents = new List<Resident>();
            foreach (Resident resident in Residents)
            {
                if (resident.ResidentParams.Health < ResidentParams.GOOD_HEALTH) 
                {
                    if (resident.ResidentParams.HealthPrescriptions.ContainsKey(illnessName))
                    {
                        IllResidents.Add(resident);
                    }
                }
            }
            return IllResidents;
        }

        /// <summary>
        /// Выдает список нарушителей (по стандарту функция выдает список без выборки по типу проступка
        /// </summary>
        /// <param name="warningType">Тип предупреждения, по которому выбирать. ANY отвечает за выбор не по типу, а по общему количеству проступков (MAX_AMOUNT_OF_WARNINGS)</param>
        /// <returns></returns>
        public List<Resident> GetRuleViolators(Warning.WarningType warningType = Warning.WarningType.ANY)
        {
            List<Resident> RuleViolators = new List<Resident>();
            switch (warningType)
            {
                case Warning.WarningType.ANY:
                    foreach (Resident resident in Residents)
                    {
                        if (resident.ResidentParams.Warnings.Count >= ResidentParams.MAX_AMOUNT_OF_WARNINGS)
                        {
                            RuleViolators.Add(resident);
                        }
                    }
                    break;
                case Warning.WarningType.AntiSanitation:
                    foreach (Resident resident in Residents)
                    {
                        bool check = false;
                        foreach (Warning warning in resident.ResidentParams.Warnings)
                        {
                            if (warning.warningType == Warning.WarningType.AntiSanitation) { check = true; }
                        }
                        if (check) { RuleViolators.Add(resident); }
                    }
                    break;
                case Warning.WarningType.DisciplinaryOffense:
                    foreach (Resident resident in Residents)
                    {
                        bool check = false;
                        foreach (Warning warning in resident.ResidentParams.Warnings)
                        {
                            if (warning.warningType == Warning.WarningType.DisciplinaryOffense) { check = true; }
                        }
                        if (check) { RuleViolators.Add(resident); }
                    }
                    break;
                case Warning.WarningType.NULL:
                    return RuleViolators;
            }
            return RuleViolators;
        }

        /// <summary>
        /// Выдает список должников
        /// </summary>
        public List<Resident> GetDebtors()
        {
            List<Resident> Debtors = new List<Resident>();
            foreach (Resident resident in Residents)
            {
                if (resident.ResidentParams.Balance < 0) { Debtors.Add(resident); }
            }
            return Debtors;
        }
    }
}
