using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface IModel<T> where T : class
    {
        event Action<IEnumerable<T>> DataChanged;
        void Insert(T type);
        void Delete(int index);

    }
}
