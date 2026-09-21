using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Resident
    {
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

        public static int GetWarningTypeEndIndex(string warningType)
        {
            for (int i = 0; i < warningType.Length; i++)
                if (warningType[i] == '*') return i;
            return warningType.Length;
        }
        public static WarningType GetWarningType(string warningType)
        {
            int subStrIndex = GetWarningTypeEndIndex(warningType);
            switch (warningType.Substring(0, subStrIndex).ToLower())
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

        private uint _age;
        private uint _roomNumber;
        private int _balance;
        private uint _health;
        public List<Warning> Warnings { get; set; }

        /// <summary>
        /// Key - болезнь, Value - назначенное лечение 
        /// </summary>
        public Dictionary<string, string> HealthPrescriptions { get; set; } = new Dictionary<string, string>();
        public void RemoveWarningByString(string unprocessedWarningMessage)
        {
            int subStrIndex = GetWarningTypeEndIndex(unprocessedWarningMessage);
            string warningMessage = unprocessedWarningMessage.Substring(subStrIndex + 1);

            // убираем возможный суффикс "-1"
            if (warningMessage.EndsWith("-1"))
                warningMessage = warningMessage.Substring(0, warningMessage.Length - 2);

            for (int i = Warnings.Count - 1; i >= 0; i--)
            {
                if (Warnings[i].Message == warningMessage)
                {
                    Warnings.RemoveAt(i);
                    return;
                }
            }
        }

        public ResidentParams(string FirstName, string LastName, string Patronymic, uint Age, uint RoomNumber, int Balance, uint Health, List<Warning> Warnings)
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
        public uint Health
        {
            get { return _health; }
            set { if (value <= 100) { _health = value; } else { _health = 100; } }
        }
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

        public uint Age
        {
            get { return _age; }
            set { if (value <= 120) { _age = value; } else { _age = 120; } }
        }

        public uint RoomNumber
        {
            get { return _roomNumber; }
            set { if (value > 0 && value <= 9999) { _roomNumber = value; } else { _roomNumber = 0; } }
        }


    }
}
