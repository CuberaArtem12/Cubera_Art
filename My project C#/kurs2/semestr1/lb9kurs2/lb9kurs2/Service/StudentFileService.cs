using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace lb9kurs2.Service
{
    public class StudentFileService
    {
        private readonly string _path = "Student.xml";
        public void Save(ObservableCollection<Student> students) {
            var serializer = new XmlSerializer(typeof(ObservableCollection<Student>));
            using (var fs = new FileStream(_path, FileMode.Create))
            {
                serializer.Serialize(fs, students);
            }
        }
        public ObservableCollection<Student> Load() {
            if (!File.Exists(_path))
                return new ObservableCollection<Student>();

            try
            {
                var serializer = new XmlSerializer(typeof(ObservableCollection<Student>));
                using (var fs = new FileStream(_path, FileMode.Open))
                {
                    return serializer.Deserialize(fs) as ObservableCollection<Student>
                           ?? new ObservableCollection<Student>();
                }
            }
            catch
            {
                return new ObservableCollection<Student>();
            }
        }
    }
}
