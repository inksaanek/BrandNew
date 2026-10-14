using System;
using System.Configuration;
using System.Windows.Forms;
using BusinessLogical;
using DataAccessLayer;
using Model;

namespace EldersResidence
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Выбор репозитория из app.config
            string repoType = ConfigurationManager.AppSettings["RepositoryType"];
            IRepository<Resident> repository;
            if (repoType == "Dapper")
            {
                repository = new DapperRepository();
            }
            else
            {
                repository = new EntityRepository<Resident>();
            }

            Logic logic = new Logic(repository);
            Application.Run(new Form1(logic));
        }
    }
}