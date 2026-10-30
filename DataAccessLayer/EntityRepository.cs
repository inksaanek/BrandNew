using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class EntityRepository : IRepository<Resident>
    {
        private readonly Context _context;

        public EntityRepository(Context context) { _context = context; }

        public void Add(Resident resident)
        {
            _context.Set<Resident>().Add(resident);
            _context.SaveChanges();
        }

        public Resident ReadById(int id)
        {
            return _context.Set<Resident>().Find(id);
        }

        public IEnumerable<Resident> ReadAll()
        {
            return _context.Set<Resident>().ToList();
        }

        public void Update(Resident resident)
        {
            Resident temp = _context.Set<Resident>().FirstOrDefault(r => r.Id == resident.Id);
            if (temp == null) { return; }
            ResidentFieldCopier.CopyFields(resident, temp);
            _context.SaveChanges();
        }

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

        public void Delete(Resident resident)
        {
            _context.Set<Resident>().Remove(resident);
            _context.SaveChanges();
        }

        public void Dispose() { }
    }

    /// <summary>
    /// SRP: копирование полей Resident → Resident (для обновления).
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
