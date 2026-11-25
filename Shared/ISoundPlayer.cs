using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    public interface ISoundPlayer
    {
        void Play(string soundPath);
        void PlaySync(string soundPath);
        void Stop();
    }
}
