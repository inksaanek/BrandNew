using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldersConsoleApp
{
    /// <summary>
    /// Содержит логику работы консольного меню.
    /// </summary>
    public static class ConsoleLogic
    {
        private static ILogic Logic => Program.GetLogic();

        // Делегаты для ввода-вывода, которые инициализируются в Main
        private static Action<string> _write;
        private static Action<string> _writeLine;
        private static Func<string> _readLine;
        private static Action _clear;
        private static Func<ConsoleKey> _readKey;

        /// <summary>
        /// Инициализация делегатов (вызывается из Main)
        /// </summary>
        public static void Initialize(Action<string> write, Action<string> writeLine, Func<string> readLine, Action clear, Func<ConsoleKey> readKey)
        {
            _write = write;
            _writeLine = writeLine;
            _readLine = readLine;
            _clear = clear;
            _readKey = readKey;
        }

        /// <summary>
        /// Меню управления жильцами.
        /// </summary>
        public static void ResidentsMenu()
        {
            List<string> items = new List<string> { "Показать всех", "Добавить жителя", "Назад" };
            while (true)
            {
                int choice = ShowMenu("Жильцы", items);
                if (choice == 0) { ShowResidentsAndOpen(); }
                else if (choice == 1) { AddResident(); }
                else if (choice == 2) { return; }
            }
        }

        /// <summary>
        /// Показывает список жителей и позволяет открыть карточку.
        /// </summary>
        public static void ShowResidentsAndOpen()
        {
            if (Logic.Residents.Count == 0)
            {
                ShowMessage("Список жителей пуст.");
                return;
            }

            List<string> lines = new List<string>();
            for (int i = 0; i < Logic.Residents.Count; i++)
            {
                Resident resident = Logic.Residents[i];
                ResidentParams rp = resident.ResidentParams;
                lines.Add(rp.LastName + " " + rp.FirstName + " " + rp.Patronymic
                          + " | возраст: " + rp.Age
                          + " | комната: " + rp.RoomNumber
                          + " | баланс: " + rp.Balance
                          + " | здоровье: " + rp.Health);
            }
            int choice = ShowMenu("Жильцы", lines);
            if (choice < 0) { return; }
            ResidentCard(Logic.Residents[choice]);
        }

        /// <summary>
        /// Карточка конкретного жителя с действиями.
        /// </summary>
        public static void ResidentCard(Resident resident)
        {
            while (true)
            {
                ResidentParams rp = resident.ResidentParams;
                _clear();
                _writeLine("Житель:");
                _writeLine("");
                _writeLine("Имя: " + rp.FirstName);
                _writeLine("Фамилия: " + rp.LastName);
                _writeLine("Отчество: " + rp.Patronymic);
                _writeLine("Возраст: " + rp.Age);
                _writeLine("Комната: " + rp.RoomNumber);
                _writeLine("Баланс: " + rp.Balance);
                _writeLine("Здоровье: " + rp.Health);
                _writeLine("Предупреждений: " + rp.Warnings.Count + " / " + ResidentParams.MAX_AMOUNT_OF_WARNINGS);
                _writeLine("Болезней: " + rp.HealthPrescriptions.Count);
                _writeLine("");

                List<string> items = new List<string>
                {
                    "Редактировать", "Добавить предупреждение", "Удалить предупреждение",
                    "Добавить болезнь", "Удалить болезнь", "Удалить жителя", "Назад"
                };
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
                        string msg = Logic.DeleteResident(resident);
                        ShowMessage(msg);
                        return;
                    }
                }
                else if (choice == 6) { return; }
            }
        }

        /// <summary>
        /// Добавление нового жителя.
        /// </summary>
        public static void AddResident()
        {
            _clear();
            _writeLine("Добавление жителя:");
            _writeLine("");

            string firstName = AskString("Имя: ", 100);
            string lastName = AskString("Фамилия: ", 100);
            string patronymic = AskString("Отчество: ", 100);
            int age = AskInt("Возраст (0-120): ", 0, 120);
            int room = AskInt("Комната (1-9999): ", 1, 9999);
            int balance = AskInt("Баланс (-1 000 000 .. 1 000 000): ", -1000000, 1000000);

            List<Warning> warnings = new List<Warning>();
            ResidentParams rp = new ResidentParams(firstName, lastName, patronymic, age, room, balance, 100, warnings);

            string msg = Logic.CreateResident(rp);
            ShowMessage(msg);
        }

        /// <summary>
        /// Редактирование существующего жителя.
        /// </summary>
        public static void EditResident(Resident resident)
        {
            int index = IndexOfResident(resident);
            if (index < 0) { ShowMessage("Житель не найден в списке."); return; }

            ResidentParams rp = resident.ResidentParams;
            _clear();
            _writeLine("Редактирование жителя:");
            _writeLine("(оставьте пустым, чтобы не менять)");
            _writeLine("");

            _write("Имя [" + rp.FirstName + "]: ");
            string s = _readLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                if (s.Length > 100) { ShowMessage("Имя не должно превышать 100 символов."); return; }
                Logic.UpdateResidentParatemer("firstname", index, s.Trim());
            }

            _write("Фамилия [" + rp.LastName + "]: ");
            s = _readLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                if (s.Length > 100) { ShowMessage("Фамилия не должна превышать 100 символов."); return; }
                Logic.UpdateResidentParatemer("lastname", index, s.Trim());
            }

            _write("Отчество [" + rp.Patronymic + "]: ");
            s = _readLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                if (s.Length > 100) { ShowMessage("Отчество не должно превышать 100 символов."); return; }
                Logic.UpdateResidentParatemer("patronymic", index, s.Trim());
            }

            _write("Возраст [" + rp.Age + "]: ");
            s = _readLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                int age;
                if (!int.TryParse(s, out age) || age < 0 || age > 120)
                {
                    ShowMessage("Возраст должен быть числом от 0 до 120.");
                    return;
                }
                Logic.UpdateResidentParatemer("age", index, age);
            }

            _write("Комната [" + rp.RoomNumber + "]: ");
            s = _readLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                int room;
                if (!int.TryParse(s, out room) || room < 1 || room > 9999)
                {
                    ShowMessage("Комната должна быть числом от 1 до 9999.");
                    return;
                }
                Logic.UpdateResidentParatemer("roomnumber", index, room);
            }

            _write("Баланс [" + rp.Balance + "]: ");
            s = _readLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                int balance;
                if (!int.TryParse(s, out balance))
                {
                    ShowMessage("Баланс должен быть целым числом.");
                    return;
                }
                Logic.UpdateResidentParatemer("balance", index, balance);
            }

            ShowMessage("Изменения сохранены.");
        }

        /// <summary>
        /// Добавление предупреждения жителю.
        /// </summary>
        public static void AddWarning(Resident resident)
        {
            if (resident.ResidentParams.Warnings.Count >= ResidentParams.MAX_AMOUNT_OF_WARNINGS)
            {
                ShowMessage("Достигнут лимит предупреждений (" + ResidentParams.MAX_AMOUNT_OF_WARNINGS + ").");
                return;
            }

            List<string> types = new List<string> { "Дисциплинарные нарушения", "Антисанитария" };
            Warning.WarningType[] typeValues =
            {
                Warning.WarningType.DisciplinaryOffense,
                Warning.WarningType.AntiSanitation
            };

            int choice = ShowMenu("Тип предупреждения", types);
            if (choice < 0) { return; }

            string message = AskString("Сообщение: ", 500);
            string value = typeValues[choice].ToString() + "*" + message;

            int index = IndexOfResident(resident);
            if (index < 0) { ShowMessage("Житель не найден в списке."); return; }

            string msg = Logic.UpdateResidentParatemer("warnings", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Удаление предупреждения у жителя.
        /// </summary>
        public static void DeleteWarning(Resident resident)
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
            if (choice < 0) { return; }

            Warning selected = resident.ResidentParams.Warnings[choice];
            string value = selected.warningType.ToString() + "*" + selected.Message + "-1";

            int index = IndexOfResident(resident);
            if (index < 0) { ShowMessage("Житель не найден в списке."); return; }

            string msg = Logic.UpdateResidentParatemer("warnings", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Добавление болезни жителю.
        /// </summary>
        public static void AddIllness(Resident resident)
        {
            List<string> illnesses = new List<string>
            {
                "Простуда", "Грипп", "Давление", "Диабет", "Артрит", "Слабоумие", "Аритмия"
            };
            int choice = ShowMenu("Болезнь", illnesses);
            if (choice < 0) { return; }

            if (resident.ResidentParams.HealthPrescriptions.ContainsKey(illnesses[choice]))
            {
                ShowMessage("У жителя уже есть эта болезнь.");
                return;
            }

            string treatment = AskString("Лечение: ", 500);
            string value = illnesses[choice] + "*" + treatment;

            int index = IndexOfResident(resident);
            if (index < 0) { ShowMessage("Житель не найден в списке."); return; }

            string msg = Logic.UpdateResidentParatemer("healthprescriptions", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Удаление болезни у жителя.
        /// </summary>
        public static void DeleteIllness(Resident resident)
        {
            if (resident.ResidentParams.HealthPrescriptions.Count == 0)
            {
                ShowMessage("У жителя нет болезней.");
                return;
            }

            List<string> keys = new List<string>(resident.ResidentParams.HealthPrescriptions.Keys);
            List<string> items = new List<string>();
            foreach (string key in keys)
            {
                items.Add(key + ": " + resident.ResidentParams.HealthPrescriptions[key]);
            }
            int choice = ShowMenu("Удалить болезнь", items);
            if (choice < 0) { return; }

            string illness = keys[choice];
            string value = illness + "*-1";

            int index = IndexOfResident(resident);
            if (index < 0) { ShowMessage("Житель не найден в списке."); return; }

            string msg = Logic.UpdateResidentParatemer("healthprescriptions", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Поиск больных по названию болезни.
        /// </summary>
        public static void IllnessSearch()
        {
            List<string> illnesses = new List<string>
            {
                "Простуда", "Грипп", "Давление", "Диабет", "Артрит", "Слабоумие", "Аритмия"
            };
            int choice = ShowMenu("Болезнь", illnesses);
            if (choice < 0) { return; }

            List<Resident> sick = Logic.GetIllResidents(illnesses[choice]);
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
            if (selected < 0) { return; }
            ResidentCard(sick[selected]);
        }

        /// <summary>
        /// Поиск нарушителей.
        /// </summary>
        public static void ViolatorsSearch()
        {
            List<string> modes = new List<string>
            {
                "Дисциплинарные нарушения", "Антисанитария", "7 и больше предупреждений"
            };
            int mode = ShowMenu("Режим поиска", modes);
            if (mode < 0) { return; }

            List<Resident> violators;
            if (mode == 0) { violators = Logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense); }
            else if (mode == 1) { violators = Logic.GetRuleViolators(Warning.WarningType.AntiSanitation); }
            else { violators = Logic.GetRuleViolators(); }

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
            lines.Add("Выселить всех");

            int selected = ShowMenu("Нарушители", lines);
            if (selected < 0) { return; }

            if (selected == violators.Count) { RemoveResidents(violators); return; }
            ResidentCard(violators[selected]);
        }

        /// <summary>
        /// Список должников.
        /// </summary>
        public static void DebtorsList()
        {
            List<Resident> debtors = Logic.GetDebtors();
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
            lines.Add("Выселить всех");

            int selected = ShowMenu("Должники", lines);
            if (selected < 0) { return; }
            if (selected == debtors.Count) { RemoveResidents(debtors); return; }
            ResidentCard(debtors[selected]);
        }

        /// <summary>
        /// Списание аренды за день у всех жителей.
        /// </summary>
        public static void ChargeAll()
        {
            if (Logic.Residents.Count == 0)
            {
                ShowMessage("Ошибка: жители отсутствуют.");
                return;
            }
            if (!Confirm("Списать " + Logic.MAX_COST_PER_DAY + " у всех жителей?")) { return; }

            string msg = Logic.ChargeDaily();
            ShowMessage(msg);
        }

        /// <summary>
        /// Массовое удаление жителей (для должников и нарушителей).
        /// </summary>
        public static void RemoveResidents(List<Resident> residents)
        {
            if (residents == null || residents.Count == 0)
            {
                ShowMessage("Список пуст.");
                return;
            }
            if (!Confirm("Удалить " + residents.Count + " жителей?")) { return; }

            foreach (Resident resident in residents)
            {
                Logic.DeleteResident(resident);
            }
            ShowMessage("Успешно удалено: " + residents.Count);
        }

        #region Вспомогательные методы

        /// <summary>
        /// Отображает интерактивное меню и возвращает выбранный индекс.
        /// </summary>
        public static int ShowMenu(string title, List<string> items)
        {
            if (items == null || items.Count == 0) { return -1; }

            int cursor = 0;
            while (true)
            {
                _clear();
                _writeLine(title + ":");
                _writeLine("");

                for (int i = 0; i < items.Count; i++)
                {
                    if (i == cursor) { _writeLine(">-> " + items[i]); }
                    else { _writeLine("  " + items[i]); }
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
                else if (key == ConsoleKey.Enter) { return cursor; }
                else if (key == ConsoleKey.Escape) { return -1; }
            }
        }

        /// <summary>
        /// Запрашивает подтверждение Да/Нет.
        /// </summary>
        public static bool Confirm(string question)
        {
            List<string> items = new List<string> { "Да", "Нет" };
            int choice = ShowMenu(question, items);
            return choice == 0;
        }

        /// <summary>
        /// Показывает сообщение и ждет нажатия Enter.
        /// </summary>
        public static void ShowMessage(string message)
        {
            _clear();
            _writeLine(message);
            _writeLine("");
            _writeLine("Нажмите Enter...");
            _readLine();
        }

        /// <summary>
        /// Запрашивает строку с валидацией.
        /// </summary>
        public static string AskString(string prompt, int maxLength)
        {
            while (true)
            {
                _write(prompt);
                string s = _readLine();
                if (s == null || s.Trim() == "")
                {
                    _writeLine("Строка не может быть пустой.");
                    continue;
                }
                if (s.Length > maxLength)
                {
                    _writeLine("Длина не должна превышать " + maxLength + " символов.");
                    continue;
                }
                return s.Trim();
            }
        }

        /// <summary>
        /// Запрашивает целое число с валидацией.
        /// </summary>
        public static int AskInt(string prompt, int min, int max)
        {
            while (true)
            {
                _write(prompt);
                string s = _readLine();
                int value;
                if (int.TryParse(s, out value) && value >= min && value <= max)
                {
                    return value;
                }
                _writeLine("Некорректное число. Допустимо от " + min + " до " + max + ".");
            }
        }

        /// <summary>
        /// Возвращает индекс жителя в общем списке.
        /// </summary>
        public static int IndexOfResident(Resident resident)
        {
            for (int i = 0; i < Logic.Residents.Count; i++)
            {
                if (Logic.Residents[i] == resident) { return i; }
            }
            return -1;
        }
        #endregion
    }
}