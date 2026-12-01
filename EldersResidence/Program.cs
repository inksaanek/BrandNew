using BusinessLogical;
using Ninject;
using System;
using System.Windows.Forms;
using Model;
using Shared;

namespace EldersResidence
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}