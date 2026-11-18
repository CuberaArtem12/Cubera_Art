using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lb7kurs2
{
    /// <summary>
    /// Логика взаимодействия для Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        private readonly UserStorage userStorage = new UserStorage();
        public Login()
        {
            InitializeComponent();
        }

        public void LoginUser() {
            if (string.IsNullOrEmpty(LogUsernametb.Text) || string.IsNullOrEmpty(LogPasswordpb.Password))
            {
                MessageBox.Show("Пароль або імя не можуть бути порожніми");
                return; 
            }
            var user = userStorage.Users.FirstOrDefault(u=>u.UserName.Equals(LogUsernametb.Text.Trim(),StringComparison.OrdinalIgnoreCase));
            if (user == null) {
                MessageBox.Show("Невірно задане імя або пароль");
                return;
            }
            if (user.Password != LogPasswordpb.Password) {
                MessageBox.Show("Невірно задане імя або пароль");
                return;
            }
            MessageBox.Show($"Доброго дня {user.UserName}");
        }

        private void btSignUp_Click(object sender, RoutedEventArgs e)
        {
            MainWindow regWindow = new MainWindow();
            regWindow.Show();
            this.Close();
        }

        private void btSignIn_Click(object sender, RoutedEventArgs e)
        {
            LoginUser();
        }

        private void btGoogle_Click(object sender, RoutedEventArgs e)
        {
            Gmail gmailwindow = new Gmail();
            gmailwindow.Show();
            this.Close();
        }
    }
}
