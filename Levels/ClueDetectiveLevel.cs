using System;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class ClueDetectiveLevel : Level
    {
        public ClueDetectiveLevel(GameData data, User player) : base(11, data, player)
        {
        }

        //achvenebs sityvis minishnebebs da amowmebs pasuxs
        public override bool Round(int roundNumber)
        {
            string[] pair = PickWord(LetterWords());
            string word = pair[0];

            char first = word[0];
            char last = word[word.Length - 1];
            int length = word.Length;

            ConsoleUi.Info($"Hint ({LangInfo.Name(Player.Native)}): {pair[1]}");
            string question = $"Clue: starts with '{first}', ends with '{last}', {length} letters.\nWhat is the word?";
            bool ok = TypedAnswer(question, word);
            return Judge(ok, word, pair[1]);
        }
    }
}