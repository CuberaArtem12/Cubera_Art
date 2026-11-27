using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.Model
{
    public class User
    {
        public string Login { get; set; } 
        public string Password { get; set; }
        public string FullName { get; set; } 
        public int ClearanceLevel { get; set; } 
        public string Position { get; set; }
        public string BadgeId { get; set; }
        public string Site { get; set; }
        public User() { }
        public User(string login, string password, string fullName, int clearanceLevel, string position, string badgeId, string site )
        {
            Login = login;
            Password = password;
            FullName = fullName;
            ClearanceLevel = clearanceLevel;
            Position = position;
            BadgeId = badgeId;
            Site = site;
        }
        public bool CanView(Anomaly anomaly) {
            if (ClearanceLevel == 1)
                return anomaly.ObjectClass == "Safe";
            return true;
        }
    }
}
