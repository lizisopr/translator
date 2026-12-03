using System;
using System.Collections.Generic;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class TrueFalseLevel : Level
    {
        public TrueFalseLevel(GameData data, User player) : base(8, data, player)
        {
        }

        public override bool Round(int roundNumber)
        {
            List<string[]> pairs = WordPairs();
            string[] pair = PickWord(pairs);
            bool isTrue = Rng.Next(2) == 0;
            string shown = pair[1];
            if (!isTrue)
            {
                string[] other = pair;
                int attempts = 0;
                while (TextTools.Normalize(other[1]) == TextTools.Normalize(pair[1]) && attempts < 50)
                {
                    other = Pick(pairs);
                    attempts++;
                }
                shown = other[1];
                isTrue = TextTools.Normalize(shown) == TextTools.Normalize(pair[1]);
            }

            string question = $"Does \"{pair[0]}\" mean \"{shown}\"?";
            System.Console.WriteLine(question);
            int index = ConsoleUi.AskChoice(new[] { "Yes", "No" });
            bool saidYes = index == 0;
            bool ok = saidYes == isTrue;
            return Judge(ok, pair[1], pair[1]);
        }
    }
    }