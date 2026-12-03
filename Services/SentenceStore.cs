using System;
using System.Collections.Generic;
using translator.Models;
using System.Linq;

namespace translator.Services
{
    //inaxavs winadadebebs otxive enaze
    public class SentenceStore
    {
        private readonly List<string[]> sentences = new();

        //tvirtavs winadadebebs mititebuli failidan
        public SentenceStore(string path)
        {
            foreach (string raw in FileStorage.ReadLines(path))
            {
                string line = raw.Trim();

                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                string[] parts = line.Split('|')
                    .Select(p => p.Trim())
                    .ToArray();

                if (parts.Length == 3)
                {
                    parts = parts.Append(DictionaryEntry.Missing).ToArray();
                }

                if (parts.Length == 4)
                {
                    sentences.Add(parts);
                }
            }
        }

        //edzebs winadadebebis targmans archeuli enebis mixedvit
        public string? Find(Lang from, Lang to, string text)
        {
            string key = TextTools.Normalize(text);

            foreach (string[] s in sentences)
            {
                if (s[(int)from] != DictionaryEntry.Missing &&
                    s[(int)to] != DictionaryEntry.Missing &&
                    TextTools.Normalize(s[(int)from]) == key)
                {
                    return s[(int)to];
                }
            }
            return null;
        }

        public List<string[]> Pairs(Lang a, Lang b)
        {
            return sentences
                .Where(s => s[(int)a] != DictionaryEntry.Missing && s[(int)b] != DictionaryEntry.Missing)
                .Select(s => new[] { s[(int)a], s[(int)b] })
                .ToList();
        }
    }
}