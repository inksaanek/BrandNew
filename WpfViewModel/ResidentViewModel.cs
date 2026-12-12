using BusinessLogical;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Windows.Input;
using Shared;


namespace WpfViewModel
{
    public class ResidentViewModel : BaseViewModel
    {
        public ResidentEventArgs SelectedResidentEventArgs { get; set; }

        private readonly ILogic _logic;
        public ICommand Edit { get; }
        public ICommand Delete { get; }
        public ICommand Back { get; }

        public ResidentViewModel(ILogic logic, ViewModelManager viewModelManager, ResidentEventArgs residentEventArgs) : base(viewModelManager)
        {
            _logic = logic;
            SelectedResidentEventArgs = residentEventArgs;

            Edit = new RelayCommand(OnEdit);
            Delete = new RelayCommand(OnDelete);
            Back = new RelayCommand(OnBack);
        }

        private void OnEdit() { _viewModelManager.OpenResidentRedactionViewModel(SelectedResidentEventArgs); }
        private void OnDelete()
        {
            Resident residentToDelete = _logic.Residents.FirstOrDefault(r => r.Id == SelectedResidentEventArgs.Id);
            _logic.DeleteResident(residentToDelete);
        }
        private void OnBack() { _viewModelManager.CloseViewModel(this); }
    }
}
