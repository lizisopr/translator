using System;
using System.Collections.Generic;
using translator.Models;

namespace translator.Services
{
    //inaxavs anbans otxive enaze
    //asoebi kodshive agebulia unicode kodebit
    //amitom failze ar aris damokidebuli
    public class AlphabetStore
    {
        private readonly Dictionary<Lang, string[]> alphabets = new();

        //qmnis otxive enis anbans
        public AlphabetStore()
        {
            alphabets[Lang.Ka] = BuildGeorgian();
            alphabets[Lang.En] = BuildLatin();
            alphabets[Lang.Ru] = BuildRussian();
            alphabets[Lang.Fr] = BuildFrench();
        }

        //qartuli anbani: unicode 10D0-dan 10F0-mde (33 aso)
        private static string[] BuildGeorgian()
        {
            List<string> letters = new List<string>();
            for (char c = '\u10D0'; c <= '\u10F0'; c++)
            {
                letters.Add(c.ToString());
            }
            return letters.ToArray();
        }

        //inglisuri anbani: A-Z, tito asos did da patara varianti
        private static string[] BuildLatin()
        {
            List<string> letters = new List<string>();
            for (char c = 'A'; c <= 'Z'; c++)
            {
                letters.Add(Pair(c));
            }
            return letters.ToArray();
        }

        //rusuli anbani: 32 aso (unicode 0410-042F da 0401)
        private static string[] BuildRussian()
        {
            List<string> letters = new List<string>();
            for (char c = '\u0410'; c <= '\u042F'; c++)
            {
                letters.Add(Pair(c));

                if (c == '\u0415')
                {
                    letters.Add(Pair('\u0401'));
                }
            }
            return letters.ToArray();
        }

        //franguli anbani: A-Z da damatebit 16 aso symboloebit
        private static string[] BuildFrench()
        {
            List<string> letters = new List<string>(BuildLatin());

            char[] accented =
            {
                '\u00C0', '\u00C2', '\u00C6', '\u00C7', '\u00C9', '\u00C8', '\u00CA', '\u00CB',
                '\u00CE', '\u00CF', '\u00D4', '\u0152', '\u00D9', '\u00DB', '\u00DC', '\u0178'
            };

            foreach (char c in accented)
            {
                letters.Add(Pair(c));
            }
            return letters.ToArray();
        }

        //abrunebs asoebis did da patara variants ertad magalitad (Aa)
        private static string Pair(char upper)
        {
            return upper.ToString() + char.ToLowerInvariant(upper);
        }

        //abrunebs shercheuli enis anbans
        public string[] Letters(Lang lang)
        {
            return alphabets.TryGetValue(lang, out string[]? letters) ? letters : Array.Empty<string>();
        }
    }
}