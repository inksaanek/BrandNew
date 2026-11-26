using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using EldersResidence;
using Model;
using BusinessLogical;
using Ninject;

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
            Logic logic = ninjectKernel.Get<Logic>();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Form1 view = new Form1();
            Form1Presenter presenter = new Form1Presenter(view, logic, logic);
            Application.Run(view);
        }
    }
}