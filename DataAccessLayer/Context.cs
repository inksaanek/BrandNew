using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    public class Context : DbContext
    {
        public Context() : base(ConnectionStringProvider.Build()) { }
        public DbSet<Resident> residents { get; set; }
    }
}
