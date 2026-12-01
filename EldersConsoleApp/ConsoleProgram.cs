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
    /// Консольный интерфейс приложения
    /// </summary>
    public class ConsoleProgram
    {
        private readonly ILogic _logic;

        /// <summary>
        /// Создаёт консольный интерфейс.
        /// </summary>
        /// <param name="logic">Фасад бизнес-логики</param>
        public ConsoleProgram(ILogic logic)
        {
            _logic = logic;
        }

        /// <summary>
        /// Запуск консольного интерфейса.
        /// </summary>
        /// <param name="logic">Фасад бизнес-логики</param>
        public static void Run(ILogic logic)
        {
            ConsoleProgram program = new ConsoleProgram(logic);
            program.MainMenu();
        }

        /// <summary>
        /// Главное меню консольного приложения.
        /// </summary>
        private void MainMenu()
        {
            List<string> items = new List<string>
            {
                "Жильцы", "Больные", "Нарушители", "Должники", "Списать аренду за день", "Выход"
            };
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
        /// Меню работы с жильцами.
        /// </summary>
        private void ResidentsMenu()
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
        /// Показывает список жителей и открывает карточку выбранного.
        /// </summary>
        private void ShowResidentsAndOpen()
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
                lines.Add(rp.LastName + " " + rp.FirstName + " " + rp.Patronymic + " | возраст: " + rp.Age + " | комната: " + rp.RoomNumber + " | баланс: " + rp.Balance + " | здоровье: " + rp.Health);
            }
            int choice = ShowMenu("Жильцы", lines);
            if (choice < 0) { return; }
            ResidentCard(_logic.Residents[choice]);
        }

        /// <summary>
        /// Карточка жителя с действиями.
        /// </summary>
        /// <param name="resident">Житель</param>
        private void ResidentCard(Resident resident)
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
                List<string> items = new List<string>
                {
                    "Редактировать", "Добавить предупреждение", "Удалить предупреждение", "Добавить болезнь", "Удалить болезнь", "Удалить жителя", "Назад"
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
                        string msg = _logic.DeleteResident(resident);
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
        private void AddResident()
        {
            Console.Clear();
            Console.WriteLine("Добавление жителя:");
            Console.WriteLine();

            string firstName = AskString("Имя: ", 100);
            string lastName = AskString("Фамилия: ", 100);
            string patronymic = AskString("Отчество: ", 100);
            int age = AskInt("Возраст (0-120): ", 0, 120);
            int room = AskInt("Комната (1-9999): ", 1, 9999);
            int balance = AskInt("Баланс (-1 000 000 .. 1 000 000): ", -1000000, 1000000);

            List<Warning> warnings = new List<Warning>();
            ResidentParams rp = new ResidentParams(firstName, lastName, patronymic, age, room, balance, 100, warnings);

            string msg = _logic.CreateResident(rp);
            ShowMessage(msg);
        }

        /// <summary>
        /// Редактирование жителя.
        /// </summary>
        /// <param name="resident">Житель</param>
        private void EditResident(Resident resident)
        {
            int index = IndexOfResident(resident);
            if (index < 0) { ShowMessage("Житель не найден в списке."); return; }

            ResidentParams rp = resident.ResidentParams;
            Console.Clear();
            Console.WriteLine("Редактирование жителя:");
            Console.WriteLine("(оставьте пустым, чтобы не менять)");
            Console.WriteLine();

            Console.Write("Имя [" + rp.FirstName + "]: ");
            string s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                if (s.Length > 100) { ShowMessage("Имя не должно превышать 100 символов."); return; }
                _logic.UpdateResidentParameter("firstname", index, s.Trim());
            }
            Console.Write("Фамилия [" + rp.LastName + "]: ");
            s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                if (s.Length > 100) { ShowMessage("Фамилия не должна превышать 100 символов."); return; }
                _logic.UpdateResidentParameter("lastname", index, s.Trim());
            }
            Console.Write("Отчество [" + rp.Patronymic + "]: ");
            s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                if (s.Length > 100) { ShowMessage("Отчество не должно превышать 100 символов."); return; }
                _logic.UpdateResidentParameter("patronymic", index, s.Trim());
            }
            Console.Write("Возраст [" + rp.Age + "]: ");
            s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                int age;
                if (!int.TryParse(s, out age) || age < 0 || age > 120)
                {
                    ShowMessage("Возраст должен быть числом от 0 до 120.");
                    return;
                }
                _logic.UpdateResidentParameter("age", index, age);
            }
            Console.Write("Комната [" + rp.RoomNumber + "]: ");
            s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                int room;
                if (!int.TryParse(s, out room) || room < 1 || room > 9999)
                {
                    ShowMessage("Комната должна быть числом от 1 до 9999.");
                    return;
                }
                _logic.UpdateResidentParameter("roomnumber", index, room);
            }
            Console.Write("Баланс [" + rp.Balance + "]: ");
            s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                int balance;
                if (!int.TryParse(s, out balance))
                {
                    ShowMessage("Баланс должен быть целым числом.");
                    return;
                }
                _logic.UpdateResidentParameter("balance", index, balance);
            }
            ShowMessage("Изменения сохранены.");
        }

        /// <summary>
        /// Добавление предупреждения жителю.
        /// </summary>
        /// <param name="resident">Житель</param>
        private void AddWarning(Resident resident)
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
            string msg = _logic.UpdateResidentParameter("warnings", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Удаление предупреждения у жителя.
        /// </summary>
        /// <param name="resident">Житель</param>
        private void DeleteWarning(Resident resident)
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
            string msg = _logic.UpdateResidentParameter("warnings", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Добавление болезни жителю.
        /// </summary>
        /// <param name="resident">Житель</param>
        private void AddIllness(Resident resident)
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
            string msg = _logic.UpdateResidentParameter("healthprescriptions", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Удаление болезни у жителя.
        /// </summary>
        /// <param name="resident">Житель</param>
        private void DeleteIllness(Resident resident)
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
            string msg = _logic.UpdateResidentParameter("healthprescriptions", index, value);
            ShowMessage(msg);
        }

        /// <summary>
        /// Поиск больных по названию болезни.
        /// </summary>
        private void IllnessSearch()
        {
            List<string> illnesses = new List<string>
            {
                "Простуда", "Грипп", "Давление", "Диабет", "Артрит", "Слабоумие", "Аритмия"
            };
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
                ResidentParams rp = sick[i].ResidentParams;
                lines.Add(rp.LastName + " " + rp.FirstName + " | комната: " + rp.RoomNumber + " | здоровье: " + rp.Health);
            }
            int selected = ShowMenu("Больные", lines);
            if (selected < 0) { return; }
            ResidentCard(sick[selected]);
        }

        /// <summary>
        /// Поиск нарушителей по типу предупреждений или по количеству.
        /// </summary>
        private void ViolatorsSearch()
        {
            List<string> modes = new List<string>
            {
                "Дисциплинарные нарушения", "Антисанитария", "7 и больше предупреждений"
            };
            int mode = ShowMenu("Режим поиска", modes);
            if (mode < 0) { return; }
            List<Resident> violators;
            if (mode == 0) { violators = _logic.GetRuleViolators(Warning.WarningType.DisciplinaryOffense); }
            else if (mode == 1) { violators = _logic.GetRuleViolators(Warning.WarningType.AntiSanitation); }
            else { violators = _logic.GetRuleViolators(); }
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
        private void DebtorsList()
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
            lines.Add("Выселить всех");
            int selected = ShowMenu("Должники", lines);
            if (selected < 0) { return; }
            if (selected == debtors.Count) { RemoveResidents(debtors); return; }
            ResidentCard(debtors[selected]);
        }

        /// <summary>
        /// Списание аренды за день для всех жителей.
        /// </summary>
        private void ChargeAll()
        {
            if (_logic.Residents.Count == 0)
            {
                ShowMessage("Ошибка: жители отсутствуют.");
                return;
            }
            if (!Confirm("Списать " + _logic.MAX_COST_PER_DAY + " у всех жителей?")) { return; }
            string msg = _logic.ChargeDaily();
            ShowMessage(msg);
        }

        /// <summary>
        /// Массовое удаление жителей.
        /// </summary>
        /// <param name="residents">Список жителей</param>
        private void RemoveResidents(List<Resident> residents)
        {
            if (residents == null || residents.Count == 0)
            {
                ShowMessage("Список пуст.");
                return;
            }
            if (!Confirm("Удалить " + residents.Count + " жителей?")) { return; }
            foreach (Resident resident in residents)
            {
                _logic.DeleteResident(resident);
            }
            ShowMessage("Успешно удалено: " + residents.Count);
        }

        /// <summary>
        /// Отображает меню и возвращает индекс выбранного пункта или -1 при отмене.
        /// </summary>
        /// <param name="title">Заголовок меню</param>
        /// <param name="items">Пункты меню</param>
        /// <returns>Индекс выбранного пункта или -1</returns>
        private int ShowMenu(string title, List<string> items)
        {
            if (items == null || items.Count == 0) { return -1; }
            int cursor = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine(title + ":");
                Console.WriteLine();
                for (int i = 0; i < items.Count; i++)
                {
                    if (i == cursor) { Console.WriteLine(">-> " + items[i]); }
                    else { Console.WriteLine("  " + items[i]); }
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
                else if (key.Key == ConsoleKey.Enter) { return cursor; }
                else if (key.Key == ConsoleKey.Escape) { return -1; }
            }
        }

        /// <summary>
        /// Запрашивает подтверждение действия.
        /// </summary>
        /// <param name="question">Вопрос</param>
        /// <returns>true, если пользователь выбрал "Да"</returns>
        private bool Confirm(string question)
        {
            List<string> items = new List<string> { "Да", "Нет" };
            int choice = ShowMenu(question, items);
            return choice == 0;
        }

        /// <summary>
        /// Показывает сообщение и ждёт нажатия Enter.
        /// </summary>
        /// <param name="message">Сообщение</param>
        private void ShowMessage(string message)
        {
            Console.Clear();
            Console.WriteLine(message);
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        /// <summary>
        /// Запрашивает строку с проверкой длины.
        /// </summary>
        /// <param name="prompt">Подсказка</param>
        /// <param name="maxLength">Максимальная длина</param>
        /// <returns>Введённая строка</returns>
        private string AskString(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (s == null || s.Trim() == "")
                {
                    Console.WriteLine("Строка не может быть пустой.");
                    continue;
                }
                if (s.Length > maxLength)
                {
                    Console.WriteLine("Длина не должна превышать " + maxLength + " символов.");
                    continue;
                }
                return s.Trim();
            }
        }

        /// <summary>
        /// Запрашивает целое число в заданном диапазоне.
        /// </summary>
        /// <param name="prompt">Подсказка</param>
        /// <param name="min">Минимум</param>
        /// <param name="max">Максимум</param>
        /// <returns>Введённое число</returns>
        private int AskInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (int.TryParse(s, out value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Некорректное число. Допустимо от " + min + " до " + max + ".");
            }
        }

        /// <summary>
        /// Возвращает индекс жителя в списке.
        /// </summary>
        /// <param name="resident">Житель</param>
        /// <returns>Индекс или -1</returns>
        private int IndexOfResident(Resident resident)
        {
            List<Resident> residents = _logic.Residents;
            for (int i = 0; i < residents.Count; i++)
            {
                if (residents[i] == resident) { return i; }
            }
            return -1;
        }
    }
}
