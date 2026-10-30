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
    /// Фасад бизнес-логики. Делегирует вызовы сервисам.
    /// </summary>
    public class Logic
    {
        private readonly ResidentService _residentService;
        private readonly HealthService _healthService;
        private readonly WarningService _warningService;
        private readonly PaymentService _paymentService;

        /// <summary>
        /// Создаёт бизнес-логику с выбранным репозиторием.
        /// </summary>
        /// <param name="repType">Тип репозитория: "EF" или "Dapper".</param>
        public Logic(string repType)
        {
            IRepository<Resident> repository = RepositoryFactory.Create(repType);
            _residentService = new ResidentService(repository);
            _healthService = new HealthService(_residentService);
            _warningService = new WarningService(_residentService);
            _paymentService = new PaymentService(_residentService);
        }

        /// <summary>
        /// Список всех жителей.
        /// </summary>
        public List<Resident> Residents
        {
            get { return _residentService.GetAll(); }
        }

        /// <summary>
        /// Стоимость проживания в день.
        /// </summary>
        public int MAX_COST_PER_DAY
        {
            get { return _paymentService.MAX_COST_PER_DAY; }
            set { _paymentService.MAX_COST_PER_DAY = value; }
        }

        /// <summary>
        /// C-операция. Создать жителя.
        /// </summary>
        public string CreateResident(ResidentParams rp) => _residentService.Create(rp);

        /// <summary>
        /// R-операция. Прочитать все параметры жителя одной строкой.
        /// </summary>
        public string ReadResidentParatemers(int index) => _residentService.Read(index);

        /// <summary>
        /// U-операция. Обновить один параметр жителя.
        /// </summary>
        public string UpdateResidentParatemer(string parameterName, int index, object value) => _residentService.Update(parameterName, index, value);

        /// <summary>
        /// D-операция. Удалить жителя.
        /// </summary>
        public string DeleteResident(Resident resident) => _residentService.Delete(resident);

        /// <summary>
        /// Список больных жителей по названию болезни.
        /// </summary>
        public List<Resident> GetIllResidents(string illnessName) => _healthService.GetIllResidents(illnessName);

        /// <summary>
        /// Список нарушителей по типу предупреждения.
        /// </summary>
        public List<Resident> GetRuleViolators(Warning.WarningType type) => _warningService.GetViolatorsByType(type);

        /// <summary>
        /// Список нарушителей по числу предупреждений.
        /// </summary>
        public List<Resident> GetRuleViolators(int amount) => _warningService.GetViolatorsByCount(amount);

        /// <summary>
        /// Список нарушителей по максимальному числу предупреждений.
        /// </summary>
        public List<Resident> GetRuleViolators() => _warningService.GetViolatorsByCount(ResidentParams.MAX_AMOUNT_OF_WARNINGS);

        /// <summary>
        /// Список должников.
        /// </summary>
        public List<Resident> GetDebtors() => _paymentService.GetDebtors();

        /// <summary>
        /// Списать аренду за день у всех жителей.
        /// </summary>
        public string ChargeDaily() => _paymentService.ChargeDaily();
    }

    /// <summary>
    /// OCP: фабрика репозиториев. Создание по типу.
    /// </summary>
    public static class RepositoryFactory
    {
        private static readonly Dictionary<string, Func<IRepository<Resident>>> _creators =
            new Dictionary<string, Func<IRepository<Resident>>>
            {
                { "EF", () => new EntityRepository(new Context()) },
                { "Dapper", () => new DapperRepository() }
            };

        /// <summary>
        /// Создаёт репозиторий по строковому типу.
        /// </summary>
        /// <param name="repType">"EF" или "Dapper".</param>
        /// <returns>Экземпляр репозитория.</returns>
        public static IRepository<Resident> Create(string repType)
        {
            if (repType != null && _creators.ContainsKey(repType))
            {
                return _creators[repType]();
            }
            return _creators["EF"]();
        }
    }

    /// <summary>
    /// SRP: операции CRUD над жителями и кэш.
    /// </summary>
    public class ResidentService
    {
        private readonly IRepository<Resident> _repository;
        private readonly ResidentParameterUpdater _updater;
        private List<Resident> _cache = new List<Resident>();

        /// <summary>
        /// Создаёт сервис жителей с указанным репозиторием.
        /// </summary>
        /// <param name="repository">Репозиторий (EF или Dapper).</param>
        public ResidentService(IRepository<Resident> repository)
        {
            _repository = repository;
            _updater = new ResidentParameterUpdater();
            ReloadResidents();
        }

        /// <summary>
        /// Перезагружает кэш из репозитория.
        /// </summary>
        private void ReloadResidents()
        {
            _cache = _repository.ReadAll().ToList();
        }

        /// <summary>
        /// Возвращает кэш жителей.
        /// </summary>
        public List<Resident> GetAll() => _cache;

        /// <summary>
        /// Создаёт жителя и добавляет в кэш.
        /// </summary>
        public string Create(ResidentParams rp)
        {
            Resident resident = new Resident(rp);
            _repository.Add(resident);
            _cache.Add(resident);
            return $"Житель {rp.FirstName} успешно добавлен";
        }

        /// <summary>
        /// Возвращает все параметры жителя одной строкой.
        /// </summary>
        public string Read(int index)
        {
            Resident resident = _cache[index];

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

            return resident.ResidentParams.FirstName + "; " +
                   resident.ResidentParams.LastName + "; " +
                   resident.ResidentParams.Patronymic + "; " +
                   resident.ResidentParams.Age + "; " +
                   resident.ResidentParams.RoomNumber + "; " +
                   resident.ResidentParams.Balance + "; " +
                   resident.ResidentParams.Health + "; " +
                   warnings + "; " + healthPrescriptions;
        }

        /// <summary>
        /// Обновляет параметр жителя через стратегии и сохраняет в репозиторий.
        /// </summary>
        public string Update(string parameterName, int index, object value)
        {
            Resident resident = _cache[index];
            string message = _updater.Update(resident, parameterName, value);
            _repository.Update(resident);
            return message;
        }

        /// <summary>
        /// Удаляет жителя из репозитория и кэша.
        /// </summary>
        public string Delete(Resident resident)
        {
            _repository.Delete(resident);
            _cache.Remove(resident);
            return $"Житель {resident.ResidentParams.FirstName} успешно удален";
        }

        /// <summary>
        /// Возвращает индекс жителя в кэше.
        /// </summary>
        public int IndexOf(Resident resident)
        {
            for (int i = 0; i < _cache.Count; i++)
                if (_cache[i] == resident) return i;
            return -1;
        }
    }

    /// <summary>
    /// OCP: интерфейс стратегии обновления параметра.
    /// </summary>
    public interface IResidentUpdater
    {
        /// <summary>
        /// Обновляет параметр жителя и возвращает сообщение.
        /// </summary>
        string Update(Resident resident, object value);
    }

    /// <summary>
    /// OCP: словарь стратегий обновления параметров.
    /// </summary>
    public class ResidentParameterUpdater
    {
        private readonly Dictionary<string, IResidentUpdater> _updaters;

        /// <summary>
        /// Инициализирует словарь стратегий.
        /// </summary>
        public ResidentParameterUpdater()
        {
            _updaters = new Dictionary<string, IResidentUpdater>
            {
                { "firstname", new FirstNameUpdater() },
                { "lastname", new LastNameUpdater() },
                { "patronymic", new PatronymicUpdater() },
                { "age", new AgeUpdater() },
                { "roomnumber", new RoomNumberUpdater() },
                { "balance", new BalanceUpdater() },
                { "health", new HealthUpdater() },
                { "warnings", new WarningsUpdater() },
                { "healthprescriptions", new HealthPrescriptionsUpdater() }
            };
        }

        /// <summary>
        /// Обновляет параметр по имени через словарь стратегий.
        /// </summary>
        public string Update(Resident resident, string parameterName, object value)
        {
            string key = parameterName.ToLower();
            if (_updaters.ContainsKey(key))
            {
                return _updaters[key].Update(resident, value);
            }
            return $"Ошибка: параметра {parameterName} не существует";
        }
    }

    /// <summary>
    /// Стратегия обновления имени.
    /// </summary>
    public class FirstNameUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            string newFirstName = (string)value;
            string message = $"Успешно изменено имя {resident.ResidentParams.FirstName} на {newFirstName}";
            resident.ResidentParams.FirstName = newFirstName;
            return message;
        }
    }

    /// <summary>
    /// Стратегия обновления фамилии.
    /// </summary>
    public class LastNameUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            string newLastName = (string)value;
            string message = $"Успешно изменена фамилия {resident.ResidentParams.FirstName} на {newLastName}";
            resident.ResidentParams.LastName = newLastName;
            return message;
        }
    }

    /// <summary>
    /// Стратегия обновления отчества.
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

    /// <summary>
    /// Стратегия обновления возраста.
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

    /// <summary>
    /// Стратегия обновления номера комнаты.
    /// </summary>
    public class RoomNumberUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newRoomNumber = (int)value;
            string message = $"Успешно сменена комната {resident.ResidentParams.FirstName} на {newRoomNumber}";
            resident.ResidentParams.RoomNumber = newRoomNumber;
            return message;
        }
    }

    /// <summary>
    /// Стратегия обновления баланса.
    /// </summary>
    public class BalanceUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newBalance = (int)value;
            string message = $"Успешно изменен баланс {resident.ResidentParams.FirstName} на {newBalance}";
            resident.ResidentParams.Balance = newBalance;
            return message;
        }
    }

    /// <summary>
    /// Стратегия обновления здоровья.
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

    /// <summary>
    /// Стратегия обновления предупреждений.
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

    /// <summary>
    /// Стратегия обновления болезней.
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
        /// Изменяет здоровье жителя в зависимости от болезни.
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

    /// <summary>
    /// SRP: сервис поиска больных.
    /// </summary>
    public class HealthService
    {
        private readonly ResidentService _residentService;

        /// <summary>
        /// Создаёт сервис с доступом к списку жителей.
        /// </summary>
        public HealthService(ResidentService residentService)
        {
            _residentService = residentService;
        }

        /// <summary>
        /// Возвращает список больных по болезни.
        /// </summary>
        public List<Resident> GetIllResidents(string illnessName)
        {
            List<Resident> illResidents = new List<Resident>();
            List<Resident> all = _residentService.GetAll();
            foreach (Resident resident in all)
            {
                if (resident.ResidentParams.HealthPrescriptions.ContainsKey(illnessName))
                {
                    illResidents.Add(resident);
                }
            }
            return illResidents;
        }
    }

    /// <summary>
    /// SRP: сервис поиска нарушителей.
    /// </summary>
    public class WarningService
    {
        private readonly ResidentService _residentService;

        /// <summary>
        /// Создаёт сервис с доступом к списку жителей.
        /// </summary>
        public WarningService(ResidentService residentService)
        {
            _residentService = residentService;
        }

        /// <summary>
        /// Нарушители по типу предупреждения.
        /// </summary>
        public List<Resident> GetViolatorsByType(Warning.WarningType warningType)
        {
            List<Resident> ruleViolators = new List<Resident>();
            List<Resident> all = _residentService.GetAll();

            if (warningType == Warning.WarningType.NULL) return ruleViolators;

            foreach (Resident resident in all)
            {
                foreach (Warning warning in resident.ResidentParams.Warnings)
                {
                    if (warning.warningType == warningType)
                    {
                        ruleViolators.Add(resident);
                        break;
                    }
                }
            }
            return ruleViolators;
        }

        /// <summary>
        /// Нарушители по числу предупреждений.
        /// </summary>
        public List<Resident> GetViolatorsByCount(int amount)
        {
            List<Resident> ruleViolators = new List<Resident>();
            List<Resident> all = _residentService.GetAll();
            foreach (Resident resident in all)
            {
                if (resident.ResidentParams.Warnings.Count >= amount)
                {
                    ruleViolators.Add(resident);
                }
            }
            return ruleViolators;
        }
    }

    /// <summary>
    /// SRP: сервис оплаты и должников.
    /// </summary>
    public class PaymentService
    {
        private readonly ResidentService _residentService;

        /// <summary>
        /// Стоимость проживания в день.
        /// </summary>
        public int MAX_COST_PER_DAY { get; set; } = 1000;

        /// <summary>
        /// Создаёт сервис с доступом к списку жителей.
        /// </summary>
        public PaymentService(ResidentService residentService)
        {
            _residentService = residentService;
        }

        /// <summary>
        /// Список должников.
        /// </summary>
        public List<Resident> GetDebtors()
        {
            List<Resident> debtors = new List<Resident>();
            List<Resident> all = _residentService.GetAll();
            foreach (Resident resident in all)
            {
                if (resident.ResidentParams.Balance < 0) { debtors.Add(resident); }
            }
            return debtors;
        }

        /// <summary>
        /// Списывает аренду за день у всех жителей.
        /// </summary>
        public string ChargeDaily()
        {
            List<Resident> all = _residentService.GetAll();
            if (all.Count == 0)
            {
                return "Ошибка: жители отсутствуют";
            }

            foreach (Resident resident in all)
            {
                resident.ResidentParams.Balance -= MAX_COST_PER_DAY;
            }

            return $"Успешно списано {MAX_COST_PER_DAY} рублей у {all.Count} жителей";
        }
    }
}