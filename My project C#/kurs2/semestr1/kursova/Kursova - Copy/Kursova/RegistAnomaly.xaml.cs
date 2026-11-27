using Kursova.Model;
using Microsoft.Win32;
using System.IO;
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
    /// Логика взаимодействия для AnomalyEditor.xaml
    /// </summary>
    public partial class RegistAnomaly : Window
    {
        public RegistAnomaly()
        {
            InitializeComponent();
            DiscoveredPicker.DisplayDateEnd = DateTime.Today;
            DiscoveredPicker.DisplayDateStart = new DateTime(1834, 1, 1);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

            var vm = (RegistAnomalyViewModel)DataContext;
            var error = vm.Validate();

            if (error != null)
            {
                MessageBox.Show(error, "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return; 
            }

            DialogResult = true;
        }
    }
}
