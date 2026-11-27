using Kursova.Model;
using Kursova.Service;
using Kursova.ViewModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kursova
{
    /// <summary>
    /// Логика взаимодействия для Page_Catalog.xaml
    /// </summary>
    public partial class Page_Catalog : Page
    {
        public readonly User CurUser;
        public Page_Catalog(User user)
        {
            InitializeComponent();
            CurUser = user;
            AnomalyDialogService wPFWindowDialog = new AnomalyDialogService();
            AnomalyFilter filter= new AnomalyFilter();
            AnomalySorted sorted= new AnomalySorted();
            FileService<Anomaly> fileService = new FileService<Anomaly>("AnomalyesData.json");
            DataContext = new CatalogViewModel(CurUser, wPFWindowDialog, filter, sorted, fileService);
        }

    }
}
