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
using Kursova.enums;

namespace Kursova
{
    /// <summary>
    /// Interaction logic for MessageWindow.xaml
    /// </summary>
    public partial class MessageWindow : Window
    {
        public MessageWindow(string line, string titlemes, MessageMode messageMode)
        {
            InitializeComponent();
            BodyText.Text = line;
            TitleText.Text= titlemes;
            if (messageMode == MessageMode.СonfirmMode) {
                ComfirmMode();
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
        private void Yes_Click(object sender, RoutedEventArgs e) {
            DialogResult = true;
        
        }
        public void ComfirmMode() {
            NoBtn.Visibility= Visibility.Visible;
            YesBtn.Visibility= Visibility.Visible;
            OkBtn.Visibility= Visibility.Collapsed;
            WarningImage.Visibility=Visibility.Collapsed;
            QuestionImage.Visibility=Visibility.Visible;
        }
        private void No_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;

        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }
    }
}
