using DataAccessLayer;
using Model;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogical
{
    /// <summary>
    /// S: операции CRUD над жителями и кэш
    /// </summary>
    public class ResidentService : IResidentService
    {
        private readonly IRepository<Resident> _repository;
        private readonly ResidentParameterUpdater _updater;
        private List<Resident> _cache = new List<Resident>();

        /// <summary>
        /// Создаёт сервис жителей с указанным репозиторием
        /// </summary>
        /// <param name="repository">Репозиторий (EF или Dapper)</param>
        public ResidentService(IRepository<Resident> repository)
        {
            _repository = repository;
            _updater = new ResidentParameterUpdater();
            ReloadResidents();
        }

        /// <summary>
        /// Перезагружает кэш из репозитория
        /// </summary>
        private void ReloadResidents()
        {
            _cache = _repository.ReadAll().ToList();
        }

        /// <summary>
        /// Возвращает кэш жителей
        /// </summary>
        public List<Resident> GetAll() { return _cache; }

        /// <summary>
        /// Создаёт жителя и добавляет в кэш
        /// </summary>
        public string Create(ResidentParams rp)
        {
            Resident resident = new Resident(rp);
            _repository.Add(resident);
            ReloadResidents();

            return $"Житель {rp.FirstName} успешно добавлен";
        }

        /// <summary>
        /// Возвращает все параметры жителя одной строкой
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
        /// Обновляет параметр жителя через стратегии и сохраняет в репозиторий
        /// </summary>
        public string Update(string parameterName, int index, object value)
        {
            Resident resident = _cache[index];
            string message = _updater.Update(resident, parameterName, value);
            _repository.Update(resident);
            return message;
        }

        /// <summary>
        /// Удаляет жителя из репозитория и кэша
        /// </summary>
        public string Delete(Resident resident)
        {
            _repository.Delete(resident);
            _cache.Remove(resident);
            return $"Житель {resident.ResidentParams.FirstName} успешно удален";
        }

        /// <summary>
        /// Возвращает индекс жителя в кэше
        /// </summary>
        public int IndexOf(Resident resident)
        {
            for (int i = 0; i < _cache.Count; i++)
                if (_cache[i] == resident) return i;
            return -1;
        }
    }
}