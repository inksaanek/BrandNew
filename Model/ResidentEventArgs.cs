using System;
using System.ComponentModel;
namespace Model
{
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
        public int Id { get { return _id; } set { _id = value; OnPropertyChanged(nameof(Id)); } }
        public string FirstName { get { return _firstName; } set { _firstName = value; OnPropertyChanged(nameof(FirstName)); } }
        public string LastName { get { return _lastName; } set { _lastName = value; OnPropertyChanged(nameof(LastName)); } }
        public string Patronymic { get { return _patronymic; } set { _patronymic = value; OnPropertyChanged(nameof(Patronymic)); } }
        public int Age { get { return _age; } set { _age = value; OnPropertyChanged(nameof(Age)); } }
        public int RoomNumber { get { return _roomNumber; } set { _roomNumber = value; OnPropertyChanged(nameof(RoomNumber)); } }
        public int Health { get { return _health; } set { _health = value; OnPropertyChanged(nameof(Health)); } }
        public int Balance { get { return _balance; } set { _balance = value; OnPropertyChanged(nameof(Balance)); } }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}