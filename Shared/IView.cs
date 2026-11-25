using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Shared
{
    public interface IView<T> where T : class
    {
        event Action<IEnumerable<T>> AddDataEvent;
        event Action<int> DeleteDataEvent;
        void RedrawForm(IEnumerable<ResidentEventArgs> data);
        void CloseForm();
    }
}
