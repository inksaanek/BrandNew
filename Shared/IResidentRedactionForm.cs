using Model;
using Shared;
using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс для формы с редактированием сущности
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IResidentRedactionForm<T> : IShowMessage, IView<T> where T : class
    {
        /// <summary>
        /// Текущий житель, с которым работает форма (null, если создаётся новый)
        /// </summary>
        Resident Resident { get; }
        /// <summary>
        /// Введённое имя жителя
        /// </summary>
        string FirstName { get; }
        /// <summary>
        /// Введённая фамилия жителя
        /// </summary>
        string LastName { get; }
        /// <summary>
        /// Введённое отчество жителя
        /// </summary>
        string Patronymic { get; }
        /// <summary>
        /// Введённый возраст жителя
        /// </summary>
        int Age { get; }
        /// <summary>
        /// Введённый номер комнаты
        /// </summary>
        int RoomNumber { get; }
        /// <summary>
        /// Введённый баланс жителя
        /// </summary>
        int Balance { get; }
        /// <summary>
        /// Выбранная в списке болезнь
        /// </summary>
        string SelectedIllness { get; }
        /// <summary>
        /// Введённое лечение
        /// </summary>
        string TreatmentInput { get; }
        /// <summary>
        /// Выбранный тип предупреждения
        /// </summary>
        string SelectedWarningType { get; }
        /// <summary>
        /// Введённый текст предупреждения
        /// </summary>
        string WarningMessageInput { get; }
        /// <summary>
        /// Возвращает индекс выбранного предупреждения в списке
        /// </summary>
        /// <returns>Индекс выбранного предупреждения</returns>
        int GetSelectedWarningIndex();
        /// <summary>
        /// Возвращает индекс выбранной болезни в списке
        /// </summary>
        /// <returns>Индекс выбранной болезни</returns>
        int GetSelectedIllnessIndex();

        /// <summary>
        /// Форма загружена (для первичной инициализации)
        /// </summary>
        event EventHandler FormLoad;
        /// <summary>
        /// Нажата кнопка "Сохранить"
        /// </summary>
        event EventHandler SaveClicked;
        /// <summary>
        /// Нажата кнопка "Отмена"
        /// </summary>
        event EventHandler CancelClicked;

        /// <summary>
        /// Нажата кнопка "Добавить болезнь"
        /// </summary>
        event EventHandler AddIllnessClicked;
        /// <summary>
        /// Нажата кнопка "Удалить болезнь"
        /// </summary>
        event EventHandler DeleteIllnessClicked;

        /// <summary>
        /// Нажата кнопка "Добавить предупреждение"
        /// </summary>
        event EventHandler AddWarningClicked;
        /// <summary>
        /// Нажата кнопка "Удалить предупреждение"
        /// </summary>
        event EventHandler DeleteWarningClicked;

        /// <summary>
        /// Отображает список предупреждений в интерфейсе
        /// </summary>
        /// <param name="warnings">Список строк для отображения</param>
        void DisplayWarnings(IEnumerable<string> warnings);
        /// <summary>
        /// Отображает список болезней в интерфейсе
        /// </summary>
        /// <param name="illnesses">Список строк для отображения</param>
        void DisplayIllnesses(IEnumerable<string> illnesses);
        /// <summary>
        /// Отображает текущее значение здоровья жителя
        /// </summary>
        /// <param name="health">Текущее значение здоровья</param>
        void DisplayHealth(int health);
        /// <summary>
        /// Очищает поле ввода предупреждения
        /// </summary>
        void ClearWarningInput();
        /// <summary>
        /// Очищает поле ввода лечения
        /// </summary>
        void ClearIllnessInput();
    }
}
