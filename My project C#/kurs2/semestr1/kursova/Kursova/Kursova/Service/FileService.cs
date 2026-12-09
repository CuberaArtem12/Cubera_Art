using Kursova.interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace Kursova.Service
{
    public class FileService<T> : IFileService<T>
    {
        private readonly string _path;

        public FileService(string path)
        {
            _path = path;
        }

        public async Task SaveAsync(List<T> list)
        {
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var options = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true
            };

            await using(FileStream fs = new FileStream(_path, FileMode.Create))
            {
                await JsonSerializer.SerializeAsync(fs, list, options);
            }
        }

        public async Task<List<T>> LoadAsync()
        {
            if (!File.Exists(_path))
                return new List<T>();
            try
            {
                await using (FileStream fs = new FileStream(_path, FileMode.Open))
                {
                    if (fs.Length == 0)
                        return new List<T>();

                    return await JsonSerializer.DeserializeAsync<List<T>>(fs) ?? new List<T>();
                }
            }
            catch
            {
                MessageBox.Show("Не вдалося прочитати файл даних.");
                return new List<T>();
            }
        }
    }
}
