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

namespace lb9kurs2
{
    /// <summary>
    /// Логика взаимодействия для RegisForm.xaml
    /// </summary>
    public partial class RegisForm : Window
    {
        public RegisForm()
        {
            InitializeComponent();

        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = (RegistViewModel)DataContext;
            string error = vm.CurStudent.ValidStudent();

            if (string.IsNullOrEmpty(error))
                DialogResult = true;
            else
                MessageBox.Show(error, "Помилка введення даних",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
