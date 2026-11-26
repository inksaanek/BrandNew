using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
namespace Model
{
    /// <summary>
    /// Класс, представляющий жителя дома престарелых
    /// </summary>
    public class Resident : IDomainObject
    {
        public int Id { get; set; }

        /// <summary>
        /// Параметры жителя
        /// </summary>
        public ResidentParams ResidentParams { get; set; }

        /// <summary>
        /// Конструктор жителя с заданными параметрами
        /// </summary>
        /// <param name="ResidentParams">Параметры жителя</param>
        public Resident(ResidentParams ResidentParams)
        {
            this.ResidentParams = ResidentParams;
        }

        /// <summary>
        /// Пустой конструктор жителя
        /// </summary>
        public Resident() { }

        public ResidentEventArgs ToResidentEventArgs()
        {
            return new ResidentEventArgs
            {
                Id = this.Id, 
                FirstName = this.ResidentParams.FirstName,
                LastName = this.ResidentParams.LastName,
                Patronymic = this.ResidentParams.Patronymic,
                Age = this.ResidentParams.Age,
                RoomNumber = this.ResidentParams.RoomNumber,
                Balance = this.ResidentParams.Balance,
                Health = this.ResidentParams.Health,
            };
        }
    }

    /// <summary>
    /// Класс, представляющий предупреждение жителя
    /// </summary>
    public class Warning
    {
        /// <summary>
        /// Тип предупреждения
        /// </summary>
        public enum WarningType
        {
            DisciplinaryOffense,
            AntiSanitation,
            NULL
        }

        /// <summary>
        /// Текст предупреждения
        /// </summary>
        public string Message { get; set; }
        public WarningType warningType { get; set; }

        /// <summary>
        /// Конструктор предупреждения с заданным типом и сообщением
        /// </summary>
        /// <param name="warningType">Тип предупреждения</param>
        /// <param name="message">Текст сообщения</param>
        public Warning(WarningType warningType, string message)
        {
            this.warningType = warningType;
            Message = message;
        }

        /// <summary>
        /// Пустой конструктор предупреждения
        /// </summary>
        public Warning() { }

        /// <summary>
        /// Возвращает индекс конца типа предупреждения в строке
        /// </summary>
        /// <param name="warningType">Строка с типом предупреждения</param>
        /// <returns>Индекс символа-разделителя</returns>
        public static int GetWarningTypeEndIndex(string warningType)
        {
            return WarningParser.GetWarningTypeEndIndex(warningType);
        }

        /// <summary>
        /// Преобразует строку в тип предупреждения
        /// </summary>
        /// <param name="warningType">Строка с типом предупреждения</param>
        /// <returns>Тип предупреждения</returns>
        public static WarningType GetWarningType(string warningType)
        {
            return WarningParser.GetWarningType(warningType);
        }

        
    }

    /// <summary>
    /// Параметры жителя
    /// </summary>
    public class ResidentParams
    {
        /// <summary>
        /// Пороговое значение хорошего здоровья
        /// </summary>
        public const uint GOOD_HEALTH = 70;

        /// <summary>
        /// Максимально допустимое количество предупреждений
        /// </summary>
        public const int MAX_AMOUNT_OF_WARNINGS = 7;

        private string _firstName;
        private string _lastName;
        private string _patronymic;

        private int _age;
        private int _roomNumber;
        private int _health;
        private int _balance;

        /// <summary>
        /// Возраст жителя
        /// </summary>
        public int Age
        {
            get { return _age; }
            set { _age = ResidentValidator.ValidateAge(value); }
        }

        /// <summary>
        /// Номер комнаты
        /// </summary>
        public int RoomNumber
        {
            get { return _roomNumber; }
            set { _roomNumber = ResidentValidator.ValidateRoomNumber(value); }
        }

        /// <summary>
        /// Здоровье
        /// </summary>
        public int Health
        {
            get { return _health; }
            set { _health = ResidentValidator.ValidateHealth(value); }
        }

        /// <summary>
        /// Список предупреждений жителя
        /// </summary>
        [NotMapped]
        public List<Warning> Warnings { get; set; }

        /// <summary>
        /// JSON-вид списка предупреждений для хранения в бд
        /// </summary>
        public string WarningsJson
        {
            get { return ResidentJsonSerializer.SerializeWarnings(Warnings); }
            set { Warnings = ResidentJsonSerializer.DeserializeWarnings(value); }
        }

        /// <summary>
        /// Словарь болезней и назначенных лечений к ним
        /// </summary>
        [NotMapped]
        public Dictionary<string, string> HealthPrescriptions { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// JSON-вид словаря болезней и назначенных лечений к ним для хранения в бд
        /// </summary>
        public string HealthPrescriptionsJson
        {
            get { return ResidentJsonSerializer.SerializeHealthPrescriptions(HealthPrescriptions); }
            set { HealthPrescriptions = ResidentJsonSerializer.DeserializeHealthPrescriptions(value); }
        }

        /// <summary>
        /// Удаляет предупреждение по тексту сообщения
        /// </summary>
        /// <param name="warningMessage">Текст предупреждения</param>
        public void RemoveWarningByString(string warningMessage)
        {
            if (warningMessage.EndsWith("-1"))
            {
                warningMessage = warningMessage.Substring(0, warningMessage.Length - 2);
            }
            for (int i = Warnings.Count - 1; i >= 0; i--)
            {
                if (Warnings[i].Message == warningMessage)
                {
                    Warnings.RemoveAt(i);
                    return;
                }
            }
        }

        /// <summary>
        /// Пустой конструктор параметров жителя
        /// </summary>
        public ResidentParams()
        {
            Warnings = new List<Warning>();
            HealthPrescriptions = new Dictionary<string, string>();
        }

        /// <summary>
        /// Конструктор параметров жителя
        /// </summary>
        public ResidentParams(string FirstName, string LastName, string Patronymic, int Age, int RoomNumber, int Balance, int Health, List<Warning> Warnings)
        {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Patronymic = Patronymic;
            this.Age = Age;
            this.RoomNumber = RoomNumber;
            this.Balance = Balance;
            this.Health = Health;
            this.Warnings = Warnings;
        }

        /// <summary>
        /// Баланс жителя
        /// </summary>
        public int Balance
        {
            get { return _balance; }
            set { _balance = ResidentValidator.ValidateBalance(value); }
        }

        /// <summary>
        /// Имя жителя
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = ResidentValidator.ValidateName(value); }
        }

        /// <summary>
        /// Фамилия жителя
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set { _lastName = ResidentValidator.ValidateName(value); }
        }

        /// <summary>
        /// Отчество жителя
        /// </summary>
        public string Patronymic
        {
            get { return _patronymic; }
            set { _patronymic = ResidentValidator.ValidateName(value); }
        }
    }

    /// <summary>
    /// S: валидация полей жителя
    /// </summary>
    public static class ResidentValidator
    {
        /// <summary>
        /// Проверяет и корректирует длину имени
        /// </summary>
        /// <param name="value">Исходное значение</param>
        /// <returns>Скорректированное имя</returns>
        public static string ValidateName(string value)
        {
            if (value == null) return "";
            if (value.Length > 100) return value.Substring(0, 100);
            return value;
        }

        /// <summary>
        /// Проверяет и корректирует возраст
        /// </summary>
        /// <param name="value">Исходный возраст</param>
        /// <returns>Скорректированный возраст</returns>
        public static int ValidateAge(int value)
        {
            if (value >= 0 && value <= 120) return value;
            return 120;
        }

        /// <summary>
        /// Проверяет и корректирует номер комнаты
        /// </summary>
        /// <param name="value">Исходный номер</param>
        /// <returns>Скорректированный номер</returns>
        public static int ValidateRoomNumber(int value)
        {
            if (value > 0 && value <= 9999) return value;
            return 0;
        }

        /// <summary>
        /// Проверяет и корректирует уровень здоровья
        /// </summary>
        /// <param name="value">Исходный уровень здоровья</param>
        /// <returns>Скорректированный уровень здоровья</returns>
        public static int ValidateHealth(int value)
        {
            if (value >= 0 && value <= 100) return value;
            return 100;
        }

        /// <summary>
        /// Проверяет и корректирует баланс
        /// </summary>
        /// <param name="value">Исходный баланс</param>
        /// <returns>Скорректированный баланс</returns>
        public static int ValidateBalance(int value)
        {
            return value;
        }
    }

    /// <summary>
    /// S: парсинг типа предупреждения из строки
    /// </summary>
    public static class WarningParser
    {
        /// <summary>
        /// Возвращает индекс конца типа предупреждения в строке
        /// </summary>
        /// <param name="warningType">Строка с типом предупреждения</param>
        /// <returns>Индекс разделителя</returns>
        public static int GetWarningTypeEndIndex(string warningType)
        {
            for (int i = 0; i < warningType.Length; i++)
                if (warningType[i] == '*') return i;
            return warningType.Length;
        }

        /// <summary>
        /// Преобразует строку в тип предупреждения
        /// </summary>
        /// <param name="warningType">Строка с типом предупреждения</param>
        /// <returns>Тип предупреждения</returns>
        public static Warning.WarningType GetWarningType(string warningType)
        {
            int subStrIndex = GetWarningTypeEndIndex(warningType);
            switch (warningType.Substring(0, subStrIndex).ToLower())
            {
                case "disciplinaryoffense":
                    return Warning.WarningType.DisciplinaryOffense;
                case "antisanitation":
                    return Warning.WarningType.AntiSanitation;
                default:
                    break;
            }
            return Warning.WarningType.NULL;
        }
    }

    /// <summary>
    /// S: JSON сериализация полей ResidentParams
    /// </summary>
    public static class ResidentJsonSerializer
    {
        /// <summary>
        /// Сериализует список предупреждений в JSON
        /// </summary>
        /// <param name="warnings">Список предупреждений</param>
        /// <returns>JSON строка</returns>
        public static string SerializeWarnings(List<Warning> warnings)
        {
            return JsonConvert.SerializeObject(warnings);
        }

        /// <summary>
        /// Десериализует список предупреждений из JSON
        /// </summary>
        /// <param name="json">JSON строка</param>
        /// <returns>Список предупреждений</returns>
        public static List<Warning> DeserializeWarnings(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<Warning>();
            return JsonConvert.DeserializeObject<List<Warning>>(json);
        }

        /// <summary>
        /// Сериализует словарь лечения в JSON
        /// </summary>
        /// <param name="health">Словарь лечения</param>
        /// <returns>JSON-строка</returns>
        public static string SerializeHealthPrescriptions(Dictionary<string, string> health)
        {
            return JsonConvert.SerializeObject(health);
        }

        /// <summary>
        /// Десериализует словарь лечения из JSON
        /// </summary>
        /// <param name="json">JSON строка</param>
        /// <returns>Словарь лечения</returns>
        public static Dictionary<string, string> DeserializeHealthPrescriptions(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new Dictionary<string, string>();
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        }
    }
}