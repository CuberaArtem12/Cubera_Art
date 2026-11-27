using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.interfaces
{
    public interface IFilter
    {
        bool IsFiltClass(Anomaly anomaly, string filtclass);

        bool IsFiltStatus(Anomaly anomaly, string filtstatus);

        bool IsFiltYear(Anomaly anomaly,string filtyear);
        bool IsSerch(Anomaly anomaly, string serchText);

        IEnumerable<Anomaly> Filter(IEnumerable<Anomaly> anomalies,string? filtclass, string? filtstatus, string? filtyear, string serchText);
    }
}
