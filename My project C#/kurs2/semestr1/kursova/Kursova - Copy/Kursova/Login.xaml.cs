using Kursova.Model;
using Kursova.Service;
using Kursova.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Kursova
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
            FileService <User> fileService = new FileService<User>("UsersData.json");
            var viewModel = new LoginViewModel(fileService);
            DataContext = viewModel;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var vm = (LoginViewModel)DataContext;
            var error = vm.Validate(PasswordInput.Password);

            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show(error, "Помилка входу",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MainWindow window = new MainWindow(vm.LoginUser);
            window.Show();
            this.Close();
        }
        
    }
}