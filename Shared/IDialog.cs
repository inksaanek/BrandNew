using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IDialog
    {
        bool Confirm(string message, string title);
    }
}
