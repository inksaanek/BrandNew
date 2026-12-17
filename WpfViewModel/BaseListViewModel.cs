using Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfViewModel
{
    /// <summary>
    /// Абстрактная базовая модель представления, предполагающая отображение множества экземпляров сущности
    /// </summary>
    public abstract class BaseListViewModel : BaseViewModel
    {
        /// <summary>
        /// Коллекция dto-объектов
        /// </summary>
        public ObservableCollection<ResidentEventArgs> Items { get; set; }
        protected BaseListViewModel(ViewModelManager viewModelManager) : base(viewModelManager)
        {
            Items = new ObservableCollection<ResidentEventArgs>();
        }

        protected abstract List<Resident> GetSourceData();

        /// <summary>
        /// Обновляет коллекцию dto-объектов
        /// </summary>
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