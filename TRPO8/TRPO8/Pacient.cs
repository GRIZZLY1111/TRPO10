using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace TRPO8
{
    public class Pacient : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _lastName;
        private string _middleName;
        private DateTime _birthday = DateTime.Now;
        private string _phoneNumber;
        private ObservableCollection<AppointmentStories> _appointments = new ObservableCollection<AppointmentStories>();

        public int ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Age));
                    OnPropertyChanged(nameof(Adult));
                }
            }
        }

        public int Age
        {
            get
            {
                var today = DateTime.Now;
                var age = today.Year - Birthday.Year;
                if (Birthday.Date > today.AddYears(-age))
                    age--;
                return age;
            }
        }
        public string Adult => Age >= 18 ? "Совершеннолетний" : "Несовершеннолетний";

        public string DaysTheLastVisit
        {
            get
            {
                if(Appointments == null || Appointments.Count == 0)
                {
                    return "Первый прием в клинике";
                }
                var lastvist = Appointments.Max(a => a.Appointment);
                var days = (DateTime.Now - lastvist.Date).Days;
                return $"{days} д.";
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (_phoneNumber != value)
                {
                    _phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<AppointmentStories> Appointments
        {
            get => _appointments;
            set
            {
                if (_appointments != value)
                {
                    _appointments = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DaysTheLastVisit));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}

