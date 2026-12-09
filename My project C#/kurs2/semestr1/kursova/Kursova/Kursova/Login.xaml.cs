using Kursova.interfaces;
using Kursova.Model;
using Kursova.Service;
using Kursova.enums;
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
        private readonly IMessageService messageService;
      
        public Login()
        {
            InitializeComponent();
            messageService = new MessageService();
            FileService <User> fileService = new FileService<User>("UsersData.json");
            LogService logService = new LogService();
            var viewModel = new LoginViewModel(fileService, messageService, logService);
            DataContext = viewModel;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var vm = (LoginViewModel)DataContext;
            var error = vm.Validate(PasswordInput.Password);

            if (!string.IsNullOrEmpty(error))
            {
                messageService.Message(error, "Помилка входу", MessageMode.OKMode);
                return;
            }
            MainWindow window = new MainWindow(vm.LoginUser);
            window.Show();
            this.Close();
        }
        
    }
}