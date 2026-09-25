using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace EldersConsoleApp
{
    internal class Program
    {
        static Logic _logic = new Logic();
        /// <summary>
        /// Точка входа в консольное приложение.
        /// </summary>
        static void Main(string[] args)
        {
            Console.Title = "Дом престарелых (консоль)";

            MainMenu();
        }
        /// <summary>
        /// Главное меню приложения.
        /// </summary>
        static void MainMenu()
        {
            List<string> items = new List<string>();
            items.Add("Жильцы");
            items.Add("Больные");
            items.Add("Нарушители");
            items.Add("Должники");
            items.Add("Списать аренду за день");
            items.Add("Выход");
            while (true)
            {
                int choice = ShowMenu("Дом престарелых", items);
                if (choice == 0) 
                { 
                    ResidentsMenu(); 
                }
                else if (choice == 1) 
                { 
                    IllnessSearch(); 
                }
                else if (choice == 2) 
                { 
                    ViolatorsSearch(); 
                }
                else if (choice == 3) 
                { 
                    DebtorsList(); 
                }
                else if (choice == 4)
                { 
                    ChargeAll(); 
                }
                else if (choice == 5) 
                {
                    return; 
                }
            }
        }
        /// <summary>
        /// Меню раздела "Жильцы".
        /// </summary>
        static void ResidentsMenu()
        {
            List<string> items = new List<string>();
            items.Add("Показать всех");
            items.Add("Добавить жителя");
            items.Add("Назад");
            while (true)
            {
                int choice = ShowMenu("Жильцы", items);
                if (choice == 0) 
                { 
                    ShowResidentsAndOpen(); 
                }
                else if (choice == 1) 
                { 
                    AddResident(); 
                }
                else if (choice == 2) 
                { 
                    return; 
                }
            }
        }
        /// <summary>
        /// Показывает список жителей и открывает карточку выбранного.
        /// </summary>
        static void ShowResidentsAndOpen()
        {
            if (_logic.Residents.Count == 0)
            {
                ShowMessage("Список жителей пуст.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < _logic.Residents.Count; i++)
            {
                Resident resident = _logic.Residents[i];
                ResidentParams rp = resident.ResidentParams;
                lines.Add(rp.LastName + " " + rp.FirstName + " " + rp.Patronymic
                          + " | возраст: " + rp.Age
                          + " | комната: " + rp.RoomNumber
                          + " | баланс: " + rp.Balance
                          + " | здоровье: " + rp.Health);
            }
            int choice = ShowMenu("Жильцы", lines);
            if (choice < 0) 
            { 
                return; 
            }
            ResidentCard(_logic.Residents[choice]);
        }
        /// <summary>
        /// Карточка жителя: действия с конкретным жителем.
        /// </summary>
        static void ResidentCard(Resident resident)
        {
            while (true)
            {
                ResidentParams rp = resident.ResidentParams;
                Console.Clear();
                Console.WriteLine("Житель:");
                Console.WriteLine();
                Console.WriteLine("Имя: " + rp.FirstName);
                Console.WriteLine("Фамилия: " + rp.LastName);
                Console.WriteLine("Отчество: " + rp.Patronymic);
                Console.WriteLine("Возраст: " + rp.Age);
                Console.WriteLine("Комната: " + rp.RoomNumber);
                Console.WriteLine("Баланс: " + rp.Balance);
                Console.WriteLine("Здоровье: " + rp.Health);
                Console.WriteLine("Предупреждений: " + rp.Warnings.Count + " / " + ResidentParams.MAX_AMOUNT_OF_WARNINGS);
                Console.WriteLine("Болезней: " + rp.HealthPrescriptions.Count);
                Console.WriteLine();
                List<string> items = new List<string>();
                items.Add("Редактировать");
                items.Add("Добавить предупреждение");
                items.Add("Удалить предупреждение");
                items.Add("Добавить болезнь");
                items.Add("Удалить болезнь");
                items.Add("Удалить жителя");
                items.Add("Назад");
                int choice = ShowMenu("Действия", items);
                if (choice == 0) 
                { 
                    EditResident(resident); 
                }
                else if (choice == 1) 
                { 
                    AddWarning(resident); 
                }
                else if (choice == 2) 
                { 
                    DeleteWarning(resident); 
                }
                else if (choice == 3) 
                { 
                    AddIllness(resident); 
                }
                else if (choice == 4) 
                { 
                    DeleteIllness(resident); 
                }
                else if (choice == 5)
                {
                    if (Confirm("Удалить этого жителя?"))
                    {
                        _logic.DeleteResident(resident);
                        ShowMessage(_logic.ExitMessage);
                        _logic.ResetExitMessage();
                        return;
                    }
                }
                else if (choice == 6) 
                { 
                    return; 
                }
            }
        }
        /// <summary>
        /// Создаёт нового жителя.
        /// </summary>
        static void AddResident()
        {
            Console.Clear();
            Console.WriteLine("Добавление жителя:");
            Console.WriteLine();
            string firstName = AskString("Имя: ");
            string lastName = AskString("Фамилия: ");
            string patronymic = AskString("Отчество: ");
            uint age = AskUInt("Возраст (0-120): ", 120);
            uint room = AskUInt("Комната (0-9999): ", 9999);
            int balance = AskInt("Баланс: ");
            List<Warning> warnings = new List<Warning>();
            ResidentParams rp = new ResidentParams(firstName, lastName, patronymic, age, room, balance, 100, warnings);
            _logic.CreateResident(rp);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }
        /// <summary>
        /// Редактирует поля жителя.
        /// </summary>
        static void EditResident(Resident resident)
        {
            ResidentParams rp = resident.ResidentParams;
            int index = IndexOfResident(resident);
            Console.Clear();
            Console.WriteLine("Редактирование жителя:");
            Console.WriteLine("(оставьте пустым, чтобы не менять)");
            Console.WriteLine();
            Console.Write("Имя [" + rp.FirstName + "]: ");
            string s = Console.ReadLine();
            if (s != "") 
            { 
                _logic.UpdateResidentParatemer("firstname", index, s); 
            }
            Console.Write("Фамилия [" + rp.LastName + "]: ");
            s = Console.ReadLine();
            if (s != "") 
            { 
                _logic.UpdateResidentParatemer("lastname", index, s); 
            }
            Console.Write("Отчество [" + rp.Patronymic + "]: ");
            s = Console.ReadLine();
            if (s != "") 
            { 
                _logic.UpdateResidentParatemer("patronymic", index, s); 
            }
            Console.Write("Возраст [" + rp.Age + "]: ");
            s = Console.ReadLine();
            if (s != "")
            {
                uint age = uint.Parse(s);
                _logic.UpdateResidentParatemer("age", index, age);
            }
            Console.Write("Комната [" + rp.RoomNumber + "]: ");
            s = Console.ReadLine();
            if (s != "")
            {
                uint room = uint.Parse(s);
                _logic.UpdateResidentParatemer("roomnumber", index, room);
            }
            Console.Write("Баланс [" + rp.Balance + "]: ");
            s = Console.ReadLine();
            if (s != "")
            {
                int balance = int.Parse(s);
                _logic.UpdateResidentParatemer("balance", index, balance);
            }
            _logic.ResetExitMessage();
            ShowMessage("Изменения сохранены.");
        }
        /// <summary>
        /// Добавляет предупреждение жителю.
        /// </summary>
        static void AddWarning(Resident resident)
        {
            List<string> types = new List<string>();
            types.Add("Дисциплинарные нарушения");
            types.Add("Антисанитария");

            int choice = ShowMenu("Тип предупреждения", types);
            if (choice < 0) return;

            string message = AskString("Сообщение: ");
            if (message == "") return;

            string value = "";
            if (types[choice] == "Дисциплинарные нарушения") { value = "DisciplinaryOffense*" + message; } else if (types[choice] == "Антисанитария") { value = "AntiSanitation*" + message; }
                
            _logic.UpdateResidentParatemer("warnings", IndexOfResident(resident), value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }
        /// <summary>
        /// Удаляет предупреждение жителя по выбору.
        /// </summary>
        static void DeleteWarning(Resident resident)
        {
            if (resident.ResidentParams.Warnings.Count == 0)
            {
                ShowMessage("У жителя нет предупреждений.");
                return;
            }
            List<string> items = new List<string>();
            for (int i = 0; i < resident.ResidentParams.Warnings.Count; i++)
            {
                Warning warning = resident.ResidentParams.Warnings[i];
                items.Add(warning.warningType.ToString() + ": " + warning.Message);
            }
            int choice = ShowMenu("Удалить предупреждение", items);
            if (choice < 0) 
            { 
                return; 
            }
            Warning selected = resident.ResidentParams.Warnings[choice];
            string value = selected.warningType.ToString() + "*" + selected.Message + "-1";
            _logic.UpdateResidentParatemer("warnings", IndexOfResident(resident), value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }
        /// <summary>
        /// Добавляет жителю болезнь и лечение.
        /// </summary>
        static void AddIllness(Resident resident)
        {
            List<string> illnesses = new List<string>();
            illnesses.Add("Простуда");
            illnesses.Add("Грипп");
            illnesses.Add("Давление");
            illnesses.Add("Диабет");
            illnesses.Add("Артрит");
            illnesses.Add("Слабоумие");
            illnesses.Add("Аритмия");
            int choice = ShowMenu("Болезнь", illnesses);
            if (choice < 0) 
            { 
                return; 
            }
            string treatment = AskString("Лечение: ");
            if (treatment == "") 
            { 
                return; 
            }
            string value = illnesses[choice] + "*" + treatment;
            _logic.UpdateResidentParatemer("healthprescriptions", IndexOfResident(resident), value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }
        static void DeleteIllness(Resident resident)
        {
            if (resident.ResidentParams.HealthPrescriptions.Count == 0)
            {
                ShowMessage("У жителя нет болезней.");
                return;
            }
            List<string> items = new List<string>();
            foreach (KeyValuePair<string, string> pair in resident.ResidentParams.HealthPrescriptions)
            {
                items.Add(pair.Key + ": " + pair.Value);
            }
            int choice = ShowMenu("Удалить болезнь", items);
            if (choice < 0) 
            { 
                return; 
            }
            string illness = "";
            int i = 0;
            foreach (KeyValuePair<string, string> pair in resident.ResidentParams.HealthPrescriptions)
            {
                if (i == choice)
                {
                    illness = pair.Key;
                    break;
                }
                i++;
            }
            string value = illness + "*-1";
            _logic.UpdateResidentParatemer("healthprescriptions", IndexOfResident(resident), value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }
        /// <summary>
        /// Поиск больных по болезни.
        /// </summary>
        static void IllnessSearch()
        {
            List<string> illnesses = new List<string>();
            illnesses.Add("Простуда");
            illnesses.Add("Грипп");
            illnesses.Add("Давление");
            illnesses.Add("Диабет");
            illnesses.Add("Артрит");
            illnesses.Add("Слабоумие");
            illnesses.Add("Аритмия");
            int choice = ShowMenu("Болезнь", illnesses);
            if (choice < 0) 
            { 
                return; 
            }
            List<Resident> sick = _logic.GetIllResidents(illnesses[choice]);
            if (sick.Count == 0)
            {
                ShowMessage("Больных с такой болезнью не найдено.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < sick.Count; i++)
            {
                ResidentParams rp = sick[i].ResidentParams;
                lines.Add(rp.LastName + " " + rp.FirstName + " | комната: " + rp.RoomNumber + " | здоровье: " + rp.Health);
            }
            int selected = ShowMenu("Больные", lines);
            if (selected < 0) 
            { 
                return; 
            }
            ResidentCard(sick[selected]);
        }
        static void ViolatorsSearch()
        {
            List<string> modes = new List<string>();
            modes.Add("Дисциплинарные нарушения");
            modes.Add("Антисанитария");
            modes.Add("7 и больше предупреждений");
            int mode = ShowMenu("Режим поиска", modes);
            if (mode < 0) 
            { 
                return; 
            }
            List<Resident> violators;
            if (mode == 0)
            {
                violators = _logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense);
            }
            else if (mode == 1)
            {
                violators = _logic.GetRuleViolators(Warning.WarningType.AntiSanitation);
            }
            else
            {
                violators = _logic.GetRuleViolators();
            }
            if (violators.Count == 0)
            {
                ShowMessage("Нарушителей не найдено.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < violators.Count; i++)
            {
                ResidentParams rp = violators[i].ResidentParams;
                lines.Add(rp.LastName + " " + rp.FirstName + " | комната: " + rp.RoomNumber + " | предупреждений: " + rp.Warnings.Count);
            }
            if (violators.Count > 0) { lines.Add("Выселить всех"); }
            int selected = ShowMenu("Нарушители", lines);
            if (selected < 0) 
            { 
                return; 
            }
            if (selected == violators.Count)
            {
                RemoveResidents(violators);
                return;
            }
            ResidentCard(violators[selected]);
        }
        /// <summary>
        /// Список должников.
        /// </summary>
        static void DebtorsList()
        {
            List<Resident> debtors = _logic.GetDebtors();
            if (debtors.Count == 0)
            {
                ShowMessage("Должников нет.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < debtors.Count; i++)
            {
                ResidentParams rp = debtors[i].ResidentParams;
                lines.Add(rp.LastName + " " + rp.FirstName + " | комната: " + rp.RoomNumber + " | баланс: " + rp.Balance);
            }
            if (debtors.Count > 0) { lines.Add("Выселить всех"); }
            int selected = ShowMenu("Должники", lines);
            if (selected < 0) 
            { 
                return; 
            }
            else if (selected == debtors.Count)
            {
                RemoveResidents(debtors);
                return;
            }
            ResidentCard(debtors[selected]);
        }
        /// <summary>
        /// Списывает аренду за день у всех жителей.
        /// </summary>
        static void ChargeAll()
        {
            _logic.ChargeDaily();
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }
        /// <summary>
        /// Показывает меню и возвращает выбранный пункт.
        /// Управление: W/S — навигация, Enter — выбор, Esc — отмена.
        /// </summary>
        static int ShowMenu(string title, List<string> items)
        {
            int cursor = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine(title + ":");
                Console.WriteLine();

                for (int i = 0; i < items.Count; i++)
                {
                    if (i == cursor)
                    {
                        Console.WriteLine(">-> " + items[i]);
                    }
                    else
                    {
                        Console.WriteLine("  " + items[i]);
                    }
                }
                Console.WriteLine();
                Console.WriteLine("W/S - выбор, Enter - подтвердить, Esc - назад");
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.W || key.Key == ConsoleKey.UpArrow)
                {
                    cursor = cursor - 1;
                    if (cursor < 0) 
                    { 
                        cursor = items.Count - 1; 
                    }
                }
                else if (key.Key == ConsoleKey.S || key.Key == ConsoleKey.DownArrow)
                {
                    cursor = cursor + 1;
                    if (cursor >= items.Count) 
                    { 
                        cursor = 0; 
                    }
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    return cursor;
                }
                else if (key.Key == ConsoleKey.Escape)
                {
                    return -1;
                }
            }
        }

        /// <summary>
        /// Запрашивает подтверждение.
        /// </summary>
        static bool Confirm(string question)
        {
            List<string> items = new List<string>();
            items.Add("Да");
            items.Add("Нет");
            int choice = ShowMenu(question, items);
            return choice == 0;
        }
        /// <summary>
        /// Показывает сообщение и ждёт Enter.
        /// </summary>
        static void ShowMessage(string message)
        {
            Console.Clear();
            Console.WriteLine(message);
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
        /// <summary>
        /// Запрашивает строку.
        /// </summary>
        static string AskString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (s != null && s.Trim() != "")
                {
                    return s;
                }
                Console.WriteLine("Некорректный ввод");
            }
            
        }
        /// <summary>
        /// Запрашивает неотрицательное число.
        /// </summary>
        static uint AskUInt(string prompt, uint max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                uint value;
                if (uint.TryParse(s, out value) && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Некорректное число. Допустимо от 0 до " + max + ".");
            }
        }
        /// <summary>
        /// Запрашивает целое число (может быть отрицательным).
        /// </summary>
        static int AskInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (int.TryParse(s, out value))
                {
                    return value;
                }
                Console.WriteLine("Некорректное число.");
            }
        }
        /// <summary>
        /// Индекс жителя в общем списке Logic.
        /// </summary>
        static int IndexOfResident(Resident resident)
        {
            for (int i = 0; i < _logic.Residents.Count; i++)
            {
                if (_logic.Residents[i] == resident) 
                { 
                    return i; 
                }
            }
            return -1;
        }

        static void RemoveResidents(List<Resident> ruleViolators)
        {
            foreach (Resident ruleViolator in ruleViolators)
            {
                _logic.DeleteResident(ruleViolator);
            }
            if (ruleViolators.Count > 0)
            {
                Console.WriteLine("Все нарушители успешно выселены!");
            }
            else
            {
                Console.WriteLine("Нарушителей нет!"); 
            }
        }
    }
}