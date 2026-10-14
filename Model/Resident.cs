using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Житель дома престарелых.
    /// </summary>
    public class Resident : IDomainObject
    {
        /// <summary>
        /// Максимально допустимое здоровье.
        /// </summary>
        public const uint GOOD_HEALTH = 70;

        /// <summary>
        /// Максимальное количество предупреждений до статуса "нарушитель".
        /// </summary>
        public const int MAX_AMOUNT_OF_WARNINGS = 7;

        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Фамилия.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Отчество.
        /// </summary>
        public string Patronymic { get; set; }

        /// <summary>
        /// Возраст.
        /// </summary>
        public uint Age { get; set; }

        /// <summary>
        /// Номер комнаты.
        /// </summary>
        public uint RoomNumber { get; set; }

        /// <summary>
        /// Баланс (может быть отрицательным).
        /// </summary>
        public int Balance { get; set; }

        /// <summary>
        /// Здоровье (0-100).
        /// </summary>
        public uint Health { get; set; }

        /// <summary>
        /// Предупреждения жителя.
        /// </summary>
        public List<Warning> Warnings { get; set; }

        /// <summary>
        /// Назначенные лечения.
        /// </summary>
        public List<HealthPrescription> HealthPrescriptions { get; set; }

        /// <summary>
        /// Создаёт жителя.
        /// </summary>
        public Resident()
        {
            Warnings = new List<Warning>();
            HealthPrescriptions = new List<HealthPrescription>();
        }
    }
    /// <summary>
    /// Предупреждение жителя.
    /// </summary>
    public class Warning : IDomainObject
    {
        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор жителя, которому принадлежит предупреждение.
        /// </summary>
        public int ResidentId { get; set; }

        /// <summary>
        /// Тип предупреждения.
        /// </summary>
        public WarningType warningType { get; set; }

        /// <summary>
        /// Текст предупреждения.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Создаёт предупреждение.
        /// </summary>
        public Warning(WarningType warningType, string message)
        {
            this.warningType = warningType;
            Message = message;
        }

        /// <summary>
        /// Пустой конструктор для EF.
        /// </summary>
        public Warning() { }

        /// <summary>
        /// Тип предупреждения.
        /// </summary>
        public enum WarningType
        {
            DisciplinaryOffense,
            AntiSanitation,
            NULL
        }

        /// <summary>
        /// Возвращает индекс конца типа в строке (до символа '*').
        /// </summary>
        public static int GetWarningTypeEndIndex(string warningType)
        {
            for (int i = 0; i < warningType.Length; i++)
                if (warningType[i] == '*') return i;
            return warningType.Length;
        }

        /// <summary>
        /// Возвращает тип предупреждения по строке.
        /// </summary>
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
    /// <summary>
    /// Назначенное лечение: болезнь и способ лечения.
    /// </summary>
    public class HealthPrescription : IDomainObject
    {
        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор жителя, которому назначено лечение.
        /// </summary>
        public int ResidentId { get; set; }

        /// <summary>
        /// Название болезни.
        /// </summary>
        public string Illness { get; set; }

        /// <summary>
        /// Способ лечения.
        /// </summary>
        public string Treatment { get; set; }

        /// <summary>
        /// Создаёт назначение.
        /// </summary>
        public HealthPrescription(string illness, string treatment)
        {
            Illness = illness;
            Treatment = treatment;
        }

        /// <summary>
        /// Пустой конструктор для EF.
        /// </summary>
        public HealthPrescription() { }
    }
}