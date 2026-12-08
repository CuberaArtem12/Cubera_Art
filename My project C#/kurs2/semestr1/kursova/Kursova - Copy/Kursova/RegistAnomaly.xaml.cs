using Kursova.interfaces;
using Kursova.Model;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using Kursova.enums;
namespace Kursova
{
    /// <summary>
    /// Логика взаимодействия для AnomalyEditor.xaml
    /// </summary>
    public partial class RegistAnomaly : Window
    {
        private readonly IMessageService messageService;
        public RegistAnomaly(IMessageService _messageService)
        {
            InitializeComponent();
            DiscoveredPicker.DisplayDateEnd = DateTime.Today;
            DiscoveredPicker.DisplayDateStart = new DateTime(1834, 1, 1);
            messageService= _messageService;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

            var vm = (RegistAnomalyViewModel)DataContext;
            var error = vm.Validate();

            if (error != null)
            {
                messageService.Message(error, "Помилка", MessageMode.OKMode);
                return; 
            }

            DialogResult = true;
        }
    }
}
