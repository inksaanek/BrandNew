using Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfViewModel
{
    public abstract class BaseListViewModel : BaseViewModel
    {
        public ObservableCollection<ResidentEventArgs> Items { get; set; }
        protected BaseListViewModel(ViewModelManager viewModelManager) : base(viewModelManager)
        {
            Items = new ObservableCollection<ResidentEventArgs>();
        }

        protected abstract List<Resident> GetSourceData();
        public void LoadData()
        {
            Items.Clear();
            List<Resident> source = GetSourceData();
            if (source == null) { return; }

            foreach (Resident res in source)
            {
                Items.Add(ResidentMapper.ResidentToDto(res));
            }
        }
    }
}
