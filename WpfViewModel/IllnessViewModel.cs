using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfViewModel
{
    public class IllnessViewModel : BaseListViewModel
    {
        private readonly ILogic _logic;

        private string _selectedIllness;
        public string SelectedIllness { get { return _selectedIllness; } set { _selectedIllness = value; OnPropertyChanged(nameof(SelectedIllness)); } }
        public IllnessViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager) 
        {
            _logic = logic;
            LoadData();
        }
        protected override List<Resident> GetSourceData()
        {
            return _logic.GetIllResidents(_selectedIllness);
        }
    }
}
