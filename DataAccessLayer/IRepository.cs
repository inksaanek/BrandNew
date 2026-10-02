using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    internal interface IRepository<T> : IDisposable where T : class
    {
        void Add();
        void Delete();
        void ReadAll();
        void ReadById();
        void Update();
    }
}
