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
    /// Логика взаимодействия для Gmail.xaml
    /// </summary>
    public partial class Gmail : Window
    {
        private readonly UserStorage userStorage = new UserStorage();
        public Gmail()
        {
            InitializeComponent();
        }

        private void Gmail_Click(object sender, RoutedEventArgs e)
        {
            var bt = (Button)sender;
            string gmail = bt.Tag.ToString();
            var user = userStorage.Users.FirstOrDefault(u => u.UserEmail.Equals(gmail, StringComparison.OrdinalIgnoreCase));
            MessageBox.Show($"Доброго дня {user.UserName}");
        }
    }
}
