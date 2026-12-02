using BusinessLogical;
using EldersResidence;
using Model;
using Ninject;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presenter
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения (WinForms).
        /// </summary>
        [STAThread]

        static void Main()
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = ninjectKernel.Get<ILogic>();
            IModel<Resident> model = (IModel<Resident>)logic;

            Console.WriteLine("Выберите режим запуска:\n1 - Оконное приложение (WinForms)\n2 - Консольное приложение\nВаш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RunWinForms(logic);
                    break;
                case "2":
                    RunConsole(logic);
                    break;
                default: 
                    Console.WriteLine("Ошибка! введены неверные аргументы");
                    break;
            }
        }
        /// <summary>
        /// Запуск оконного приложения
        /// </summary>
        /// <param name="logic">Фасад бизнес логики</param>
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

            ResidentListPresenter residentsListPresenter = new ResidentListPresenter(residentsListForm, logic, residentForm, residentPresenter, redactionForm, redactionPresenter);

            MainFormPresenter mainPresenter = new MainFormPresenter(mainForm, logic, residentsListForm, residentsListPresenter, illnessForm, illnessPresenter, violatorsForm, violatorsPresenter, debtorsForm, debtorsPresenter);

            Application.Run(mainForm);
        }

        /// <summary>
        /// Запуск консольного приложения
        /// </summary>
        /// <param name="logic">Фасад бизнес логики</param>
        private static void RunConsole(ILogic logic)
        {
            EldersConsoleApp.ConsoleProgram.Run(logic);
        }
    }
}