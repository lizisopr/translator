using System;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    //qmnis shesabamis levels nomris mixedvit
    public static class LevelFactory
    {
        public static Level Create(int number, GameData data, User player)
        {
            switch (number)
            {
                case 1: return new WordChoiceLevel(data, player);
                case 2: return new ReverseChoiceLevel(data, player);
                case 3: return new TypedWordLevel(data, player);
                case 4: return new HangmanLevel(data, player);
                case 5: return new WordScrambleLevel(data, player);
                case 6: return new MissingLettersLevel(data, player);
                case 7: return new MatchPairsLevel(data, player);
                case 8: return new TrueFalseLevel(data, player);
                case 9: return new MemoryFlashLevel(data, player);
                case 10: return new BackwardsWordLevel(data, player);
                case 11: return new ClueDetectiveLevel(data, player);
                case 12: return new SpellingCheckLevel(data, player);
                case 13: return new MistakeReviewLevel(data, player);
                case 14: return new LightningLevel(data, player);
                case 15: return new BossLevel(data, player);
                default: throw new ArgumentOutOfRangeException(nameof(number));
            }
        }
    }
}