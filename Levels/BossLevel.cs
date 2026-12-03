using System;
using System.Collections.Generic;
using System.Text;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class BossLevel : Level
    {
        private readonly Level[] pool;

        //qmnis 15-e saboloo levels da amatebs mashi sxva da sxva tamashebs
        public BossLevel(GameData data, User player) : base(15, data, player)
        {
            pool = new Level[]
            {
                new WordChoiceLevel(data, player),
                new ReverseChoiceLevel(data, player),
                new TypedWordLevel(data, player),
                new HangmanLevel(data, player),
                new WordScrambleLevel(data, player),
                new MissingLettersLevel(data, player),
                new MatchPairsLevel(data, player),
                new TrueFalseLevel(data, player),
                new MemoryFlashLevel(data, player),
                new BackwardsWordLevel(data, player),
                new ClueDetectiveLevel(data, player),
                new SpellingCheckLevel(data, player),
                new LightningLevel(data, player)
            };
        }

        protected override bool UsesSpeedBonus => true;

        //shemtxvevit irchevs tamashebs da srulebs mat raundebs
        public override bool Round(int roundNumber)
        {
            Level inner = pool[Rng.Next(pool.Length)];
            ConsoleUi.Highlight("Boss challenge!");
            return inner.Round(roundNumber);
        }
    }
}