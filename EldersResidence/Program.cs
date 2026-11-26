using BusinessLogical;
using Ninject;
using System;
using System.Windows.Forms;
using Presenter;

namespace EldersResidence
{
    internal static class Program
    {

        static Logic _logic;

        /// <summary>
        /// Главная точка входа для приложения
        /// </summary>
        [STAThread]
        static void Main()
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            _logic = ninjectKernel.Get<Logic>();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form1 view = new Form1(_logic);

            Form1Presenter presenter = new Form1Presenter(view, _logic, _logic);
            Starter.StartForm(view);
        }
    }
}