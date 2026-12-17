using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows;

namespace WpfView
{
    /// <summary>
    /// Сервис воспроизведения аудиофайлов
    /// </summary>
    public class WpfSoundService : ISoundPlayer
    {
        private readonly string _relativeDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");
        private readonly SoundPlayer _soundPlayer;

        /// <summary>
        /// Конструктор сервиса воспроизведения аудиофайлов
        /// </summary>
        public WpfSoundService()
        {
            _relativeDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");
            _soundPlayer = new SoundPlayer();
        }

        public void PlaySync(string soundName)
        {
            _soundPlayer.SoundLocation = Path.Combine(_relativeDirectory, soundName);
            _soundPlayer.PlaySync();
        }
        public void Play(string soundName)
        {
            _soundPlayer.SoundLocation = Path.Combine(_relativeDirectory, soundName);
            _soundPlayer.Play();
        }
    }
}
