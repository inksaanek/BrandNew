using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
namespace Model
{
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
            for (int i = 0; i < warningType.Length; i++)
                if (warningType[i] == '*') return i;
            return warningType.Length;
        }
        public static WarningType GetWarningType(string warningType)
        {
            int subStrIndex = GetWarningTypeEndIndex(warningType);
            switch (warningType.ToLower())
            {
                case "disciplinaryoffense":
                    return WarningType.DisciplinaryOffense;
                case "antisanitation":
                    return WarningType.AntiSanitation;
                default:
                    break;
            }
            return WarningType.NULL;
        }
    }
    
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
            set { if (value >= 0 && value <= 120) { _age = value; } else { _age = 120; } }
        }

        public int RoomNumber
        {
            get { return _roomNumber; }
            set { if (value > 0 && value <= 9999) { _roomNumber = value; } else { _roomNumber = 0; } }
        }

        public int Health
        {
            get { return _health; }
            set { if (value >= 0 && value <= 100) { _health = value; } else { _health = 100; } }
        }





        [NotMapped]
        public List<Warning> Warnings { get; set; }
        public string WarningsJson
        {
            get { return JsonConvert.SerializeObject(Warnings); }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Warnings = new List<Warning>();
                }
                else
                { 
                    Warnings = JsonConvert.DeserializeObject<List<Warning>>(value);
                }
            }
        }
        /// <summary>
        /// Key - болезнь, Value - назначенное лечение 
        /// </summary>
        /// 
        [NotMapped]
        public Dictionary<string,string> HealthPrescriptions { get; set; } = new Dictionary<string, string>();
        public string HealthPrescriptionsJson
        {
            get { return JsonConvert.SerializeObject(HealthPrescriptions); }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    HealthPrescriptions = new Dictionary<string, string>();
                }
                else
                {
                    HealthPrescriptions = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
                }
            }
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


        public int Balance { get { return _balance; } set { _balance = value; } }
        public string FirstName
        {
            get
            {
                return _firstName;
            }
            set
            {
                if (value.Length > 100) { _firstName = value.Substring(0, 100); }
                else { _firstName = value; }
            }
        }

        public string LastName
        {
            get
            {
                return _lastName;
            }
            set
            {
                if (value.Length > 100) { _lastName = value.Substring(0, 100); }
                else { _lastName = value; }
            }
        }

        public string Patronymic
        {
            get
            {
                return _patronymic;
            }
            set
            {
                if (value.Length > 100) { _patronymic = value.Substring(0, 100); }
                else { _patronymic = value; }
            }
        }


    }
}
