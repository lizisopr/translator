using System.Collections.Generic;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class MissingLettersLevel : Level
    {
        public MissingLettersLevel(GameData data, User player) : base(6, data, player)
        {
        }

        public override bool Round(int roundNumber)
        {
            string[] pair = PickWord(LetterWords());
            string word = pair[0];
            int toHide = System.Math.Max(2, word.Length * 2 / 5);
            HashSet<int> hidden = new HashSet<int>();
            while (hidden.Count < toHide)
            {
                hidden.Add(Rng.Next(1, word.Length));
            }

            char[] shown = word.ToCharArray();
            foreach (int position in hidden)
            {
                shown[position] = '_';
            }

            ConsoleUi.Info($"Hint ({LangInfo.Name(Player.Native)}): {pair[1]}");
            string question = "Complete the word:  " + string.Join(" ", shown);
            bool ok = TypedAnswer(question, word);
            return Judge(ok, word, pair[1]);
        }
    }
  }