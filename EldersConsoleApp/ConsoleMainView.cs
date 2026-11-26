using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldersConsoleApp
{
    public class ConsoleMainView : IForm1<Resident>
    {
        private readonly Action<string> _write;
        private readonly Action<string> _writeLine;
        private readonly Func<string> _readLine;
        private readonly Action _clear;
        private readonly Func<ConsoleKey> _readKey;

        public ConsoleMainView(Action<string> write, Action<string> writeLine, Func<string> readLine, Action clear, Func<ConsoleKey> readKey)
        {
            _write = write;
            _writeLine = writeLine;
            _readLine = readLine;
            _clear = clear;
            _readKey = readKey;
        }

        public event EventHandler FormLoad;
        public event EventHandler ExitClicked;
        public event EventHandler IllClicked;
        public event EventHandler ResidentsClicked;
        public event EventHandler ViolatorsClicked;
        public event EventHandler DebtorsClicked;
        public event EventHandler ChargeAllClicked;
        public event Action<IEnumerable<Resident>> AddDataEvent;
        public event Action<int> DeleteDataEvent;

        public void Start()
        {
            while (true)
            {
                List<string> items = new List<string>
                {
                    "Жильцы", "Больные", "Нарушители", "Должники", "Списать аренду за день", "Выход"
                };
                int choice = ShowMenu("Дом престарелых", items);
                if (choice == -1) continue;
                if (choice == 0) ResidentsClicked?.Invoke(this, EventArgs.Empty);
                else if (choice == 1) IllClicked?.Invoke(this, EventArgs.Empty);
                else if (choice == 2) ViolatorsClicked?.Invoke(this, EventArgs.Empty);
                else if (choice == 3) DebtorsClicked?.Invoke(this, EventArgs.Empty);
                else if (choice == 4) ChargeAllClicked?.Invoke(this, EventArgs.Empty);
                else if (choice == 5)
                {
                    ExitClicked?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }
        }

        /// <summary>
        /// Исправленный метод ShowMenu, который двигает курсор
        /// </summary>
        private int ShowMenu(string title, List<string> items)
        {
            if (items == null || items.Count == 0) return -1;

            int cursor = 0;
            while (true)
            {
                _clear();
                _writeLine(title + ":");
                _writeLine("");

                for (int i = 0; i < items.Count; i++)
                {
                    if (i == cursor) _writeLine(">-> " + items[i]);
                    else _writeLine("  " + items[i]);
                }
                _writeLine("");
                _writeLine("W/S - выбор, Enter - подтвердить, Esc - назад");
                ConsoleKey key = _readKey();
                if (key == ConsoleKey.W || key == ConsoleKey.UpArrow)
                {
                    cursor--;
                    if (cursor < 0) { cursor = items.Count - 1; }
                }
                else if (key == ConsoleKey.S || key == ConsoleKey.DownArrow)
                {
                    cursor++;
                    if (cursor >= items.Count) { cursor = 0; }
                }
                else if (key == ConsoleKey.Enter)
                {
                    return cursor;
                }
                else if (key == ConsoleKey.Escape)
                {
                    return -1;
                }
            }
        }

        public void RedrawForm(IEnumerable<ResidentEventArgs> data) { }
        public void CloseForm() { Environment.Exit(0); }
        public void ShowMessage(string message)
        {
            _clear();
            _writeLine(message);
            _writeLine("");
            _writeLine("Нажмите Enter...");
            _readLine();
        }
        public void Play(string soundName) { }
        public void PlaySync(string soundName) { }
        public void OpenResidentListForm() { }
        public void OpenIllnessForm() { }
        public void OpenViolatorsForm() { }
        public void OpenDebtorsForm() { }
    }
}