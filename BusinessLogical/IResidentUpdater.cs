using Model;

namespace BusinessLogical
{
    /// <summary>
    /// O: интерфейс стратегии обновления параметра
    /// </summary>
    public interface IResidentUpdater
    {
        /// <summary>
        /// Обновляет параметр жителя и возвращает сообщение
        /// </summary>
        string Update(Resident resident, object value);
    }
}