using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using DataAccessLayer;

namespace BusinessLogical
{
    /// <summary>
    /// Бизнес-логика приложения "Дом престарелых".
    /// Работает с репозиторием, кэширует список жителей.
    /// </summary>
    public class Logic
    {
        /// <summary>
        /// Репозиторий для доступа к данным.
        /// </summary>
        private readonly IRepository<Resident> _repository;

        /// <summary>
        /// Кэш жителей — чтобы не дёргать БД на каждый чих.
        /// </summary>
        private List<Resident> _cache;

        /// <summary>
        /// Стоимость проживания в день.
        /// </summary>
        public int MAX_COST_PER_DAY { get; set; } = 1000;

        /// <summary>
        /// Сообщение о результате последней операции.
        /// </summary>
        public string ExitMessage { get; private set; }

        /// <summary>
        /// Урон здоровью от болезней.
        /// </summary>
        private Dictionary<string, uint> illnesses = new Dictionary<string, uint>()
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
        /// Создаёт бизнес-логику с указанным репозиторием.
        /// </summary>
        /// <param name="repository">Репозиторий (EF или Dapper).</param>
        public Logic(IRepository<Resident> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Список жителей (из кэша).
        /// </summary>
        public List<Resident> Residents
        {
            get { return GetResidents(); }
        }

        /// <summary>
        /// Очищает сообщение о результате.
        /// </summary>
        public void ResetExitMessage() { ExitMessage = ""; }

        /// <summary>
        /// Возвращает кэш жителей. Если кэш пуст — читает из репозитория.
        /// </summary>
        private List<Resident> GetResidents()
        {
            if (_cache == null)
            {
                _cache = _repository.ReadAll().ToList();
            }
            return _cache;
        }

        /// <summary>
        /// Сбрасывает кэш — после операций изменения.
        /// </summary>
        private void InvalidateCache()
        {
            _cache = null;
        }

        // ================================================================
        //  C — Создание
        // ================================================================

        /// <summary>
        /// Создать жителя.
        /// </summary>
        /// <param name="resident">Новый житель.</param>
        public void CreateResident(Resident resident)
        {
            _repository.Add(resident);
            InvalidateCache();
            ExitMessage = "Житель " + resident.FirstName + " успешно добавлен";
        }

        // ================================================================
        //  R — Чтение
        // ================================================================

        /// <summary>
        /// Прочитать все параметры жителя одной строкой.
        /// </summary>
        /// <param name="residentId">Идентификатор жителя.</param>
        /// <returns>Строка со всеми параметрами через "; ".</returns>
        public string ReadResidentParatemers(int residentId)
        {
            Resident resident = _repository.ReadById(residentId);

            string warnings = "";
            if (resident.Warnings != null && resident.Warnings.Count > 0)
            {
                for (int i = 0; i < resident.Warnings.Count; i++)
                {
                    if (i != resident.Warnings.Count - 1)
                    {
                        warnings = warnings + resident.Warnings[i].warningType.ToString() + ": " + resident.Warnings[i].Message + "&";
                    }
                    else
                    {
                        warnings = warnings + resident.Warnings[i].warningType.ToString() + ": " + resident.Warnings[i].Message;
                    }
                }
            }
            else
            {
                warnings = "нет";
            }

            string healthPrescriptions = "";
            if (resident.HealthPrescriptions != null && resident.HealthPrescriptions.Count > 0)
            {
                for (int i = 0; i < resident.HealthPrescriptions.Count; i++)
                {
                    if (i != resident.HealthPrescriptions.Count - 1)
                    {
                        healthPrescriptions = healthPrescriptions + resident.HealthPrescriptions[i].Illness + ": " + resident.HealthPrescriptions[i].Treatment + "&";
                    }
                    else
                    {
                        healthPrescriptions = healthPrescriptions + resident.HealthPrescriptions[i].Illness + ": " + resident.HealthPrescriptions[i].Treatment;
                    }
                }
            }
            else
            {
                healthPrescriptions = "нет";
            }

            string result =
                resident.FirstName + "; " +
                resident.LastName + "; " +
                resident.Patronymic + "; " +
                resident.Age + "; " +
                resident.RoomNumber + "; " +
                resident.Balance + "; " +
                resident.Health + "; " +
                warnings + "; " + healthPrescriptions;

            ExitMessage = "Житель успешно прочитан";
            return result;
        }

        // ================================================================
        //  U — Обновление
        // ================================================================

        /// <summary>
        /// Обновить одно поле жителя.
        /// Формат value для warnings: WarningType*WarningMessage (-1 в конце = удаление).
        /// Формат value для healthprescriptions: Illness*Treatment (-1 в конце = удаление).
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="residentId">Идентификатор жителя.</param>
        /// <param name="value">Значение.</param>
        public void UpdateResidentParatemer(string parameterName, int residentId, object value)
        {
            Resident resident = _repository.ReadById(residentId);

            switch (parameterName.ToLower())
            {
                case "firstname":
                    resident.FirstName = (string)value;
                    ExitMessage = "Имя изменено на " + value;
                    break;
                case "lastname":
                    resident.LastName = (string)value;
                    ExitMessage = "Фамилия изменена на " + value;
                    break;
                case "patronymic":
                    resident.Patronymic = (string)value;
                    ExitMessage = "Отчество изменено на " + value;
                    break;
                case "age":
                    resident.Age = (uint)value;
                    ExitMessage = "Возраст изменён на " + value;
                    break;
                case "roomnumber":
                    resident.RoomNumber = (uint)value;
                    ExitMessage = "Комната изменена на " + value;
                    break;
                case "balance":
                    resident.Balance = (int)value;
                    ExitMessage = "Баланс изменён на " + value;
                    break;
                case "health":
                    resident.Health = (uint)value;
                    ExitMessage = "Здоровье изменено на " + value;
                    break;
                case "warnings":
                    UpdateWarnings(resident, (string)value);
                    break;
                case "healthprescriptions":
                    UpdateHealthPrescriptions(resident, (string)value);
                    break;
                default:
                    ExitMessage = "Ошибка: параметра " + parameterName + " не существует";
                    return;
            }

            _repository.Update(resident);
            InvalidateCache();
        }

        /// <summary>
        /// Обновляет список предупреждений.
        /// </summary>
        private void UpdateWarnings(Resident resident, string value)
        {
            if (value.ToLower() == "reset")
            {
                resident.Warnings.Clear();
                ExitMessage = "Все предупреждения удалены";
                return;
            }

            string[] parts = value.Split('*');
            string warningType = parts[0];
            string warningMessage = parts[1];

            if (warningMessage.EndsWith("-1"))
            {
                // удаление
                string cleanMessage = warningMessage.Substring(0, warningMessage.Length - 2);
                for (int i = resident.Warnings.Count - 1; i >= 0; i--)
                {
                    if (resident.Warnings[i].Message == cleanMessage)
                    {
                        resident.Warnings.RemoveAt(i);
                        ExitMessage = "Предупреждение удалено";
                        return;
                    }
                }
            }
            else
            {
                // добавление
                Warning w = new Warning(Warning.GetWarningType(warningType), warningMessage);
                resident.Warnings.Add(w);
                ExitMessage = "Предупреждение добавлено";
            }
        }

        /// <summary>
        /// Обновляет список лечений.
        /// </summary>
        private void UpdateHealthPrescriptions(Resident resident, string value)
        {
            if (value.ToLower() == "reset")
            {
                resident.HealthPrescriptions.Clear();
                resident.Health = 100;
                ExitMessage = "Все болезни удалены";
                return;
            }

            string[] parts = value.Split('*');
            string illness = parts[0];
            string treatment = parts[1];

            if (treatment.EndsWith("-1"))
            {
                // удаление
                for (int i = resident.HealthPrescriptions.Count - 1; i >= 0; i--)
                {
                    if (resident.HealthPrescriptions[i].Illness == illness)
                    {
                        resident.HealthPrescriptions.RemoveAt(i);
                        ChangeHealthBasedOnIllness(resident, illness, true);
                        ExitMessage = "Болезнь удалена";
                        return;
                    }
                }
            }
            else
            {
                // добавление
                bool exists = false;
                for (int i = 0; i < resident.HealthPrescriptions.Count; i++)
                {
                    if (resident.HealthPrescriptions[i].Illness == illness)
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    HealthPrescription hp = new HealthPrescription(illness, treatment);
                    resident.HealthPrescriptions.Add(hp);
                    ChangeHealthBasedOnIllness(resident, illness, false);
                    ExitMessage = "Болезнь добавлена";
                }
            }
        }

        // ================================================================
        //  D — Удаление
        // ================================================================

        /// <summary>
        /// Удалить жителя.
        /// </summary>
        public void DeleteResident(Resident resident)
        {
            _repository.Delete(resident);
            InvalidateCache();
            ExitMessage = "Житель " + resident.FirstName + " успешно удалён";
        }

        // ================================================================
        //  Бизнес-функции
        // ================================================================

        /// <summary>
        /// Список больных по названию болезни.
        /// </summary>
        public List<Resident> GetIllResidents(string illnessName)
        {
            List<Resident> result = new List<Resident>();
            List<Resident> all = GetResidents();
            for (int i = 0; i < all.Count; i++)
            {
                for (int j = 0; j < all[i].HealthPrescriptions.Count; j++)
                {
                    if (all[i].HealthPrescriptions[j].Illness == illnessName)
                    {
                        result.Add(all[i]);
                        break;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Список нарушителей по типу предупреждения.
        /// </summary>
        public List<Resident> GetRuleViolators(Warning.WarningType warningType)
        {
            List<Resident> result = new List<Resident>();
            List<Resident> all = GetResidents();
            for (int i = 0; i < all.Count; i++)
            {
                for (int j = 0; j < all[i].Warnings.Count; j++)
                {
                    if (all[i].Warnings[j].warningType == warningType)
                    {
                        result.Add(all[i]);
                        break;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Список нарушителей по числу предупреждений.
        /// </summary>
        public List<Resident> GetRuleViolators(int amount)
        {
            List<Resident> result = new List<Resident>();
            List<Resident> all = GetResidents();
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].Warnings.Count >= amount)
                {
                    result.Add(all[i]);
                }
            }
            return result;
        }

        /// <summary>
        /// Список нарушителей по максимальному числу предупреждений.
        /// </summary>
        public List<Resident> GetRuleViolators()
        {
            return GetRuleViolators(Resident.MAX_AMOUNT_OF_WARNINGS);
        }

        /// <summary>
        /// Список должников (баланс меньше нуля).
        /// </summary>
        public List<Resident> GetDebtors()
        {
            List<Resident> result = new List<Resident>();
            List<Resident> all = GetResidents();
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].Balance < 0)
                {
                    result.Add(all[i]);
                }
            }
            return result;
        }

        /// <summary>
        /// Списать аренду за день у всех жителей.
        /// </summary>
        public void ChargeDaily()
        {
            List<Resident> all = GetResidents();
            if (all.Count == 0)
            {
                ExitMessage = "Ошибка: жители отсутствуют";
                return;
            }
            for (int i = 0; i < all.Count; i++)
            {
                all[i].Balance -= MAX_COST_PER_DAY;
                _repository.Update(all[i]);
            }
            InvalidateCache();
            ExitMessage = "Успешно списано " + MAX_COST_PER_DAY + " рублей у " + all.Count + " жителей";
        }

        // ================================================================
        //  Вспомогательные
        // ================================================================

        /// <summary>
        /// Изменяет здоровье жителя в зависимости от болезни.
        /// </summary>
        /// <param name="resident">Житель.</param>
        /// <param name="illnessName">Название болезни.</param>
        /// <param name="incrementHealth">true — восстановить, false — уменьшить.</param>
        private void ChangeHealthBasedOnIllness(Resident resident, string illnessName, bool incrementHealth)
        {
            if (resident.Health < 5)
            {
                resident.Health = 1;
                return;
            }

            if (!incrementHealth)
            {
                int amount = (int)illnesses[illnessName];
                int newHealth = (int)resident.Health - amount;
                if (newHealth <= 0) { resident.Health = 0; }
                else { resident.Health -= (uint)amount; }
            }
            else
            {
                resident.Health += illnesses[illnessName];
            }
        }
    }
}