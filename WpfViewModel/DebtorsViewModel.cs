using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogical;
using Model;

namespace WpfViewModel
{
    public class DebtorsViewModel : BaseListViewModel
    {
        private readonly ILogic _logic;
        public DebtorsViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager)
        {
            _logic = logic;
            LoadData();
        }
        protected override List<Resident> GetSourceData()
        {
            return _logic.GetDebtors();
        }
    }
}
