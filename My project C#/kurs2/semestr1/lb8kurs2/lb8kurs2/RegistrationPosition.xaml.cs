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

namespace lb8kurs2
{
    /// <summary>
    /// Логика взаимодействия для RegistrationPosition.xaml
    /// </summary>
    public partial class RegistrationPosition : Window
    {
        public RegistrationPosition()
        {
            InitializeComponent();
        }

      
           
        
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Введіть коректне ПІБ кандидата.", "Помилка валідації", MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }
            int curentYear=DateTime.Now.Year;
            if(!int.TryParse(BirthYearTextBox.Text, out int birthYear) || birthYear<curentYear-80 || birthYear>curentYear-16)
            {
                MessageBox.Show($"Введіть коректний рік від {curentYear - 80} до {curentYear - 16}.", "Помилка валідації", MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }
            int maxPossibleExperience = (curentYear - birthYear) - 16;
            if (!int.TryParse(ExperienceTextBox.Text, out int experience) || experience < 0 || experience > maxPossibleExperience)
            {
                MessageBox.Show($"Стаж роботи має бути числом від 0 до {maxPossibleExperience} років.", "Помилка валідації", MessageBoxButton.OK, MessageBoxImage.Warning);
                ExperienceTextBox.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(LanguageTextBox.Text))
            {
                MessageBox.Show("Вкажіть іноземну мову (або впишіть 'Не володію').", "Помилка валідації", MessageBoxButton.OK, MessageBoxImage.Warning);
                LanguageTextBox.Focus();
                return;
            }
            DialogResult = true;
            Close();
        }

      

       
    }
}
