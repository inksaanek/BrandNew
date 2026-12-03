using Model;
using System.Collections.Generic;

namespace BusinessLogical
{
    public interface IResidentService
    {
        /// <summary>
        /// Возвращает кэш жителей
        /// </summary>
        List<Resident> GetAll();

        /// <summary>
        /// Создаёт жителя и добавляет в кэш
        /// </summary>
        string Create(ResidentParams rp);

        /// <summary>
        /// Возвращает все параметры жителя одной строкой
        /// </summary>
        string Read(int index);

        /// <summary>
        /// Обновляет параметр жителя через стратегии и сохраняет в репозиторий
        /// </summary>
        string Update(string parameterName, int index, object value);

        /// <summary>
        /// Удаляет жителя из репозитория и кэша
        /// </summary>
        string Delete(Resident resident);

        /// <summary>
        /// Возвращает индекс жителя в кэше
        /// </summary>
        int IndexOf(Resident resident);

        /// <summary>
        /// Сохраняет все изменения из кэша в базу данных (для массовых операций)
        /// </summary>
        void SaveAll();
    }
}