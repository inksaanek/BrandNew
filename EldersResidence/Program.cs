using BusinessLogical;
using Ninject;
using System;
using System.Windows.Forms;

namespace EldersResidence
{
    internal static class Program
    {

        static Logic _logic;


        /// <summary>
        /// Главная точка входа для приложения
        /// </summary>
        /// 
        [STAThread]
        static void Main()
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            _logic = ninjectKernel.Get<Logic>();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Form1(_logic));
        }
    }
}