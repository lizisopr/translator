using System;
using System.Collections.Generic;
using translator.Exceptions;
using translator.Models;
using System.Linq;

namespace translator.Services
{

    //inaxavs momxmareblebs da martavs mat monacemebs 
    public class UserStore
    {
        public const string AdminUsername = "admin";
        private const string AdminPassword = "admini123";

        private readonly string path;
        private readonly List<User> users = new();

        public IReadOnlyList<User> All => users;

        //kitxulobs momxmareblebs failidan da amowmebs adminis arsebobas
        public UserStore(string path)
        {
            this.path = path;
            foreach (string raw in FileStorage.ReadLines(path))
            {
                string line = raw.Trim();
                if (line.Length == 0)
                {
                    continue;
                }
                User? user = User.FromLine(line);
                if (user != null)
                {
                    users.Add(user);
                }
            }

            EnsureAdmin();
        }

        private void EnsureAdmin()
        {
            User? existingAdmin = Find(AdminUsername);

            if (existingAdmin != null)
            {
                if (existingAdmin.IsAdmin && existingAdmin.CheckPassword(AdminPassword))
                {
                    return;
                }

                users.Remove(existingAdmin);
            }

            users.Add(new User(
                AdminUsername,
                User.Hash(AdminUsername, AdminPassword),
                Lang.Ka,
                Lang.En,
                "Admin",
                UserRole.Admin
            ));

            Save();
        }


        //edzebs momxmarebels usernames mixedvit
        public User? Find(string username)
        {
            return users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        //amowmebs momxmareblis usernames da parols
        public User Authenticate(string username, string password)
        {
            User? user = Find(username);
            if (user == null || !user.CheckPassword(password))
            {
                throw new InvalidCredentialsException();
            }
            return user;
        }

        //qmnis axal momxmarebels da inaxavs mis monacemebs
        public User Create(string username, string password, Lang learning)
        {
            if (Find(username) != null)
            {
                throw new UserAlreadyExistsException(username);
            }
            User user = new User(username, User.Hash(username, password), Lang.Ka, learning, Texts.Get("nick0", learning));
            users.Add(user);
            Save();
            return user;
        }

        //amowmebs parols da cvlis momxmareblis usernames
        public bool Rename(User user, string currentPassword, string newUsername)
        {
            if (!user.CheckPassword(currentPassword))
            {
                throw new InvalidCredentialsException();
            }

            newUsername = (newUsername ?? "").Trim();
            if (newUsername.Length < 3 || !newUsername.All(c => char.IsLetterOrDigit(c) || c == '_'))
            {
                return false;
            }

            User? existing = Find(newUsername);
            if (existing != null && existing != user)
            {
                throw new UserAlreadyExistsException(newUsername);
            }

            string oldName = user.Username;
            if (!user.ChangeUsername(currentPassword, newUsername))
            {
                return false;
            }

            MistakeLog.Move(oldName, user);
            Save();
            return true;
        }

        //amowmebs mimdinare parols da cvlis mas axali parolit
        public bool ChangePassword(User user, string currentPassword, string newPassword)
        {
            if (!user.ChangePassword(currentPassword, newPassword))
            {
                return false;
            }
            Save();
            return true;
        }

        //cvlis momxmareblis sawvavlo enas da axali enis mixedvit ganaxlebs nicknames
        public void ChangeLearning(User user, Lang learning)
        {
            if (learning == user.Native)
            {
                throw new ArgumentException("Learning language must differ from the native language.");
            }

            user.SetLearning(learning);
            int completed = Math.Min(user.Level - 1, User.MaxLevel);
            user.Nickname = Texts.Get("nick" + completed, learning);
            Save();
        }

        //anulebs momxmareblis progress da abrunebs sawyis mdgomareobaze
        public void ResetProgress(User user)
        {
            user.Level = 1;
            user.Points = 0;
            user.ReadBooks.Clear();
            user.Nickname = Texts.Get("nick0", user.Learning);
            new MistakeLog(user).Clear();
            Save();
        }

        //shlis momxmarebels da mis shedomebis fails
        public void Delete(User user)
        {
            if (users.Remove(user))
            {
                new MistakeLog(user).Clear();
                Save();
            }
        }

        //inaxavs yvela momxmareblis monacems 
        public void Save()
        {
            FileStorage.WriteLines(path, users.Select(u => u.ToLine()));
        }
    }
}