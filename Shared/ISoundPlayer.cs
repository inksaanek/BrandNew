using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Интерфейс для проигрывания аудиофаайлов
    /// </summary>
    public interface ISoundPlayer
    {
        /// <summary>
        /// Сыграть аудиофайл (асинхронно)
        /// </summary>
        /// <param name="soundName">Название аудиофайла</param>
        void Play(string soundName);
        /// <summary>
        /// Сыграть аудиофайл
        /// </summary>
        /// <param name="soundName">Название аудиофайла</param>
        void PlaySync(string soundName);
    }
}
