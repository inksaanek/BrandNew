using System;
using System.ComponentModel;
namespace Model
{
    public class ResidentEventArgs : EventArgs, INotifyPropertyChanged
    {
        public int Id { get; set; } 
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public int Age { get; set; }
        public int RoomNumber { get; set; }
        public int Health { get; set; }
        public int Balance { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}