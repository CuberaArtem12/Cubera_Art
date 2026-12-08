using Kursova.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Kursova.Service
{
    internal class LogService:ILogService
    {
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AnomLog.txt");

        public void Log(string userstring, string action) {
            string entry = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] [{userstring}] {action}{Environment.NewLine}";
            File.AppendAllText(_filePath, entry, Encoding.UTF8);
        }
    }
}
