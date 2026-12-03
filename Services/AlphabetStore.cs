using System;
using System.Collections.Generic;
using translator.Models;

namespace translator.Services
{
    //inaxavs da kitxulobs anbans otxive enaze
    public class AlphabetStore
    {
        private readonly Dictionary<Lang, string[]> alphabets = new();

        //kitxulobs anbans mititebuli failidan
        public AlphabetStore(string path)
        {
            Dictionary<Lang, List<string>> loaded = new();

            foreach (Lang lang in LangInfo.All)
            {
                loaded[lang] = new List<string>();
            }

            foreach (string raw in FileStorage.ReadLines(path))
            {
                string line = raw.Trim();

                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                //poulobs enis kods da asoebs shoris gamyofs
                int bar = line.IndexOf('|');

                if (bar < 0)
                {
                    continue;
                }

                string first = line.Substring(0, bar).Trim();
                string rest = line.Substring(bar + 1).Trim();

                //amowmebs dzveli formatit aris tu ara chawerili
                Lang? oldLang = null;

                foreach (Lang lang in LangInfo.All)
                {
                    if (LangInfo.Code(lang) == first)
                    {
                        oldLang = lang;
                        break;
                    }
                }

                if (oldLang.HasValue)
                {
                    string[] letters = rest.Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries);

                    foreach (string letter in letters)
                    {
                        if (!loaded[oldLang.Value].Contains(letter))
                        {
                            loaded[oldLang.Value].Add(letter);
                        }
                    }

                    continue;
                }

                //amowmebs axal otxsvetian formats
                string[] columns = line.Split('|');

                if (columns.Length == LangInfo.All.Length)
                {
                    for (int i = 0; i < LangInfo.All.Length; i++)
                    {
                        string letter = columns[i].Trim();

                        if (!string.IsNullOrEmpty(letter) &&
                            letter != "-" &&
                            !loaded[LangInfo.All[i]].Contains(letter))
                        {
                            loaded[LangInfo.All[i]].Add(letter);
                        }
                    }
                }
            }

            //inaxavs wakitxul asoebs
            foreach (Lang lang in LangInfo.All)
            {
                alphabets[lang] = loaded[lang].ToArray();
            }
        }

        //abrunebs shercheuli enis anbans
        public string[] Letters(Lang lang)
        {
            return alphabets.TryGetValue(lang, out string[]? letters)
                ? letters
                : Array.Empty<string>();
        }
    }
  }