using System;
using System.Collections.Generic;
using System.Threading;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class MemoryFlashLevel : Level
    {
        private const int Count = 3;
        private const int MemorizeSeconds = 6;

        public MemoryFlashLevel(GameData data, User player) : base(9, data, player)
        {
        }

        public override bool Round(int roundNumber)
        {
            List<string[]> chosen = PickDistinct(Count);
            LastWord = null;

            ConsoleUi.Highlight($"Memorize these words! ({MemorizeSeconds} seconds)");
            foreach (string[] pair in chosen)
            {
                Console.WriteLine($"  {pair[0]}  =  {pair[1]}");
            }

            Thread.Sleep(MemorizeSeconds * 1000);
            Console.Clear();

            int correct = 0;
            foreach (string[] pair in chosen)
            {
                string question = $"What does \"{pair[0]}\" mean?";
                if (TypedAnswer(question, pair[1]))
                {
                    correct++;
                }
                else
                {
                    Mistakes.Add(pair);
                }
            }

            string summary = string.Join("; ", chosen.ConvertAll(p => p[0] + " = " + p[1]));
            return JudgeMany(correct == Count, summary);
        }
    }
}