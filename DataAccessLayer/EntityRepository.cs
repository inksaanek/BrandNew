using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий для работы с бд через EF
    /// </summary>
    public class EntityRepository : IRepository<Resident>
    {
        private readonly Context _context;

        /// <summary>
        /// Инициализирует репозиторий с заданным контекстом бд
        /// </summary>
        /// <param name="context">Контекст EF</param>
        public EntityRepository(Context context) { _context = context; }

        /// <summary>
        /// Добавляет нового жителя в бд
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        public void Add(Resident resident)
        {
            if (resident == null || resident.ResidentParams == null) { return; }
            _context.Set<Resident>().Add(resident);
            _context.SaveChanges();
        }

        /// <summary>
        /// Возвращает жителя по его Id
        /// </summary>
        /// <param name="id">Id жителя</param>
        /// <returns>Объект Resident или null</returns>
        public Resident ReadById(int id)
        {
            return _context.Set<Resident>().Find(id);
        }

        /// <summary>
        /// Возвращает список всех жителей из бд
        /// </summary>
        /// <returns>Коллекция объектов Resident</returns>
        public IEnumerable<Resident> ReadAll()
        {
            return _context.Set<Resident>().ToList();
        }

        /// <summary>
        /// Обновляет данные существующего жителя в бд
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        public void Update(Resident resident)
        {
            Resident temp = _context.Set<Resident>().FirstOrDefault(r => r.Id == resident.Id);
            if (temp == null) { return; }
            ResidentFieldCopier.CopyFields(resident, temp);
            _context.SaveChanges();
        }

        /// <summary>
        /// Массово обновляет данные жителей в бд
        /// </summary>
        /// <param name="residents">Список жителей</param>
        public void UpdateAll(List<Resident> residents)
        {
            int[] ids = residents.Select(r => r.Id).ToArray();
            Dictionary<int, Resident> tempResidents = _context.Set<Resident>().Where(r => ids.Contains(r.Id)).ToDictionary(r => r.Id);

            foreach (Resident resident in residents)
            {
                if (!tempResidents.TryGetValue(resident.Id, out Resident temp)) { continue; }
                if (temp.ResidentParams == null || resident.ResidentParams == null) { continue; }
                ResidentFieldCopier.CopyFields(resident, temp);
            }
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет жителя из бд
        /// </summary>
        /// <param name="resident">Объект жителя</param>
        public void Delete(Resident resident)
        {
            if (resident == null || resident.ResidentParams == null) { return; }
            _context.Set<Resident>().Remove(resident);
            _context.SaveChanges();
        }
    }

    /// <summary>
    /// S: копирование полей с жителя на другог жителя (для обновления)
    /// </summary>
    public static class ResidentFieldCopier
    {
        public static void CopyFields(Resident from, Resident to)
        {
            if (from == null || to == null) { return; }
            if (from.ResidentParams == null || to.ResidentParams == null) { return; }

            to.ResidentParams.FirstName = from.ResidentParams.FirstName;
            to.ResidentParams.LastName = from.ResidentParams.LastName;
            to.ResidentParams.Patronymic = from.ResidentParams.Patronymic;
            to.ResidentParams.Age = from.ResidentParams.Age;
            to.ResidentParams.RoomNumber = from.ResidentParams.RoomNumber;
            to.ResidentParams.Balance = from.ResidentParams.Balance;
            to.ResidentParams.Health = from.ResidentParams.Health;
            to.ResidentParams.Warnings = from.ResidentParams.Warnings;
            to.ResidentParams.HealthPrescriptions = from.ResidentParams.HealthPrescriptions;
        }
    }
}
