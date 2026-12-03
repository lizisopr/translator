using System;
using System.Collections.Generic;
using System.Linq;
using translator.Models;

namespace translator.Services
{
    //inaxavs da amushavebs tamashebis zogad statistikas
    public class StatisticsStore
    {
        private readonly string path;
        private readonly LevelStat[] stats = new LevelStat[User.MaxLevel];

        public IReadOnlyList<LevelStat> All => stats;

        //tvirtavs statistikur monacemebs failidan
        public StatisticsStore(string path)
        {
            this.path = path;

            for (int i = 0; i < stats.Length; i++)
            {
                stats[i] = new LevelStat(i + 1);
            }

            foreach (string raw in FileStorage.ReadLines(path))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                LevelStat? stat = LevelStat.FromLine(line);
                if (stat != null && stat.Level >= 1 && stat.Level <= User.MaxLevel)
                {
                    stats[stat.Level - 1] = stat;
                }
            }
        }

        //afiqsirebs momxmareblis pasuxs da inaxavs ganaxlebul statistikas
        public void Record(int level, bool correct)
        {
            if (level < 1 || level > User.MaxLevel)
            {
                return;
            }

            stats[level - 1].Record(correct);
            Save();
        }

        //inaxavs yoveli levelis statistikas failshi
        public void Save()
        {
            List<string> lines = new List<string> { "# level|attempts|mistakes" };
            lines.AddRange(stats.Select(s => s.ToLine()));
            FileStorage.WriteLines(path, lines);
        }

        //poulobs levels romelzec yvelaze meti shecdomaa dafiqsirebuli
        public LevelStat? MostMistakes()
        {
            return stats
                .Where(s => s.Mistakes > 0)
                .OrderByDescending(s => s.Mistakes)
                .FirstOrDefault();
        }

        public static int CompletedCount(IEnumerable<User> users)
        {
            return users.Count(u => u.Role == UserRole.User && u.Completed);
        }

        //tvlis romel enas ircheven yyvelaze xshirad momxmareblebi
        public static Dictionary<Lang, int> LanguageCounts(IEnumerable<User> users)
        {
            Dictionary<Lang, int> result = LangInfo.All.ToDictionary(l => l, l => 0);
            foreach (User user in users.Where(u => u.Role == UserRole.User))
            {
                result[user.Learning]++;
            }
            return result;
        }

        //tvlis ramdeni momxmarebelia titoeul levelze
        public static int[] UsersPerLevel(IEnumerable<User> users)
        {
            int[] result = new int[User.MaxLevel];
            foreach (User user in users.Where(u => u.Role == UserRole.User && !u.Completed))
            {
                result[user.Level - 1]++;
            }
            return result;
        }
    }
}