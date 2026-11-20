namespace Model
{
    /// <summary>
    /// Интерфейс, предоставляющий свойство Id
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>
        /// Уникальный Id сущности в бд
        /// </summary>
        int Id { get; set; }
    }
}
