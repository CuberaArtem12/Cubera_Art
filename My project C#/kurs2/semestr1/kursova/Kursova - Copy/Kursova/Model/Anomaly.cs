using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;
using System.IO;

namespace Kursova.Model
{
    public class Anomaly : INotifyPropertyChanged
    {
        private string _code;
        private string _nameAnomaly;
        private string _objectClass;
        private DateTime _discoveredDate;
        private string _location;
        private string _status;
        private string _containmentProcedures;
        private string _description;
        private string _imagePath;
        private string _author;

        public Anomaly()
            : this("A-000", "Нова аномалія", "Safe", DateTime.Today, "Невідомо", "На утриманні", "", "", null, "Невідомий автор")
        {
        }

        public Anomaly(string code, string nameAnomaly, string objectClass, DateTime discoveredDate,
                       string location,string status, string containmentProcedures, string description,
                       string imagePath, string author)
        {
            _code = code;
            _nameAnomaly = nameAnomaly;
            _objectClass = objectClass;
            _discoveredDate = discoveredDate;
            _location = location;
            _status=status;
            _containmentProcedures = containmentProcedures;
            _description = description;
            _imagePath = imagePath;
            _author = author;
        }
        public Anomaly Clone()
        {
            return new Anomaly(Code, NameAnomaly, ObjectClass, DiscoveredDate,
                               Location,Status, ContainmentProcedures, Description,
                               ImagePath, Author);
        }

        public void CopyFrom(Anomaly other)
        {
            if (other is null) return;
            Code = other.Code;
            NameAnomaly = other.NameAnomaly;
            ObjectClass = other.ObjectClass;
            DiscoveredDate = other.DiscoveredDate;
            Location = other.Location;
            Status = other.Status;
            ContainmentProcedures = other.ContainmentProcedures;
            Description = other.Description;
            ImagePath = other.ImagePath;
            Author = other.Author;
        }
        public string Code
        {
            get => _code;
            set
            {
                if (_code != value)
                {
                    _code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string NameAnomaly
        {
            get => _nameAnomaly;
            set
            {
                if (_nameAnomaly != value)
                {
                    _nameAnomaly = value;
                    OnPropertyChanged(nameof(NameAnomaly));
                }
            }
        }

        public string ObjectClass
        {
            get => _objectClass;
            set
            {
                if (_objectClass != value)
                {
                    _objectClass = value;
                    OnPropertyChanged(nameof(ObjectClass));
                }
            }
        }

        public DateTime DiscoveredDate
        {
            get => _discoveredDate;
            set
            {
                if (_discoveredDate != value)
                {
                    _discoveredDate = value;
                    OnPropertyChanged(nameof(DiscoveredDate));
                }
            }
        }

        public string Location
        {
            get => _location;
            set
            {
                if (_location != value)
                {
                    _location = value;
                    OnPropertyChanged(nameof(Location));
                }
            }
        }
        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }
        public string ContainmentProcedures
        {
            get => _containmentProcedures;
            set
            {
                if (_containmentProcedures != value)
                {
                    _containmentProcedures = value;
                    OnPropertyChanged(nameof(ContainmentProcedures));
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string? ImagePath
        {
            get => _imagePath;
            set
            {
                if (_imagePath != value)
                {
                    _imagePath = value;
                    OnPropertyChanged(nameof(ImagePath));
                    OnPropertyChanged(nameof(Fullimagepath));
                }
            }
        }
        public string? Fullimagepath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImagePath))
                {
                    return null;
                }

                string path = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Images",
                    ImagePath.Trim());

                if (!File.Exists(path))
                {
                    return null;
                }

                return path;
            }
        }
        public string Author
        {
            get => _author;
            set
            {
                if (_author != value)
                {
                    _author = value;
                    OnPropertyChanged(nameof(Author));
                }
            }
        }

        public override string ToString() => $"{Code} — {NameAnomaly} [{ObjectClass}]";

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}

