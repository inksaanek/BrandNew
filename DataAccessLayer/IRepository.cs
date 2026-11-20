using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Обьединёный интерфейс репозитория, CRUD-операции
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T>, IBulkWriteRepository<T> where T : class, IDomainObject { }
}
