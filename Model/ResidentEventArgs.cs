using System;
using System.ComponentModel;
namespace Model
{
    /// <summary>
    /// dto-объект с данными жителя, поддерживающий уведомление об изменении свойств (для WPF)
    /// </summary>
    public class ResidentEventArgs : EventArgs, INotifyPropertyChanged
    {
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _patronymic;
        private int _age;
        private int _roomNumber;
        private int _health;
        private int _balance;

        /// <summary>
        /// Уникальный Id сущности в бд
        /// </summary>
        public int Id { get { return _id; } set { _id = value; OnPropertyChanged(nameof(Id)); } }
        
        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName { get { return _firstName; } set { _firstName = value; OnPropertyChanged(nameof(FirstName)); } }
        
        /// <summary>
        /// Фамилия
        /// </summary>
        public string LastName { get { return _lastName; } set { _lastName = value; OnPropertyChanged(nameof(LastName)); } }
        
        /// <summary>
        /// Отчество
        /// </summary>
        public string Patronymic { get { return _patronymic; } set { _patronymic = value; OnPropertyChanged(nameof(Patronymic)); } }

        /// <summary>
        /// Возраст жителя
        /// </summary>
        public int Age { get { return _age; } set { _age = value; OnPropertyChanged(nameof(Age)); } }

        /// <summary>
        /// Номер комнаты
        /// </summary>
        public int RoomNumber { get { return _roomNumber; } set { _roomNumber = value; OnPropertyChanged(nameof(RoomNumber)); } }

        /// <summary>
        /// Здоровье
        /// </summary>
        public int Health { get { return _health; } set { _health = value; OnPropertyChanged(nameof(Health)); } }
        
        /// <summary>
        /// Баланс
        /// </summary>
        public int Balance { get { return _balance; } set { _balance = value; OnPropertyChanged(nameof(Balance)); } }

        /// <summary>
        /// Событие изменения свойства
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Вызов события изменения свойства
        /// </summary>
        /// <param name="propertyName"></param>
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}