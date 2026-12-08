using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.interfaces
{
    public interface ILogService
    {
        void Log(string userLogin, string action);
    }
}
