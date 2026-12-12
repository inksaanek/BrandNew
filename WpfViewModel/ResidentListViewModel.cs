using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfViewModel
{
    public class ResidentListViewModel : BaseListViewModel
    {
        private readonly ILogic _logic;
        public ResidentListViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;
            LoadData();
        }
        protected override List<Resident> GetSourceData()
        {
            return _logic.Residents;
        }
    }
}
