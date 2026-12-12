using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfViewModel;
using BusinessLogical;
using System.Windows;

namespace WpfView
{
    public class ViewManager
    {
        private readonly ViewFactory _viewFactory;
        public ViewManager()
        {
            _viewFactory = new ViewFactory();
        }

        public void Start(ViewModelManager viewModelManager) 
        {
            viewModelManager.OnViewModelCreated += ShowView;
            viewModelManager.OnViewModelClosed += CloseView;
            viewModelManager.Start();
        }

        private void ShowView(BaseViewModel viewModel) 
        {
            Window window = _viewFactory.CreateView(viewModel);
            window.DataContext = viewModel;
            window.ShowDialog();
        }

        private void CloseView(BaseViewModel viewModel) 
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window.DataContext == viewModel) { window.Close(); }
            }
        }
    }
}
