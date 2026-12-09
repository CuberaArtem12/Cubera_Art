using Kursova.interfaces;
using Kursova.Model;
using Kursova.Service;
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

namespace Kursova
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ILogService logService;
        public readonly User CurUser;
        public MainWindow(User user)
        {
            InitializeComponent();
            logService = new LogService();
            CurUser = user;
            MainFrame.Navigate(new Page_Catalog(CurUser));
        }
        private void Go_Catalog(object sender, RoutedEventArgs e) => MainFrame.Navigate(new Page_Catalog(CurUser));
        private void Go_UserInfo(object sender, RoutedEventArgs e) => MainFrame.Navigate(new UserInfo(CurUser));
        private void Go_Reference(object sender, RoutedEventArgs e) => MainFrame.Navigate(new Reference_Page());
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            logService.Log($"#{CurUser.BadgeId} | {CurUser.Login}", "Вийшов із системи");
            login.Show();
            this.Close();
        }

    
    }
}
