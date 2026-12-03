using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using translator.Models;

namespace translator.Services
{
    //inaxavs momxmareblebis shecdomebs
    public class MistakeLog
    {
        private const string Folder = "mistakes";
        private const char Separator = '\t';

        private readonly string path;

        public MistakeLog(User player)
        {
            path = BuildPath(player.Username, player.Learning);
        }

        private static string BuildPath(string username, Lang learning)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            string safeName = string.Concat(username.Select(c => invalid.Contains(c) ? '_' : c));
            return Path.Combine(FileStorage.DataDir, Folder, $"{safeName}_{learning}.txt");
        }

        //usernames shecvlis shemtxvevashi gadaaqvs shecdomebis faili axal misamartze
        public static void Move(string oldUsername, User player)
        {
            string from = BuildPath(oldUsername, player.Learning);
            string to = BuildPath(player.Username, player.Learning);

            if (!string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
            {
                FileStorage.Move(from, to);
            }
        }

        public bool HasMistakes => Load().Count > 0;

        //kitxulobs da abrunebs yvela shecdomas
        public List<string[]> Load()
        {
            List<string[]> result = new List<string[]>();

            foreach (string line in FileStorage.ReadLines(path))
            {
                string[] parts = line.Split(Separator);
                if (parts.Length == 2)
                {
                    result.Add(parts);
                }
            }
            return result;
        }

        //amatebs axal shecdomas tu igi ukve siashi araa
        public void Add(string[] pair)
        {
            bool exists = Load().Any(p => TextTools.Normalize(p[0]) == TextTools.Normalize(pair[0]));
            if (exists)
            {
                return;
            }

            FileStorage.AppendLine(path, pair[0] + Separator + pair[1]);
        }

        //shlis archeul shecdomas siashi arsebuli monacemebidan
        public void Remove(string[] pair)
        {
            List<string[]> left = Load()
                .Where(p => TextTools.Normalize(p[0]) != TextTools.Normalize(pair[0]))
                .ToList();

            if (left.Count == 0)
            {
                Clear();
                return;
            }

            File.WriteAllLines(path, left.Select(p => p[0] + Separator + p[1]));
        }

        //shlis momxmareblis shecdomebis fails
        public void Clear()
        {
            FileStorage.Delete(path);
        }
    }
}