using System;
using System.Collections.Generic;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class LightningLevel : Level
    {
        private const int Count = 3;

        public LightningLevel(GameData data, User player) : base(14, data, player)
        {
        }

        protected override bool UsesSpeedBonus => true;

        public override bool Round(int roundNumber)
        {
            List<string[]> chosen = PickDistinct(Count);
            LastWord = null;

            ConsoleUi.Highlight($"Lightning round! Translate {Count} words fast ({FastSeconds}s for bonus)");
            int correct = 0;
            foreach (string[] pair in chosen)
            {
                string question = $"{pair[1]} → {LangInfo.Name(Player.Learning)}";
                if (TypedAnswer(question, pair[0]))
                {
                    correct++;
                }
                else
                {
                    Mistakes.Add(pair);
                }
            }

            string summary = string.Join("; ", chosen.ConvertAll(p => p[1] + " = " + p[0]));
            return JudgeMany(correct == Count, summary);
        }
    }
}