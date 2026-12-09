using Kursova.Command;
using Kursova.Model;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Kursova
{
    public class RegistAnomalyViewModel
    {

        private readonly IEnumerable<Anomaly> _existing;
        private readonly Anomaly? _original;
        public Anomaly CurAnomaly { get; }
        public RegistAnomalyViewModel(Anomaly curAnomaly, IEnumerable<Anomaly> existing, Anomaly? original = null)
        {
            CurAnomaly = curAnomaly;
            _existing = existing;
            _original = original;
            SelecteImageCommand = new RelayCommand(SelecteImage);
        }
        public ICommand SelecteImageCommand { get; }
        private void SelecteImage(object? prameter)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
            };
            if (dialog.ShowDialog() == true)
            {
                string imagesDir = Path.Combine(AppContext.BaseDirectory, "Images");
                Directory.CreateDirectory(imagesDir);
                string fileName = Path.GetFileName(dialog.FileName);
                string relativePath = Path.Combine(imagesDir, fileName);
                if (!File.Exists(relativePath))
                {
                    File.Copy(dialog.FileName, relativePath);
                }
                CurAnomaly.ImagePath = Path.Combine("Images", fileName);
            }
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(CurAnomaly.Code))
                return "Шифр об'єкта не може бути порожнім.";

            if (string.IsNullOrWhiteSpace(CurAnomaly.NameAnomaly))
                return "Назва аномалії не може бути порожньою.";
            var mindate = new DateTime(1834, 1, 1);
            if (CurAnomaly.DiscoveredDate > DateTime.Today)
                return "Дата виявлення не може бути в майбутньому.";
            if (CurAnomaly.DiscoveredDate < mindate)
                return $"Дата виявлення не може бути меншою за {mindate}.";

            string code = CurAnomaly.Code.Trim();

            if (!Regex.IsMatch(code, @"^A-[0-9]+$"))
                return "Шифр має мати вигляд A-123: велика літера A, дефіс і цифри.";
            if (code.Length > 5 && code[2] == '0')
                return "У шифрі з 4 і більше цифр не може бути нуля на початку (наприклад, A-0004).";

            bool duplicate = _existing.Any(a => a != _original && string.Equals(a.Code, CurAnomaly.Code, StringComparison.OrdinalIgnoreCase));

            if (duplicate)
                return "Аномалія з таким шифром уже існує.";

            return null;
        }

        
    }
}
