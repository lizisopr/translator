using System;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    //sityvis ukughma weris leveli
    public class BackwardsWordLevel : Level
    {
        public BackwardsWordLevel(GameData data, User player) : base(10, data, player)
        {
        }

        public override bool Round(int roundNumber)
        {
            string[] pair = PickWord(LetterWords());

            char[] letters = pair[0].ToCharArray();
            Array.Reverse(letters);
            string backwards = new string(letters);

            ConsoleUi.Info($"Hint ({LangInfo.Name(Player.Native)}): {pair[1]}");
            string question = $"This word is written backwards:  {backwards}\nWrite it correctly:";
            bool ok = TypedAnswer(question, pair[0]);
            return Judge(ok, pair[0], pair[1]);
        }
    }
}