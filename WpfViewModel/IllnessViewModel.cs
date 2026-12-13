using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfViewModel
{
    public class IllnessViewModel : BaseListViewModel
    {
        public List<string> AvailableIllnesses { get; }

        private readonly ILogic _logic;
        private IShowMessage _messageService;

        private string _selectedIllness;

        public ICommand Find { get; }
        public ICommand Back { get; }
        public string SelectedIllness { get { return _selectedIllness; } set { _selectedIllness = value; OnPropertyChanged(nameof(SelectedIllness)); } }
        public IllnessViewModel(ILogic logic, ViewModelManager viewModelManager) : base(viewModelManager) 
        {
            _logic = logic;
            _messageService = _viewModelManager.MessageService;
            AvailableIllnesses = Dictionaries.Illnesses;

            Find = new RelayCommand(OnFind);
            Back = new RelayCommand(OnBack);

            if (AvailableIllnesses.Count > 0)
            {
                SelectedIllness = AvailableIllnesses[0];
            }

            LoadData();
        }

        private void OnFind()
        {
            if (string.IsNullOrEmpty(SelectedIllness))
            {
                _messageService.ShowMessage("Выберите болезнь");
                return;
            }

            LoadData();

            if (Items.Count == 0)
            {
                _messageService.ShowMessage("Больных с такой болезнью не найдено");
            }
        }
        private void OnBack() { _viewModelManager.CloseViewModel(this); }

        protected override List<Resident> GetSourceData()
        {
            if (string.IsNullOrEmpty(SelectedIllness)) return new List<Resident>();
            return _logic.GetIllResidents(SelectedIllness);
        }
    }
}
