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
            //return _context.Set<Resident>().FirstOrDefault(r => r.Id == id);
            return _context.Set<Resident>().Find(id);
        }
        public IEnumerable<Resident> ReadAll()
        {
            return _context.Set<Resident>().ToList();
        }
        public void Update(Resident resident)
        {
            Resident temp = _context.Set<Resident>().Include("ResidentParams").FirstOrDefault(r => r.Id == resident.Id);
            if (temp == null) { return; }
            temp.ResidentParams.FirstName = resident.ResidentParams.FirstName;
            temp.ResidentParams.LastName = resident.ResidentParams.LastName;
            temp.ResidentParams.Patronymic = resident.ResidentParams.Patronymic;
            temp.ResidentParams.Age = resident.ResidentParams.Age;
            temp.ResidentParams.RoomNumber = resident.ResidentParams.RoomNumber;
            temp.ResidentParams.Balance = resident.ResidentParams.Balance;
            temp.ResidentParams.Health = resident.ResidentParams.Health;
            temp.ResidentParams.Warnings = resident.ResidentParams.Warnings;
            temp.ResidentParams.HealthPrescriptions = resident.ResidentParams.HealthPrescriptions;
            _context.SaveChanges();
        }
        public void UpdateAll(List<Resident> residents)
        {
            int[] ids = residents.Select(r => r.Id).ToArray();
            Dictionary<int, Resident> tempResidents = _context.Set<Resident>().Include("ResidentParams").Where(r => ids.Contains(r.Id)).ToDictionary(r => r.Id);

            foreach (Resident resident in residents)
            {
                if (!tempResidents.TryGetValue(resident.Id, out Resident temp)) { continue; }
                if (temp.ResidentParams == null || resident.ResidentParams == null) { continue; }
                temp.ResidentParams.FirstName = resident.ResidentParams.FirstName;
                temp.ResidentParams.LastName = resident.ResidentParams.LastName;
                temp.ResidentParams.Patronymic = resident.ResidentParams.Patronymic;
                temp.ResidentParams.Age = resident.ResidentParams.Age;
                temp.ResidentParams.RoomNumber = resident.ResidentParams.RoomNumber;
                temp.ResidentParams.Balance = resident.ResidentParams.Balance;
                temp.ResidentParams.Health = resident.ResidentParams.Health;
                temp.ResidentParams.Warnings = resident.ResidentParams.Warnings;
                temp.ResidentParams.HealthPrescriptions = resident.ResidentParams.HealthPrescriptions;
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
}
