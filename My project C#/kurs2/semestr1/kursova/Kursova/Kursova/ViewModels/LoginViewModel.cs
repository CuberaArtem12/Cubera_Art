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
using Kursova.enums;

namespace Kursova.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IMessageService messageService;
        private readonly IFileService<User> fileService;
        private readonly ILogService logService;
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
  
        public LoginViewModel(IFileService<User> fileService, IMessageService _messageService, ILogService _logService) {
            this.fileService = fileService;
            messageService= _messageService;
            logService = _logService;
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
            {
                logService.Log($"#{user.BadgeId} | {user.Login}", "Невдала спроба входу: невірний пароль");
                return "Неправильний пароль";
            }
            logService.Log($"#{user.BadgeId} | {user.Login}", "Увійшов у систему");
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
                string error = $"Помилка завантаження користувачів: {ex.Message}";
                messageService.Message(error,"Помилка",MessageMode.OKMode);
              
            }
        }
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
