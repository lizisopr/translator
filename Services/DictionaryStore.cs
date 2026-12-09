using System;
using System.Collections.Generic;
using translator.Exceptions;
using translator.Models;

namespace translator.Services
{

    //inaxavs leqsikonis monacemebs da asrulebs targmans
    public class DictionaryStore
    {
        private readonly string path;
        private readonly List<DictionaryEntry> entries = new();

        //qmnis leqsikons da tvirtavs monacemebs failidan
        public DictionaryStore(string path)
        {
            this.path = path;
            Load();
        }

        public int Count => entries.Count;


        //tvirtavs leqsikonis monacemebs failidan
        private void Load()
        {
            foreach (string raw in FileStorage.ReadLines(path))
            {
                string line = raw.Trim();

                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                DictionaryEntry? entry = DictionaryEntry.FromLine(line);

                if (entry != null)
                {
                    entries.Add(entry);
                }
            }
        }

        //inaxavs leqsikonis monacemebs failshi
        public void Save()
        {
            List<string> lines = new List<string> { "# ka|en|ru|fr" };

            foreach (DictionaryEntry entry in entries)
            {
                lines.Add(entry.ToLine());
            }

            FileStorage.WriteLines(path, lines);
        }

        //edzebs mititebuli sityvis targmans da tu ver ipova eroors agdebs
        public string Translate(Lang from, Lang to, string word)
        {
            string? result = Find(from, to, word);
            if (result == null)
            {
                throw new WordNotFoundException(word);
            }
            return result;
        }

        //poulobs sityvis targmans mititebuli enis mixedvit
        public string? Find(Lang from, Lang to, string word)
        {
            string key = TextTools.Normalize(word);

            foreach (DictionaryEntry entry in entries)
            {
                if (entry.Has(from) && entry.Has(to) && TextTools.Normalize(entry[from]) == key)
                {
                    return entry[to];
                }
            }
            return null;
        }

        //amatebs axal targmans an cvlis ukve arsebuls
        public void Add(Lang from, Lang to, string word, string translation)
        {
            if (from == to)
            {
                throw new ArgumentException("Source and target languages must be different.");
            }

            if (string.IsNullOrWhiteSpace(word) ||
                string.IsNullOrWhiteSpace(translation))
            {
                throw new ArgumentException("Word and translation cannot be empty.");
            }

            string key = TextTools.Normalize(word);

            foreach (DictionaryEntry entry in entries)
            {
                if (entry.Has(from) && TextTools.Normalize(entry[from]) == key)
                {
                    entry[to] = translation;
                    Save();
                    return;
                }
            }

            DictionaryEntry created = new DictionaryEntry("", "", "");
            created[from] = word;
            created[to] = translation;

            entries.Add(created);
            Save();
        }

        public List<string[]> Pairs(Lang a, Lang b)
        {
            List<string[]> result = new List<string[]>();
            foreach (DictionaryEntry entry in entries)
            {
                if (entry.Has(a) && entry.Has(b))
                {
                    result.Add(new[] { entry[a], entry[b] });
                }
            }
            return result;
        }
    }
}