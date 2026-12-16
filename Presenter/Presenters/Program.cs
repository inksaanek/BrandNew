using BusinessLogical;
using EldersConsoleApp;
using EldersResidence;
using Model;
using Ninject;
using Shared;
using System;
using System.Windows.Forms;
using WpfView;
using WpfViewModel;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = ninjectKernel.Get<ILogic>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Выберите режим запуска:");
                Console.WriteLine("1 - Оконное приложение (WinForms)");
                Console.WriteLine("2 - Консольное приложение");
                Console.WriteLine("3 - WPF приложение");
                Console.WriteLine("0 - Выход из программы");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunWinForms(logic);
                        break;
                    case "2":
                        RunConsole(logic);
                        break;
                    case "3":
                        RunWpf(logic);
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Ошибка! Неверный ввод. Нажмите Enter для повтора...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private static void RunWinForms(ILogic logic)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MainForm mainForm = new MainForm();
            ResidentsList residentsListForm = new ResidentsList();
            ResidentForm residentForm = new ResidentForm();
            ResidentRedactionForm redactionForm = new ResidentRedactionForm();
            DebtorsForm debtorsForm = new DebtorsForm();
            ViolatorsForm violatorsForm = new ViolatorsForm();
            IllnessForm illnessForm = new IllnessForm();

            ResidentRedactionFormPresenter redactionPresenter = new ResidentRedactionFormPresenter(redactionForm, logic);
            ResidentFormPresenter residentPresenter = new ResidentFormPresenter(residentForm, logic, redactionForm);
            IllnessFormPresenter illnessPresenter = new IllnessFormPresenter(illnessForm, logic);
            DebtorsFormPresenter debtorsPresenter = new DebtorsFormPresenter(debtorsForm, logic);
            ViolatorsFormPresenter violatorsPresenter = new ViolatorsFormPresenter(violatorsForm, logic);

            ResidentListPresenter residentsListPresenter = new ResidentListPresenter(
                residentsListForm, logic, residentForm, residentPresenter, redactionForm, redactionPresenter);

            MainFormPresenter mainPresenter = new MainFormPresenter(
                mainForm, logic,
                residentsListForm, residentsListPresenter,
                illnessForm, illnessPresenter,
                violatorsForm, violatorsPresenter,
                debtorsForm, debtorsPresenter);

            Application.Run(mainForm);
        }

        private static void RunConsole(ILogic logic)
        {
            ConsoleProgram.Run(logic);
        }

        /// <summary>
        /// Запуск WPF-приложения (MVVM)
        /// </summary>
        private static void RunWpf(ILogic logic)
        {
            var app = new System.Windows.Application();

            IShowMessage messageService = new WpfView.WpfMessageService();
            IDialog dialogService = new WpfView.WpfDialogService();
            ISoundPlayer soundService = new WpfView.WpfSoundService();

            var vmManager = new WpfViewModel.ViewModelManager(logic, messageService, dialogService, soundService);
            var viewManager = new WpfView.ViewManager();
            viewManager.Start(vmManager);

            app.Run(); 
        }
    }
}