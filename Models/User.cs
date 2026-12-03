using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace translator.Models
{

    //inaxavs momxmareblis monacemebs progress rols da dizainis archevans
    public class User
    {
        public const int MaxLevel = 15;

        private string passwordHash;

        public string Username { get; private set; }
        public Lang Native { get; }
        public Lang Learning { get; private set; }
        public string Nickname { get; set; }
        public int Level { get; set; } = 1;
        public int Points { get; set; }
        public HashSet<int> ReadBooks { get; } = new();

        public UserRole Role { get; }
        public string Theme { get; set; }

        //amowmebs aris tu ara momxmarebeli admini
        public bool IsAdmin => Role == UserRole.Admin;

        //amowmebs daasrula tu ara momxmarebelma 15 leveli
        public bool Completed => Level > MaxLevel;

        //qmnis momxmareblis obieqts sawyisi monacemebit
        public User(string username, string passwordHash, Lang native, Lang learning, string nickname, UserRole role = UserRole.User, string theme = "Orange1")
        {
            Username = username;
            this.passwordHash = passwordHash;
            Native = native;
            Learning = learning;
            Nickname = nickname;
            Role = role;
            Theme = theme;
        }

        //sawvavlo enis shecvla
        public void SetLearning(Lang learning)
        {
            Learning = learning;
        }

        //amowmebs sheyvanili parolis siswores
        public bool CheckPassword(string password)
        {
            return passwordHash == Hash(Username, password);
        }

        //momxmareblis usernames ganaxleba ise rom paroli rehashdeba axali usernameti
        public bool ChangeUsername(string currentPassword, string newUsername)
        {
            if (!CheckPassword(currentPassword) || string.IsNullOrWhiteSpace(newUsername) || newUsername.Contains('|'))
            {
                return false;
            }

            newUsername = newUsername.Trim();

            if (newUsername.Length == 0)
            {
                return false;
            }

            Username = newUsername;
            passwordHash = Hash(Username, currentPassword);

            return true;
        }

        //parolis shecvla

        public bool ChangePassword(string currentPassword, string newPassword)
        {
            if(!CheckPassword(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                return false;
            }

            passwordHash = Hash(Username, newPassword);
            return true;
        }

        //parols SHA256 hash formatshi gardaqmnis

        public static string Hash(string username, string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(username.ToLowerInvariant() + ":" + password));
            return Convert.ToHexString(bytes);
        }

        //momxmareblis monacemebs failshi shesanax formatad gardaqmnis
        public string ToLine()
        {
            string books = string.Join(",", ReadBooks.OrderBy(b => b));
            return string.Join("|", Username.Replace('|', ' '), passwordHash, Nickname.Replace('|', ' '), (int)Native, (int)Learning, Level, Points, books, (int)Role, Theme.Replace('|', ' ') );
        }

        //failidan wakitxuli xazidan qmnis user obieqts
        public static User? FromLine(string line)
        {
            string[] p = line.Split('|');
            if (p.Length < 7 || p.Length > 10)
            {
                return null;
            }

            if (!int.TryParse(p[3], out int native) || !int.TryParse(p[4], out int learning)
                || !int.TryParse(p[5], out int level) || !int.TryParse(p[6], out int points))
            {
                return null;
            }

            if (!Enum.IsDefined(typeof(Lang), native) || !Enum.IsDefined(typeof(Lang), learning))
            {
                return null;
            }

            UserRole role = UserRole.User;
            string theme = "Orange1";

            //kitxulobs momxmareblis rols tu igi failshi chawerilia
            if (p.Length >= 9)
            {
                if (!int.TryParse(p[8], out int roleValue)
                    || !Enum.IsDefined(typeof(UserRole), roleValue))
                {
                    return null;
                }

                role = (UserRole)roleValue;
            }

            if (p.Length == 10 && !string.IsNullOrWhiteSpace(p[9]))
            {
                theme = p[9];
            }

            User user = new User(p[0], p[1], (Lang)native, (Lang)learning, p[2], role, theme);
            user.Level = Math.Clamp(level, 1, MaxLevel + 1);
            user.Points = Math.Max(points, 0);

            //aghdgens momxmareblis mier wakitxul wignebis sias
            if (p.Length >= 8)
            {
                foreach (string part in p[7].Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(part, out int bookIndex) && bookIndex >= 0)
                    {
                        user.ReadBooks.Add(bookIndex);
                    }
                }
            }
            return user;
        }
    }
}