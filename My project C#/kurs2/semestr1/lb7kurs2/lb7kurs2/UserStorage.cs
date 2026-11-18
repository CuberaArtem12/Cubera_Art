using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;


namespace lb7kurs2
{
    public class UserStorage
    {
        private readonly string _storagePath = "Users.json";
        public List<User> Users { get; private set; }
        public UserStorage() {
            Users = Load();
        }
        public void Save()
        {
            var options = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true
            };
            using (FileStream fs = new FileStream(_storagePath, FileMode.Create))
            {
                JsonSerializer.Serialize(fs, Users, options);
            }
        }
        public List<User> Load()
        {
            if (!File.Exists(_storagePath))
                return new List<User>();

            using (FileStream fs = new FileStream(_storagePath, FileMode.Open))
            {
                if (fs.Length == 0)
                    return new List<User>();

                return JsonSerializer.Deserialize<List<User>>(fs) ?? new List<User>();
            }
        }
    }
}
