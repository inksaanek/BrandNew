using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий на базе Entity Framework.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        /// <summary>
        /// Контекст базы данных.
        /// </summary>
        private Context _context;

        /// <summary>
        /// Создаёт репозиторий и открывает контекст.
        /// </summary>
        public EntityRepository()
        {
            _context = new Context();
        }

        /// <summary>
        /// Прочитать все записи.
        /// Для Resident — вместе с предупреждениями и лечениями.
        /// </summary>
        public IEnumerable<T> ReadAll()
        {
            // Для Resident — включаем связанные таблицы
            if (typeof(T) == typeof(Resident))
            {
                List<Resident> residents = _context.Residents
                    .Include(r => r.Warnings)
                    .Include(r => r.HealthPrescriptions)
                    .ToList();
                return residents as IEnumerable<T>;
            }
            return _context.Set<T>().ToList();
        }

        /// <summary>
        /// Добавить запись.
        /// </summary>
        public void Add(T obj)
        {
            _context.Set<T>().Add(obj);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удалить запись.
        /// </summary>
        public void Delete(T obj)
        {
            _context.Set<T>().Attach(obj);
            _context.Set<T>().Remove(obj);
            _context.SaveChanges();
        }

        /// <summary>
        /// Прочитать запись по идентификатору.
        /// Для Resident — вместе с предупреждениями и лечениями.
        /// </summary>
        public T ReadById(int Id)
        {
            if (typeof(T) == typeof(Resident))
            {
                Resident resident = _context.Residents
                    .Include(r => r.Warnings)
                    .Include(r => r.HealthPrescriptions)
                    .FirstOrDefault(r => r.Id == Id);
                return resident as T;
            }
            return _context.Set<T>().Find(Id);
        }

        /// <summary>
        /// Обновить запись.
        /// </summary>
        public void Update(T obj)
        {
            _context.Entry(obj).State = EntityState.Modified;
            _context.SaveChanges();
        }

        /// <summary>
        /// Освобождает ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }
    }
}
