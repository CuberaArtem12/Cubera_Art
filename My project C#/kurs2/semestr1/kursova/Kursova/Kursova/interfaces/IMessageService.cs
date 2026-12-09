using Kursova.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.interfaces
{
    public interface IMessageService
    {
        public bool Message(string line, string titlemes, MessageMode messageMode);
    }
}
