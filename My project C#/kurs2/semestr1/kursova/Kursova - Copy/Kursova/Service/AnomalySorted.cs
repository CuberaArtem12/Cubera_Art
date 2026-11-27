using Kursova.interfaces;
using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.Service
{
    public class AnomalySorted:ISorted
    {
        public IEnumerable<Anomaly> SortedCode(IEnumerable<Anomaly> collection, bool ModeSorted) {
            return ModeSorted ? collection.OrderByDescending(a=>a.Code) : collection.OrderBy(a => a.Code);
        }
    }
}
