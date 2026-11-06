using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
namespace Model
{
    /// <summary>
    /// Класс, представляющий жителя дома престарелых
    /// </summary>
    public class Resident : IDomainObject
    {
        public int Id { get; set; }
        public ResidentParams ResidentParams { get; set; }

        public Resident(ResidentParams ResidentParams)
        {
            this.ResidentParams = ResidentParams;
        }

        public Resident() { }
    }

    /// <summary>
    /// Класс, представляющий предупреждение жителя
    /// </summary>
    public class Warning
    {
        public enum WarningType
        {
            DisciplinaryOffense,
            AntiSanitation,
            NULL
        }

        public string Message { get; set; }
        public WarningType warningType { get; set; }

        public Warning(WarningType warningType, string message)
        {
            this.warningType = warningType;
            Message = message;
        }

        public Warning() { }

        public static int GetWarningTypeEndIndex(string warningType)
        {
            return WarningParser.GetWarningTypeEndIndex(warningType);
        }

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
        public const uint GOOD_HEALTH = 70;
        public const int MAX_AMOUNT_OF_WARNINGS = 7;

        private string _firstName;
        private string _lastName;
        private string _patronymic;

        private int _age;
        private int _roomNumber;
        private int _health;
        private int _balance;

        public int Age
        {
            get { return _age; }
            set { _age = ResidentValidator.ValidateAge(value); }
        }

        public int RoomNumber
        {
            get { return _roomNumber; }
            set { _roomNumber = ResidentValidator.ValidateRoomNumber(value); }
        }

        public int Health
        {
            get { return _health; }
            set { _health = ResidentValidator.ValidateHealth(value); }
        }

        [NotMapped]
        public List<Warning> Warnings { get; set; }

        public string WarningsJson
        {
            get { return ResidentJsonSerializer.SerializeWarnings(Warnings); }
            set { Warnings = ResidentJsonSerializer.DeserializeWarnings(value); }
        }

        [NotMapped]
        public Dictionary<string, string> HealthPrescriptions { get; set; } = new Dictionary<string, string>();

        public string HealthPrescriptionsJson
        {
            get { return ResidentJsonSerializer.SerializeHealthPrescriptions(HealthPrescriptions); }
            set { HealthPrescriptions = ResidentJsonSerializer.DeserializeHealthPrescriptions(value); }
        }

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

        public ResidentParams()
        {
            Warnings = new List<Warning>();
            HealthPrescriptions = new Dictionary<string, string>();
        }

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

        public int Balance
        {
            get { return _balance; }
            set { _balance = ResidentValidator.ValidateBalance(value); }
        }

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = ResidentValidator.ValidateName(value); }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = ResidentValidator.ValidateName(value); }
        }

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
        public static string ValidateName(string value)
        {
            if (value == null) return "";
            if (value.Length > 100) return value.Substring(0, 100);
            return value;
        }

        public static int ValidateAge(int value)
        {
            if (value >= 0 && value <= 120) return value;
            return 120;
        }

        public static int ValidateRoomNumber(int value)
        {
            if (value > 0 && value <= 9999) return value;
            return 0;
        }

        public static int ValidateHealth(int value)
        {
            if (value >= 0 && value <= 100) return value;
            return 100;
        }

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
        public static int GetWarningTypeEndIndex(string warningType)
        {
            for (int i = 0; i < warningType.Length; i++)
                if (warningType[i] == '*') return i;
            return warningType.Length;
        }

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
        public static string SerializeWarnings(List<Warning> warnings)
        {
            return JsonConvert.SerializeObject(warnings);
        }

        public static List<Warning> DeserializeWarnings(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<Warning>();
            return JsonConvert.DeserializeObject<List<Warning>>(json);
        }

        public static string SerializeHealthPrescriptions(Dictionary<string, string> health)
        {
            return JsonConvert.SerializeObject(health);
        }

        public static Dictionary<string, string> DeserializeHealthPrescriptions(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new Dictionary<string, string>();
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        }
    }
}
