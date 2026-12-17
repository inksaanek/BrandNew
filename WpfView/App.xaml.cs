using BusinessLogical;
using Ninject;
using Shared;
using System;
using System.Windows;
using WpfViewModel;

namespace WpfView
{
    /// <summary>
    /// Точка входа в приложение
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Объединение фасадов бизнес-логики
        /// </summary>
        public static ILogic ExternalLogic { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ILogic logic = ExternalLogic;
            if (logic == null)
            {
                IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
                logic = ninjectKernel.Get<ILogic>();
            }

            IShowMessage messageService = new WpfMessageService();
            IDialog dialogService = new WpfDialogService();
            ISoundPlayer soundService = new WpfSoundService();

            ViewModelManager viewModelManager = new ViewModelManager(logic, messageService, dialogService, soundService);

            ViewManager viewManager = new ViewManager();
            viewManager.Subscribe(viewModelManager);
            viewManager.Start(viewModelManager);
        }
    }
}