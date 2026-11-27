using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Kursova
{
    public class RegistAnomalyViewModel
    {

        private readonly IEnumerable<Anomaly> _existing;
        private readonly Anomaly? _original;
        public Anomaly CurAnomaly { get; }
        public RegistAnomalyViewModel(Anomaly curAnomaly , IEnumerable<Anomaly> existing, Anomaly? original=null)
        {
            CurAnomaly = curAnomaly;
            _existing = existing;
            _original = original;
        }
        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(CurAnomaly.Code))
                return "Шифр об'єкта не може бути порожнім.";

            if (string.IsNullOrWhiteSpace(CurAnomaly.NameAnomaly))
                return "Назва аномалії не може бути порожньою.";

            if (CurAnomaly.DiscoveredDate > DateTime.Today)
                return "Дата виявлення не може бути в майбутньому.";

            if (!Regex.IsMatch(CurAnomaly.Code.Trim(), @"^A-[0-9]+$"))
                return "Шифр має мати вигляд A-123: літера A, дефіс і цифри.";

            bool duplicate = _existing.Any(a => a != _original && string.Equals(a.Code, CurAnomaly.Code, StringComparison.OrdinalIgnoreCase));

            if (duplicate)
                return "Аномалія з таким шифром уже існує.";

            return null;
        }
    }
}
