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
        

        //---------------------------------------------------------
        //вот тут тип бд задать VVV
        private Context _context;
        private IRepository<Resident> repository;
        public List<Resident> Residents { get; private set; } = new List<Resident>();
        //IRepository<Resident> repository = new DapperRepository();
        public Logic(string repType)
        {
            if (repType == "EF")
            {
                _context = new Context();
                repository = new EntityRepository(_context); 
            }
            else
            {
                repository = new DapperRepository();
            }
            ReloadResidents();
        }
        //---------------------------------------------------------
        private void ReloadResidents()
        {
            Residents = repository.ReadAll().ToList();
        }
        public string ExitMessage { get; private set; }
        public int MAX_COST_PER_DAY { get; set; } = 1000;
        Dictionary<string, uint> illnesses = new Dictionary<string, uint>()
            {
                { "Простуда", 5 },
                { "Грипп", 10 },
                { "Давление", 15 },
                { "Диабет", 60 },
                { "Артрит", 50 },
                { "Слабоумие", 2 },
                { "Аритмия", 30 }
            };

        /// <summary>
        /// очистить сообщение для вывода
        /// </summary>
        public void ResetExitMessage() { ExitMessage = ""; }

        /// <summary>
        /// C-операция. Создать жителя по переданным параметрам и внести в список жителей
        /// </summary>
        /// <param name="rp">Параметры, на основе которых создается житель</param>
        public void CreateResident(ResidentParams rp)
        {
            Resident resident = new Resident(rp);
            repository.Add(resident);
            // VVV legacy VVV
            //if (rp == null)
            //{
            //    ExitMessage = "Ошибка добавления: Null житель";
            //    return;
            //}
            //Resident resident = new Resident(rp);
            //try
            //{
            //    Residents.Add(resident);
            //    ExitMessage = $"Житель {resident.ResidentParams.FirstName} успешно добавлен";
            //}
            //catch (Exception ex)
            //{
            //    ExitMessage = $"Ошибка добавления: {ex.Message}";
            //    return;
            //}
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
            //legacy
            //if (Residents == null)
            //    return "Ошибка чтения: Null список жителей";

            //if (residentIndex < 0 || residentIndex >= Residents.Count)
            //{
            //    ExitMessage = "Ошибка чтения: Неверный индекс жителя";
            //    return ExitMessage;
            //}

            //if (Residents[residentIndex] == null)
            //{
            //    ExitMessage = "Ошибка чтения: Null житель";
            //    return ExitMessage;
            //}

            Resident resident = repository.ReadById(residentIndex);


            //if (resident.ResidentParams == null)
            //{
            //    ExitMessage = "Ошибка чтения: Null параметры жителя";
            //    return ExitMessage;
            //}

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
            Resident resident = repository.ReadById(residentIndex);
            //legacy
            //if (Residents[residentIndex] == null)
            //{
            //    ExitMessage = "Ошибка записи: Null житель";
            //    return;
            //}

            //if (parameterName == null || parameterName == "")
            //{
            //    ExitMessage = "Ошибка записи: Null параметр";
            //    return;
            //}

            //if (value == null)
            //{
            //    ExitMessage = "Ошибка записи: Null значение";
            //    return;
            //}


            switch (parameterName.ToLower())
            {
                case "firstname":
                    try
                    {
                        string newFirstName = (string)value;
                        ExitMessage = $"Успешно изменено имя {resident.ResidentParams.FirstName} на {newFirstName}";
                        resident.ResidentParams.FirstName = newFirstName;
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
                        ExitMessage = $"Успешно изменена фамилия {resident.ResidentParams.FirstName} на {newLastName}";
                        resident.ResidentParams.LastName = newLastName;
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
                        ExitMessage = $"Успешно изменено отчество {resident.ResidentParams.FirstName} на {newPatronymic}";
                        resident.ResidentParams.Patronymic = newPatronymic;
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
                        ExitMessage = $"Успешно изменен возраст {resident.ResidentParams.FirstName} на {newAge}";
                        resident.ResidentParams.Age = newAge;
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
                        ExitMessage = $"Успешно сменена комната {resident.ResidentParams.FirstName} на {newRoomNumber}";
                        resident.ResidentParams.RoomNumber = newRoomNumber;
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
                        ExitMessage = $"Успешно изменен баланс {resident.ResidentParams.FirstName} на {newBalance}";
                        resident.ResidentParams.Balance = newBalance;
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
                        ExitMessage = $"Успешно изменено здоровье {resident.ResidentParams.FirstName} на {newHealth}";
                        resident.ResidentParams.Health = newHealth;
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
                        if (unprocessedWarning.ToLower() == "reset")
                        {
                            resident.ResidentParams.Warnings.Clear();
                            return;
                        }
                        string[] wn = unprocessedWarning.Split('*');
                        string warningType = wn[0];
                        string warningMessage = wn[1];
                        if (warningMessage.EndsWith("-1"))
                        {
                            try
                            {
                                resident.ResidentParams.RemoveWarningByString(warningMessage);
                                ExitMessage = $"Успешно удалено предупреждение {warningMessage.Substring(0, warningMessage.Length - 2)} у {resident.ResidentParams.FirstName}";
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
                                resident.ResidentParams.Warnings.Add(new Warning(Warning.GetWarningType(warningType), warningMessage));
                                ExitMessage = $"Успешно добавлено предупреждение {warningMessage.Substring(0, warningMessage.Length - 2)} у {resident.ResidentParams.FirstName}";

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
                        if (unprocessedhealthPrescription.ToLower() == "reset")
                        {
                            resident.ResidentParams.HealthPrescriptions.Clear();
                            resident.ResidentParams.Health = 100;
                            ExitMessage = $"Успешно удалены болезни у {resident.ResidentParams.FirstName}";
                            return;
                        }
                        string[] hep = unprocessedhealthPrescription.Split('*');
                        string illness = hep[0];
                        string prescription = hep[1];
                        if (prescription.EndsWith("-1"))
                        {
                            try
                            {
                                resident.ResidentParams.HealthPrescriptions.Remove(illness);
                                ExitMessage = $"Успешно удалена болезнь {illness} у {resident.ResidentParams.FirstName}";
                                ChangeHealthBasedOnIllness(residentIndex, illness, true);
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
                                if (!resident.ResidentParams.HealthPrescriptions.ContainsKey(illness))
                                {
                                    resident.ResidentParams.HealthPrescriptions.Add(illness, prescription);
                                    ExitMessage = $"Успешно добавлена болезнь {illness} у {resident.ResidentParams.FirstName} и успешно предписаны пути лечения";
                                    ChangeHealthBasedOnIllness(residentIndex, illness, false);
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
            repository.Update(resident);
        }

        /// <summary>
        /// D-операция. Удаляет жителя из списка жителей
        /// </summary>
        /// <param name="resident">Житель</param>
        public void DeleteResident(Resident resident)
        {
            repository.Delete(resident);
            // legacy
            //if (resident == null)
            //{
            //    ExitMessage = "Ошибка удаления: Null житель";
            //    return;
            //}
            //try
            //{
            //    Residents.Remove(resident);
            //    ExitMessage = $"Житель {resident.ResidentParams.FirstName} успешно удален";
            //}
            //catch (Exception ex)
            //{
            //    ExitMessage = $"Ошибка удаления: {ex.Message}";
            //}
        }

        /// <summary>
        /// Выдает список больных жителей
        /// </summary>
        /// <param name="illnessName">Название болезни</param>
        public List<Resident> GetIllResidents(string illnessName)
        {
            List<Resident> IllResidents = new List<Resident>();
            List<Resident> tempResident = repository.ReadAll().ToList(); 
            foreach (Resident resident in tempResident)
            {
                if (resident.ResidentParams.HealthPrescriptions.ContainsKey(illnessName))
                {
                    IllResidents.Add(resident);
                }
            }
            return IllResidents;
        }

        /// <summary>
        /// Выдает список нарушителей по типу предупеждения
        /// </summary>
        /// <param name="warningType">Тип предупреждения, по которому выбирать</param>
        /// <returns>Список нарушителей</returns>
        public List<Resident> GetRuleViolators(Warning.WarningType warningType)
        {
            List<Resident> RuleViolators = new List<Resident>();
            List<Resident> tempResident = repository.ReadAll().ToList();
            switch (warningType)
            {
                case Warning.WarningType.AntiSanitation:
                    foreach (Resident resident in tempResident)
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
                    foreach (Resident resident in tempResident)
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
        /// Выдает список нарушителей по конкретному числу нарушений
        /// </summary>
        /// <param name="amount">Число нарушений</param>
        /// <returns>Список нарушителей</returns>
        public List<Resident> GetRuleViolators(int amount)
        {
            List<Resident> RuleViolators = new List<Resident>();
            List<Resident> tempResident = repository.ReadAll().ToList();
            foreach (Resident resident in tempResident)
            {
                if (resident.ResidentParams.Warnings.Count >= amount)
                {
                    RuleViolators.Add(resident);
                }
            }
            return RuleViolators;
        }

        /// <summary>
        /// Выдает список нарушителей по числу нарушений MAX_AMOUNT_OF_WARNINGS
        /// </summary>
        /// <param name="amount">Число нарушений</param>
        /// <returns>Список нарушителей</returns>
        public List<Resident> GetRuleViolators()
        {
            List<Resident> RuleViolators = new List<Resident>();
            List<Resident> tempResident = repository.ReadAll().ToList();
            foreach (Resident resident in tempResident)
            {
                if (resident.ResidentParams.Warnings.Count >= ResidentParams.MAX_AMOUNT_OF_WARNINGS)
                {
                    RuleViolators.Add(resident);
                }
            }
            return RuleViolators;
        }

        /// <summary>
        /// Выдает список должников
        /// </summary>
        /// <returns></returns>
        public List<Resident> GetDebtors()
        {
            List<Resident> Debtors = new List<Resident>();
            List<Resident> tempResident = repository.ReadAll().ToList();
            foreach (Resident resident in tempResident)
            {
                if (resident.ResidentParams.Balance < 0) { Debtors.Add(resident); }
            }
            return Debtors;
        }

        /// <summary>
        /// Вычесть сумму оплаты за один день у каждого жителя
        /// </summary>
        public void ChargeDaily()
        {
            List<Resident> tempResident = repository.ReadAll().ToList();
            if (tempResident.Count == 0) { ExitMessage = "Ошибка: жители отсутствуют"; return; }
            foreach (Resident resident in tempResident)
            {
                resident.ResidentParams.Balance -= MAX_COST_PER_DAY;
            }
            ExitMessage = $"Успешно списано {MAX_COST_PER_DAY} рублей у {tempResident.Count} жителей";
        }
        ///
        private void ChangeHealthBasedOnIllness(int residentIndex, string illnessName, bool incrementHealth)
        {
            List<Resident> tempResidents = repository.ReadAll().ToList();
            if (tempResidents[residentIndex].ResidentParams.Health < 5)
            {
                tempResidents[residentIndex].ResidentParams.Health = 1;
                ExitMessage = "";
                return; 
            }
            if (!incrementHealth)
            {
                int amount = (int)illnesses[illnessName];
                int newHealth = (int)tempResidents[residentIndex].ResidentParams.Health - amount;
                if (newHealth <= 0) { tempResidents[residentIndex].ResidentParams.Health = 0; }
                else { tempResidents[residentIndex].ResidentParams.Health -= (uint)amount; }
            }
            else
            {
                tempResidents[residentIndex].ResidentParams.Health += illnesses[illnessName];
            }
            repository.UpdateAll(tempResidents);
        }
    }
}
