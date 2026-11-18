using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace lb8kurs2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Candidate> _candidates = new List<Candidate>();
        public MainWindow()
        {
            InitializeComponent();
            CandidatesListView.ItemsSource = _candidates;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
             if (CandidatesListView.SelectedItem == null)
            {
                MessageBox.Show("Оберіть кандидата для редагування.");
                return;
            }

            var editableCollectionView = CandidatesListView.Items as IEditableCollectionView;
            if (editableCollectionView == null) return;

            editableCollectionView.EditItem(CandidatesListView.SelectedItem);
            var win = new RegistrationPosition { DataContext = CandidatesListView.SelectedItem};

            if (win.ShowDialog() == true)
            {
                editableCollectionView.CommitEdit();
            }
            else
            {
                editableCollectionView.CancelEdit();
            }

        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editableCollectionView = CandidatesListView.Items as IEditableCollectionView;
            if (editableCollectionView == null || !editableCollectionView.CanAddNew)
            {
                MessageBox.Show("Неможливо додати елемент до списку.");
                return;
            }

            var win = new RegistrationPosition { DataContext = editableCollectionView.AddNew() };

            if (win.ShowDialog() == true)
            {
                editableCollectionView.CommitNew();
            }
            else
            {
                editableCollectionView.CancelNew();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var item = CandidatesListView.SelectedItem as Candidate;

            if (item == null)
            {
                MessageBox.Show("Кандидата не обрано.");
                return;
            }

            var editableCollectionView =
                CandidatesListView.Items as IEditableCollectionView;

            if (!editableCollectionView.CanRemove)
            {
                MessageBox.Show("Неможливо видалити елементи зі списку.");
                return;
            }

            if (MessageBox.Show("Ви впевнені, що хочете видалити " + item.FullName + "?",
                "Видалення кандидата", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                editableCollectionView.Remove(CandidatesListView.SelectedItem);
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (CandidatesListView == null) return;

            if (!IsLoaded)
                return;
            var selectedEducation = ((sender as ComboBox)?.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (string.IsNullOrEmpty(selectedEducation) || selectedEducation.Equals("усі",StringComparison.OrdinalIgnoreCase))
            {
                CandidatesListView.ItemsSource = _candidates;
            }
            else
            {
                CandidatesListView.ItemsSource = _candidates
                    .Where(c => c.Education == selectedEducation)
                    .ToList();
            }
        }

    }
}