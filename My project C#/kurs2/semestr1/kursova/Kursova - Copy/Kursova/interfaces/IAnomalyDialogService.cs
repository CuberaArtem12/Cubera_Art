using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.interfaces
{
    public interface IAnomalyDialogService
    {
        bool ShowConfirmation(string message);
        bool OpenWindowRegistForm(Anomaly сloneAnomaly,List<Anomaly> anomalies,Anomaly? origsnal);

    }
}
