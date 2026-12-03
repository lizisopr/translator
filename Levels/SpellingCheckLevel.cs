using System;
using System.Collections.Generic;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class SpellingCheckLevel : Level
    {
        public SpellingCheckLevel(GameData data, User player) : base(12, data, player)
        {
        }

        private string Misspell(string word, int kind)
        {
            int position = Rng.Next(1, word.Length - 1);
            char[] letters = word.ToCharArray();

            switch (kind)
            {
                case 0:
                    char temp = letters[position];
                    letters[position] = letters[position + 1];
                    letters[position + 1] = temp;
                    return new string(letters);
                case 1:
                    return word.Insert(position, letters[position].ToString());
                default: return word.Remove(position, 1);
            }
        }
        public override bool Round(int roundNumber)
        {
            string[] pair = PickWord(LetterWords());
            string word = pair[0];

            List<string> wrong = new List<string>();
            int attempts = 0;
            while (wrong.Count < 3 && attempts < 40)
            {
                string variant = Misspell(word, Rng.Next(3));
                if (variant != word && !wrong.Contains(variant))
                {
                    wrong.Add(variant);
                }
                attempts++;
            }

            ConsoleUi.Info($"Hint ({LangInfo.Name(Player.Native)}): {pair[1]}");
            bool ok = MultipleChoice("Which spelling is correct?", word, wrong);
            return Judge(ok, word, pair[1]);
        }
    }
 }