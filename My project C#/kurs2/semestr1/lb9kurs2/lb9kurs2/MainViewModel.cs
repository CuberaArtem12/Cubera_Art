using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using lb9kurs2.Service;
namespace lb9kurs2
{
    public class MainViewModel : INotifyPropertyChanged
    {
        StudentFileService studentFileService = new StudentFileService();
        private Student? _selectedStudent;
        public ObservableCollection<Student> Students { get; set; } = new();

        public Student? SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                if (_selectedStudent == value) return;
                _selectedStudent = value;
                NotifyPropertyChanged(nameof(SelectedStudent));
            }
        }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand RemoveCommand { get; }
        public MainViewModel()
        {
            Students = studentFileService.Load();
            AddCommand = new RelayCommand(AddStudent);
            EditCommand = new RelayCommand(EditStudent, CanModifyStudent);
            RemoveCommand = new RelayCommand(RemoveStudent, CanModifyStudent);
        }
        public void AddStudent(object? prameter)
        {
            var student = new Student();
            var vm = new RegistViewModel(student);
            var window = new RegisForm { DataContext = vm }; 
            if (window.ShowDialog() == true)
            {
                Students.Insert(0, student);
                SelectedStudent = student;
                studentFileService.Save(Students);
            }
        }
       
        public void EditStudent(object? prameter)
        {
            if (_selectedStudent is null) return;
            var Clonestudent = _selectedStudent.Clone();
            var vm = new RegistViewModel(Clonestudent);
            var window = new RegisForm { DataContext = vm };
            if (window.ShowDialog() == true)
            {
                _selectedStudent.CopyFrom(Clonestudent);
                studentFileService.Save(Students);
            }
        }
        public void RemoveStudent(object? prameter)
        {
            if (_selectedStudent == null) return;
            var IsRemove = MessageBox.Show("Ви впевнені, що хочете видалити " + _selectedStudent.SurName + " " + _selectedStudent.Name + "?",
                "Видалення", MessageBoxButton.YesNo);
            if (IsRemove == MessageBoxResult.Yes)
            {
                Students.Remove(_selectedStudent);
                studentFileService.Save(Students);
                SelectedStudent = null;

            }
        }
        public bool CanModifyStudent(object? parameter) => SelectedStudent != null;
        public event PropertyChangedEventHandler? PropertyChanged;
        private void NotifyPropertyChanged(string info)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(info));
        }

    }
}
