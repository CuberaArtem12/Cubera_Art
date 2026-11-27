using Kursova.interfaces;
using Kursova.Model;
using Kursova.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Kursova.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IFileService<User> fileService;
        public List<User> Users { get; private set; } = new List<User>();
        public User LoginUser { get; set; }
        public string? _loginhText;
        public string? LoginText
        {
            get => _loginhText;
            set
            {
                if (_loginhText == value) return;
                _loginhText = value;
                OnPropertyChanged(nameof(LoginText));

            }
        }
  
        public LoginViewModel(IFileService<User> fileService) {
            this.fileService = fileService;
            LoadDataAsync();
        }
        public string Validate(string PasswordText)
        {
            if (string.IsNullOrWhiteSpace(LoginText))
                return "Введіть логін";

            if (string.IsNullOrWhiteSpace(PasswordText))
                return "Введіть пароль";

            var user = Users.FirstOrDefault(u => u.Login == LoginText);

            if (user == null)
                return "Користувача з таким логіном не знайдено";

            if (user.Password != PasswordText)
                return "Неправильний пароль";
            LoginUser = user;
            return string.Empty;
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private async void LoadDataAsync()
        {
            try
            {
                Users = await fileService.LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження користувачів: {ex.Message}");
            }
        }
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
