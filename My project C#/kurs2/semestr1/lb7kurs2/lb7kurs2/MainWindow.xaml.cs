using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace lb7kurs2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly UserStorage userStorage=new UserStorage();
        public MainWindow()
        {
            InitializeComponent();
            
        }
        private void SetError(Control c) {
            c.BorderBrush = (Brush)Resources["ErrorBorderBrush"];
            c.Background = (Brush)Resources["ErrorBackgroundBrush"];
        }
        private void SetNorm(Control c)
        {
            c.BorderBrush = (Brush)Resources["DefaultBorderBrush"];
            c.Background = (Brush)Resources["InputBackgroundBrush"];
        }
        public bool ValidUserName() {
            string name = UserNametb.Text.Trim();

            if (string.IsNullOrEmpty(name)){
                SetError(UserNametb);
                MessageBox.Show("імя не можже бути пустим");
                return false;
            }
            if (!name.All(c => char.IsLetterOrDigit(c) || c == '_'))
            {
                SetError(UserNametb);
                MessageBox.Show("Ім'я може містити лише літери, цифри та символ _.");
                return false;
            }

            if (userStorage.Users.Any(u => u.UserName.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                SetError(UserNametb);
                MessageBox.Show("Таке ім'я вже зайняте.");
                return false;
            }
            SetNorm(UserNametb);
            return true;
        }

        public bool ValidUserEmail() {
            string email = Emailtb.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                SetError(Emailtb);
                MessageBox.Show("Email не може бути порожнім.");
                
                return false;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                SetError(Emailtb);
                MessageBox.Show("Некоректний формат email.");
                return false;
            }

            if (userStorage.Users.Any(u => u.UserEmail != null && u.UserEmail.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                SetError(Emailtb);
                MessageBox.Show("Користувач з таким email уже існує.");
                return false;
            }
            SetNorm(Emailtb);
            return true;
        }
        public bool ValidUserPassword()
        {
            string password = Passwordpb.Password;
            if (string.IsNullOrWhiteSpace(password))
            {
                SetError(Passwordpb);
                MessageBox.Show("Пароль не може бути порожнім.");
                return false;
            }
            if(password.Length<8)
            {
                SetError(Passwordpb);
                MessageBox.Show("Пароль повинен складатися з 8 і більше символів");
                return false;
            }
            if (password != ConfirbPasswordpb.Password)
            {
                SetError(ConfirbPasswordpb);
                MessageBox.Show("Паролі не збігаються.");
                return false;
            }
            SetNorm(Passwordpb);
            SetNorm(ConfirbPasswordpb);
            return true;
        }

        private void btSingUp_Click(object sender, RoutedEventArgs e)
        {
            bool nameOk = ValidUserName();
            bool emailOk = ValidUserEmail();
            bool passOk = ValidUserPassword();
            if (!nameOk || !emailOk || !passOk)
                return;
            var user = new User (UserNametb.Text.Trim(), Emailtb.Text.Trim(), Passwordpb.Password.Trim());
            userStorage.Users.Add(user);
            userStorage.Save();
            MessageBox.Show("регістрація пройшла успішно");
            new Login().Show();
            this.Close();
        }

        private void Text_Changed(object sender, TextChangedEventArgs e)
        {
            SetNorm((Control)sender);
        }

        private void Password_Changed(object sender, RoutedEventArgs e)
        {
            SetNorm((Control)sender);

            if (sender == Passwordpb)
                SetNorm(ConfirbPasswordpb);
        }
    }
}
