using Kursova.enums;
using Kursova.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.Service
{
    public class MessageService:IMessageService
    {
        public bool Message(string line,string titlemes, MessageMode messageMode) {

            var window = new MessageWindow(line, titlemes, messageMode);
            return window.ShowDialog()==true;
        }
    }
}
