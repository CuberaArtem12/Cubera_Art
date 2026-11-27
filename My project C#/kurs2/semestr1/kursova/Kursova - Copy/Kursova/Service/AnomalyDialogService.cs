using Kursova.interfaces;
using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Kursova.Service
{
    public class AnomalyDialogService:IAnomalyDialogService
    {
        public bool OpenWindowRegistForm(Anomaly CloneAnomaly, List<Anomaly> Anomalies, Anomaly? anomalyedit) {
            var vm = new RegistAnomalyViewModel(CloneAnomaly, Anomalies, anomalyedit);
            var window = new RegistAnomaly { DataContext = vm };
            if (window.ShowDialog() == true)
            {
                return true;
            }
            return false;
        }
       public  bool ShowConfirmation(string message) {
            var confm= MessageBox.Show(message,
                   "Підтвердження", MessageBoxButton.YesNo);
           return (confm == MessageBoxResult.Yes)?true:false;
        }
    }
}
