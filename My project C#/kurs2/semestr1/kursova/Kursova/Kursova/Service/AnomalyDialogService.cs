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
        private readonly IMessageService messageService;

        public AnomalyDialogService(IMessageService _messageService)
        {
            messageService = _messageService;
        }
        public bool OpenWindowRegistForm(Anomaly CloneAnomaly, List<Anomaly> Anomalies, Anomaly? anomalyedit) {
            var vm = new RegistAnomalyViewModel(CloneAnomaly, Anomalies, anomalyedit);
            var window = new RegistAnomaly(messageService) { DataContext = vm };
            if (window.ShowDialog() == true)
            {
                return true;
            }
            return false;
        }
    }
}
