using System;
using System.Collections.Generic;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class MistakeReviewLevel : Level
    {
        public MistakeReviewLevel(GameData data, User player) : base(13, data, player)
        {
        }

        public override bool Round(int roundNumber)
        {
            List<string[]> saved = Mistakes.Load();
            bool fromFile = saved.Count > 0;
            string[] pair;

            if (fromFile)
            {
                pair = saved[Rng.Next(saved.Count)];
                LastWord = pair;
                ConsoleUi.Info($"Mistakes notebook: {saved.Count} word(s) left");
            }
            else
            {
                pair = PickWord();
                ConsoleUi.Info("Your mistakes notebook is empty — here is a random word.");
            }

            string question = $"Write \"{pair[1]}\" in {LangInfo.Name(Player.Learning)}";
            bool ok = TypedAnswer(question, pair[0]);

            if (ok && fromFile)
            {
                Mistakes.Remove(pair);
                ConsoleUi.Good("Well done! The word was removed from your mistakes notebook.");
            }
            return Judge(ok, pair[0], pair[1]);
        }
    }
}