using BusinessLogical;
using DataAccessLayer;
using Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace EldersConsoleApp
{
    internal class Program
    {
        static Logic _logic;

        /// <summary>
        /// Точка входа в консольное приложение.
        /// </summary>
        static void Main(string[] args)
        {
            Console.Title = "Дом престарелых (консоль)";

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

            _logic = new Logic(repository);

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
                if (choice == 0) { ResidentsMenu(); }
                else if (choice == 1) { IllnessSearch(); }
                else if (choice == 2) { ViolatorsSearch(); }
                else if (choice == 3) { DebtorsList(); }
                else if (choice == 4) { ChargeAll(); }
                else if (choice == 5) { return; }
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
                if (choice == 0) { ShowResidentsAndOpen(); }
                else if (choice == 1) { AddResident(); }
                else if (choice == 2) { return; }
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
                Resident r = _logic.Residents[i];
                lines.Add(r.LastName + " " + r.FirstName + " " + r.Patronymic
                          + " | возраст: " + r.Age
                          + " | комната: " + r.RoomNumber
                          + " | баланс: " + r.Balance
                          + " | здоровье: " + r.Health);
            }
            int choice = ShowMenu("Жильцы", lines);
            if (choice < 0) { return; }
            ResidentCard(_logic.Residents[choice]);
        }

        /// <summary>
        /// Карточка жителя.
        /// </summary>
        static void ResidentCard(Resident resident)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Житель:");
                Console.WriteLine();
                Console.WriteLine("Имя: " + resident.FirstName);
                Console.WriteLine("Фамилия: " + resident.LastName);
                Console.WriteLine("Отчество: " + resident.Patronymic);
                Console.WriteLine("Возраст: " + resident.Age);
                Console.WriteLine("Комната: " + resident.RoomNumber);
                Console.WriteLine("Баланс: " + resident.Balance);
                Console.WriteLine("Здоровье: " + resident.Health);
                Console.WriteLine("Предупреждений: " + resident.Warnings.Count + " / " + Resident.MAX_AMOUNT_OF_WARNINGS);
                Console.WriteLine("Болезней: " + resident.HealthPrescriptions.Count);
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
                if (choice == 0) { EditResident(resident); }
                else if (choice == 1) { AddWarning(resident); }
                else if (choice == 2) { DeleteWarning(resident); }
                else if (choice == 3) { AddIllness(resident); }
                else if (choice == 4) { DeleteIllness(resident); }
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
                else if (choice == 6) { return; }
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

            Resident resident = new Resident();
            resident.FirstName = firstName;
            resident.LastName = lastName;
            resident.Patronymic = patronymic;
            resident.Age = age;
            resident.RoomNumber = room;
            resident.Balance = balance;
            resident.Health = 100;
            resident.Warnings = new List<Warning>();
            resident.HealthPrescriptions = new List<HealthPrescription>();

            _logic.CreateResident(resident);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }

        /// <summary>
        /// Редактирует поля жителя.
        /// </summary>
        static void EditResident(Resident resident)
        {
            Console.Clear();
            Console.WriteLine("Редактирование жителя:");
            Console.WriteLine("(оставьте пустым, чтобы не менять)");
            Console.WriteLine();

            Console.Write("Имя [" + resident.FirstName + "]: ");
            string s = Console.ReadLine();
            if (s != "") { _logic.UpdateResidentParatemer("firstname", resident.Id, s); }

            Console.Write("Фамилия [" + resident.LastName + "]: ");
            s = Console.ReadLine();
            if (s != "") { _logic.UpdateResidentParatemer("lastname", resident.Id, s); }

            Console.Write("Отчество [" + resident.Patronymic + "]: ");
            s = Console.ReadLine();
            if (s != "") { _logic.UpdateResidentParatemer("patronymic", resident.Id, s); }

            Console.Write("Возраст [" + resident.Age + "]: ");
            s = Console.ReadLine();
            if (s != "")
            {
                uint age = uint.Parse(s);
                _logic.UpdateResidentParatemer("age", resident.Id, age);
            }

            Console.Write("Комната [" + resident.RoomNumber + "]: ");
            s = Console.ReadLine();
            if (s != "")
            {
                uint room = uint.Parse(s);
                _logic.UpdateResidentParatemer("roomnumber", resident.Id, room);
            }

            Console.Write("Баланс [" + resident.Balance + "]: ");
            s = Console.ReadLine();
            if (s != "")
            {
                int balance = int.Parse(s);
                _logic.UpdateResidentParatemer("balance", resident.Id, balance);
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
            if (types[choice] == "Дисциплинарные нарушения") { value = "DisciplinaryOffense*" + message; }
            else if (types[choice] == "Антисанитария") { value = "AntiSanitation*" + message; }

            _logic.UpdateResidentParatemer("warnings", resident.Id, value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }

        /// <summary>
        /// Удаляет предупреждение жителя.
        /// </summary>
        static void DeleteWarning(Resident resident)
        {
            if (resident.Warnings.Count == 0)
            {
                ShowMessage("У жителя нет предупреждений.");
                return;
            }
            List<string> items = new List<string>();
            for (int i = 0; i < resident.Warnings.Count; i++)
            {
                Warning warning = resident.Warnings[i];
                items.Add(warning.warningType.ToString() + ": " + warning.Message);
            }
            int choice = ShowMenu("Удалить предупреждение", items);
            if (choice < 0) { return; }

            Warning selected = resident.Warnings[choice];
            string value = selected.warningType.ToString() + "*" + selected.Message + "-1";
            _logic.UpdateResidentParatemer("warnings", resident.Id, value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }

        /// <summary>
        /// Добавляет болезнь.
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
            if (choice < 0) { return; }

            string treatment = AskString("Лечение: ");
            if (treatment == "") { return; }

            string value = illnesses[choice] + "*" + treatment;
            _logic.UpdateResidentParatemer("healthprescriptions", resident.Id, value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }

        /// <summary>
        /// Удаляет болезнь.
        /// </summary>
        static void DeleteIllness(Resident resident)
        {
            if (resident.HealthPrescriptions.Count == 0)
            {
                ShowMessage("У жителя нет болезней.");
                return;
            }
            List<string> items = new List<string>();
            for (int i = 0; i < resident.HealthPrescriptions.Count; i++)
            {
                items.Add(resident.HealthPrescriptions[i].Illness + ": " + resident.HealthPrescriptions[i].Treatment);
            }
            int choice = ShowMenu("Удалить болезнь", items);
            if (choice < 0) { return; }

            string illness = resident.HealthPrescriptions[choice].Illness;
            string value = illness + "*-1";
            _logic.UpdateResidentParatemer("healthprescriptions", resident.Id, value);
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }

        /// <summary>
        /// Поиск больных.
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
            if (choice < 0) { return; }

            List<Resident> sick = _logic.GetIllResidents(illnesses[choice]);
            if (sick.Count == 0)
            {
                ShowMessage("Больных с такой болезнью не найдено.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < sick.Count; i++)
            {
                Resident r = sick[i];
                lines.Add(r.LastName + " " + r.FirstName + " | комната: " + r.RoomNumber + " | здоровье: " + r.Health);
            }
            int selected = ShowMenu("Больные", lines);
            if (selected < 0) { return; }
            ResidentCard(sick[selected]);
        }

        /// <summary>
        /// Поиск нарушителей.
        /// </summary>
        static void ViolatorsSearch()
        {
            List<string> modes = new List<string>();
            modes.Add("Дисциплинарные нарушения");
            modes.Add("Антисанитария");
            modes.Add("7 и больше предупреждений");

            int mode = ShowMenu("Режим поиска", modes);
            if (mode < 0) { return; }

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
                Resident r = violators[i];
                lines.Add(r.LastName + " " + r.FirstName + " | комната: " + r.RoomNumber + " | предупреждений: " + r.Warnings.Count);
            }
            if (violators.Count > 0) { lines.Add("Выселить всех"); }

            int selected = ShowMenu("Нарушители", lines);
            if (selected < 0) { return; }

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
                Resident r = debtors[i];
                lines.Add(r.LastName + " " + r.FirstName + " | комната: " + r.RoomNumber + " | баланс: " + r.Balance);
            }
            if (debtors.Count > 0) { lines.Add("Выселить всех"); }

            int selected = ShowMenu("Должники", lines);
            if (selected < 0) { return; }

            if (selected == debtors.Count)
            {
                RemoveResidents(debtors);
                return;
            }
            ResidentCard(debtors[selected]);
        }

        /// <summary>
        /// Списывает аренду за день.
        /// </summary>
        static void ChargeAll()
        {
            _logic.ChargeDaily();
            ShowMessage(_logic.ExitMessage);
            _logic.ResetExitMessage();
        }

        /// <summary>
        /// Показывает меню (W/S + Enter + Esc).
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
                    if (cursor < 0) { cursor = items.Count - 1; }
                }
                else if (key.Key == ConsoleKey.S || key.Key == ConsoleKey.DownArrow)
                {
                    cursor = cursor + 1;
                    if (cursor >= items.Count) { cursor = 0; }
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
        /// Показывает сообщение.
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
        /// Запрашивает uint.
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
        /// Запрашивает int.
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
        /// Удаляет всех переданных жителей.
        /// </summary>
        static void RemoveResidents(List<Resident> residents)
        {
            foreach (Resident r in residents)
            {
                _logic.DeleteResident(r);
            }
            if (residents.Count > 0)
            {
                Console.WriteLine("Все выселены!");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Некого выселять!");
                Console.ReadLine();
            }
        }
    }
}