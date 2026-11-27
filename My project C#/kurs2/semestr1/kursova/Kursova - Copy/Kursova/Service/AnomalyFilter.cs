using Kursova.interfaces;
using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
namespace Kursova.Service
{
    public class AnomalyFilter : IFilter
    {
        public bool IsFiltYear(Anomaly anomaly, string filtYear)
        {
            return int.TryParse(filtYear, out int selectedYear)
           && anomaly.DiscoveredDate.Year == selectedYear;
        }
        public bool IsFiltClass(Anomaly anomaly, string filtClass)
        {
            return  anomaly.ObjectClass == filtClass;
        }
        public bool IsFiltStatus(Anomaly anomaly,string filtStatus)
        {
            return anomaly.Status == filtStatus;
        }
        public bool IsSerch(Anomaly anomaly, string searchText)
        {
            return anomaly.NameAnomaly.Contains(searchText, StringComparison.OrdinalIgnoreCase)
            || anomaly.Code.Contains(searchText, StringComparison.OrdinalIgnoreCase);
        }
        public IEnumerable<Anomaly> Filter(IEnumerable<Anomaly> anomalies, string? filtclass, string? filtstatus, string? filtyear, string serchText)
        {
            IEnumerable<Anomaly> result = anomalies;
            if (filtclass != "Усі класи")
                result = result.Where(a => IsFiltClass(a, filtclass));
            if (filtstatus != "Усі статуси")
                result = result.Where(a => IsFiltStatus(a, filtstatus));
            if(filtyear != "Усі роки")
                result = result.Where(a => IsFiltYear(a, filtyear));
            if (!string.IsNullOrWhiteSpace(serchText))
                result = result.Where(a => IsSerch(a, serchText));
            return result;
        }
    }
}
