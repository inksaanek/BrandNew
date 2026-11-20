using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// O: словарь стратегий обновления параметров
    /// </summary>
    public class ResidentParameterUpdater
    {
        private readonly Dictionary<string, IResidentUpdater> _updaters;

        /// <summary>
        /// Инициализирует словарь стратегий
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
        /// Обновляет параметр по имени через словарь стратегий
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
}