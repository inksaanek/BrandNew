using BusinessLogical;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Ninject;
using Shared;
using WpfViewModel;

namespace WpfView
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = ninjectKernel.Get<ILogic>();

            IShowMessage messageService = new WpfMessageService();
            IDialog dialogService = new WpfDialogService();
            ISoundPlayer soundService = new WpfSoundService();

            ViewModelManager viewModelManager = new ViewModelManager(logic, messageService, dialogService, soundService);
            ViewManager viewManager = new ViewManager();
            viewManager.Start(viewModelManager);
        }
    }
}
