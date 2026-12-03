using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class WordScrambleLevel : Level
    {
        public WordScrambleLevel(GameData data, User player) : base(5, data, player)
        {
        }

        public override bool Round(int roundNumber)
        {
            string[] pair = PickWord(LetterWords());
            string mixed = ShuffleLetters(pair[0]);

            ConsoleUi.Info($"Hint ({LangInfo.Name(Player.Native)}): {pair[1]}");
            string question = "Unscramble the letters:  " + string.Join(" ", mixed.ToCharArray());
            bool ok = TypedAnswer(question, pair[0]);
            return Judge(ok, pair[0], pair[1]);
        }
    }
}