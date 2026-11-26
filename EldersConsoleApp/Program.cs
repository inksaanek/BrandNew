using BusinessLogical;
using Model;
using Ninject;
using System;
using System.Collections.Generic;
using Shared;

namespace EldersConsoleApp
{
    internal class Program
    {
        private static Logic _logicInstance;
        public static ILogic GetLogic() => _logicInstance;

        public static Action<string> Write { get; private set; }
        public static Action<string> WriteLine { get; private set; }
        public static Func<string> ReadLine { get; private set; }
        public static Action Clear { get; private set; }
        public static Func<ConsoleKey> ReadKey { get; private set; }

        static void Main(string[] args)
        {
            // Инициализация делегатов (Console вызывается ТОЛЬКО ЗДЕСЬ)
            Write = Console.Write;
            WriteLine = Console.WriteLine;
            ReadLine = Console.ReadLine;
            Clear = Console.Clear;
            ReadKey = () => Console.ReadKey(true).Key;

            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            _logicInstance = ninjectKernel.Get<Logic>();

            ConsoleLogic.Initialize(Write, WriteLine, ReadLine, Clear, ReadKey);

            // Передаем ReadKey и в ConsoleMainView!
            ConsoleMainView view = new ConsoleMainView(Write, WriteLine, ReadLine, Clear, ReadKey);
            ConsolePresenter presenter = new ConsolePresenter(view, _logicInstance, _logicInstance);

            view.Start();
        }
    }
}