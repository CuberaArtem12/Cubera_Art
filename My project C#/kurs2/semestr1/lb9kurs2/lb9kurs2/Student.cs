using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb9kurs2
{
    public class Student : INotifyPropertyChanged
    {

        private string _surName;
        private string _name;
        private int _age;
        private string _gender;
        public Student() : this(string.Empty, string.Empty, 18, "Чоловіча")
        { 
        }
        public Student(string surName, string name, int age, string gender) {
            _surName = surName;
            _name = name;
            _age = age;
            _gender = gender;
        }
        public string SurName
        {
            get { return _surName; }
            set
            {
                if (_surName != value)
                {
                    _surName = value;
                    NotifyPropertyChanged(nameof(SurName));
                }
            }
        }
        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    NotifyPropertyChanged(nameof(Name));
                }
            }
        }
       
        public int Age
        {
            get { return _age; }
            set
            {
                if (_age != value)
                {
                    _age = value;
                    NotifyPropertyChanged(nameof(Age));
                }
            }
        }

        public string Gender
        {
            get { return _gender; }
            set
            {
                if (_gender != value)
                {
                    _gender = value;
                    NotifyPropertyChanged(nameof(Gender));
                }
            }
        }
        public Student Clone()
        {
            return new Student(SurName, Name, Age, Gender);
        }

        public void CopyFrom(Student other)
        {
            if (other is null) return;
            SurName = other.SurName;
            Name = other.Name;
            Age = other.Age;
            Gender = other.Gender;
        }
        public string ValidStudent()
        {
            if (string.IsNullOrWhiteSpace(SurName))
                return "Вкажіть прізвище студента.";

            if (SurName.Trim().Length < 2)
                return "Прізвище має містити щонайменше 2 символи.";

            if (string.IsNullOrWhiteSpace(Name))
                return "Вкажіть ім'я студента.";

            if (Name.Trim().Length < 2)
                return "Ім'я має містити щонайменше 2 символи.";

            if (Age < 16 || Age > 100)
                return "Вік має бути в межах від 16 до 100 років.";

            return string.Empty;
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void NotifyPropertyChanged(string info)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(info));
        }
       
    }
}
