using Kursova.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.interfaces
{
    public interface ISorted
    {
        IEnumerable<Anomaly> SortedCode(IEnumerable<Anomaly> colectsonNotsorted,bool ModeSorted);

    }
}
